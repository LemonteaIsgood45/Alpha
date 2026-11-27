import time
import math
import cv2
import mediapipe as mp
import pyautogui
import socket
import json

from mediapipe.tasks import python as mp_python
from mediapipe.tasks.python.vision import GestureRecognizer, GestureRecognizerOptions, RunningMode

pyautogui.PAUSE = 0
pyautogui.FAILSAFE = False

# ---------- config ----------
MIN_SCORE = 0.4
HOLD_FRAMES = 1
CLICK_GESTURE = "Victory"
SETTINGS_GESTURE = "Open_Palm"
RIGHT_THUMB_UP_MEANS = 1
SWAP_HANDS = False

CURSOR_SMOOTH = 0.8
CURSOR_RANGE_X = 2.0
CURSOR_RANGE_Y = 1.5
REF_SHIFT_X = -2.0
REF_SHIFT_Y = 0.0
CURSOR_REF = 9
INVERT_X = True
INVERT_Y = False
ASPECT = 16 / 9

# Unity connection
UNITY_ADDR = ("127.0.0.1", 5052)
# ----------------------------

HAND_CONNECTIONS = [
    (0, 1), (1, 2), (2, 3), (3, 4),         # thumb
    (0, 5), (5, 6), (6, 7), (7, 8),         # index
    (5, 9), (9, 10), (10, 11), (11, 12),    # middle
    (9, 13), (13, 14), (14, 15), (15, 16),  # ring
    (13, 17), (17, 18), (18, 19), (19, 20), # pinky
    (0, 17),                                # palm edge
]

latest_result = None
result_id = 0


def on_result(result, output_image, timestamp_ms):
    global latest_result, result_id
    latest_result = result
    result_id += 1


class Debounce:
    """Only switch gesture after it has been seen HOLD_FRAMES in a row."""
    def __init__(self, n):
        self.n, self.value, self.cand, self.count = n, "None", None, 0

    def update(self, g):
        if g == self.value:
            self.cand, self.count = None, 0
        elif g == self.cand:
            self.count += 1
            if self.count >= self.n:
                self.value, self.cand, self.count = g, None, 0
        else:
            self.cand, self.count = g, 1
        return self.value


def get_labels(result):
    """One side label ("Left"/"Right") per hand, same order as result.hand_landmarks."""
    labels = []
    for handed in result.handedness:
        side = handed[0].category_name
        if SWAP_HANDS:
            side = "Right" if side == "Left" else "Left"
        labels.append(side)

    if len(labels) == 2 and labels[0] == labels[1]:
        order = sorted(range(2), key=lambda i: result.hand_landmarks[i][0].x)
        labels[order[0]], labels[order[1]] = "Left", "Right"
    return labels


def assign_sides(result):
    labels = get_labels(result)
    out = {"Left": ("None", None), "Right": ("None", None)}
    for i, side in enumerate(labels):
        g = result.gestures[i][0] if result.gestures[i] else None
        name = g.category_name if g and g.score >= MIN_SCORE else "None"
        out[side] = (name, result.hand_landmarks[i])
    return out


def tip_offset(l_lms, r_lms):
    """Right index tip relative to the left hand, in units of the left hand's size."""
    ref = l_lms[CURSOR_REF]
    scale = math.dist((l_lms[0].x * ASPECT, l_lms[0].y),
                      (l_lms[9].x * ASPECT, l_lms[9].y)) + 1e-6
    tip = r_lms[8]
    return ((tip.x - ref.x) * ASPECT / scale, (tip.y - ref.y) / scale)


class Controller:
    def __init__(self):
        self.deb = {"Left": Debounce(HOLD_FRAMES), "Right": Debounce(HOLD_FRAMES)}
        self.sw, self.sh = pyautogui.size()
        self.pos = None
        self.prev_R = "None"
        self.last_state = None
        self.aim = (0.0, 0.0)

    def update(self, result):
        raw = assign_sides(result) if result else {"Left": ("None", None), "Right": ("None", None)}
        L = self.deb["Left"].update(raw["Left"][0])
        R = self.deb["Right"].update(raw["Right"][0])
        l_lms = raw["Left"][1]
        r_lms = raw["Right"][1]


        clicked = (R == CLICK_GESTURE and self.prev_R != CLICK_GESTURE)
        self.prev_R = R
        if clicked:
            pyautogui.click()

        shooting = (L == "Pointing_Up")

        if shooting:
            move_x = move_y = 0
        else:
            move_y = 1 if L == "Thumb_Up" else -1 if L == "Thumb_Down" else 0
            move_x = (RIGHT_THUMB_UP_MEANS if R == "Thumb_Up"
                      else -RIGHT_THUMB_UP_MEANS if R == "Thumb_Down" else 0)

        cursor_active = (shooting and r_lms is not None and l_lms is not None
                         and R != CLICK_GESTURE)

        if cursor_active:
            off = tip_offset(l_lms, r_lms)
            ox = (off[0] - REF_SHIFT_X) / CURSOR_RANGE_X
            oy = (off[1] - REF_SHIFT_Y) / CURSOR_RANGE_Y
            if INVERT_X:
                ox = -ox
            if INVERT_Y:
                oy = -oy
            tx = min(max(self.sw / 2 + ox * self.sw / 2, 0), self.sw - 1)
            ty = min(max(self.sh / 2 + oy * self.sh / 2, 0), self.sh - 1)
            if self.pos is None:
                self.pos = (tx, ty)
            self.pos = (CURSOR_SMOOTH * self.pos[0] + (1 - CURSOR_SMOOTH) * tx,
                        CURSOR_SMOOTH * self.pos[1] + (1 - CURSOR_SMOOTH) * ty)
            pyautogui.moveTo(self.pos[0], self.pos[1])
            self.aim = ((self.pos[0] / self.sw) * 2 - 1,
                        (self.pos[1] / self.sh) * 2 - 1)
        elif not shooting:
            self.pos = None

        state = {"move_x": move_x, "move_y": move_y, "shooting": shooting,
                "cursor_visible": not shooting, "cursor_active": cursor_active,
                "aim_x": round(self.aim[0], 4), "aim_y": round(self.aim[1], 4),
                "open_settings": R == SETTINGS_GESTURE}
        if state != self.last_state:
            print(state)
            self.last_state = state
        return state, L, R


def stream_webcam(recognizer: GestureRecognizer, camera_index: int = 0):
    controller = Controller()
    cap = cv2.VideoCapture(camera_index)
    cap.set(cv2.CAP_PROP_FRAME_WIDTH, 1280)
    cap.set(cv2.CAP_PROP_FRAME_HEIGHT, 720)
    sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)

    try:
        while cap.isOpened():
            ok, bgr_frame = cap.read()
            if not ok:
                break

            fps = update_fps()

            rgb_frame = cv2.cvtColor(bgr_frame, cv2.COLOR_BGR2RGB)
            mp_image = mp.Image(image_format=mp.ImageFormat.SRGB, data=rgb_frame)

            timestamp_ms = time.monotonic_ns() // 1_000_000
            recognizer.recognize_async(mp_image, timestamp_ms)

            result = latest_result
            state, L, R = controller.update(result)
            #Send state to Unity
            sock.sendto(json.dumps(state).encode("utf-8"), UNITY_ADDR)

            if result and result.hand_landmarks:
                labels = get_labels(result)
                for i, hand in enumerate(result.hand_landmarks):
                    draw_hand(bgr_frame, hand)
                    brect = calc_bounding_rect(bgr_frame, hand)
                    draw_bounding_rect(bgr_frame, brect)

                    gesture = ""
                    if i < len(result.gestures) and result.gestures[i]:
                        top = result.gestures[i][0]
                        if top.category_name != "None":
                            gesture = f"{top.category_name} {top.score:.0%}"

                    draw_info_text(bgr_frame, brect, labels[i], gesture)

            cv2.putText(bgr_frame, f"L:{L} R:{R} shoot:{state['shooting']}", (10, 60),
                        cv2.FONT_HERSHEY_SIMPLEX, 0.7, (0, 255, 0), 2)
            draw_fps(bgr_frame, fps)

            cv2.imshow("Hands", bgr_frame)
            if cv2.waitKey(1) & 0xFF == ord("q"):
                break
    finally:
        cap.release()
        cv2.destroyAllWindows()


def update_fps(smoothing: float = 0.9) -> float:
    now = time.perf_counter()
    prev = getattr(update_fps, "prev_time", None)
    fps = getattr(update_fps, "fps", 0.0)
    update_fps.prev_time = now

    if prev is not None:
        dt = now - prev
        if dt > 0:
            instant = 1.0 / dt
            fps = instant if fps == 0.0 else smoothing * fps + (1 - smoothing) * instant
            update_fps.fps = fps
    return fps


def draw_hand(frame, landmarks):
    h, w, _ = frame.shape
    points = [(int(lm.x * w), int(lm.y * h)) for lm in landmarks]

    for a, b in HAND_CONNECTIONS:
        cv2.line(frame, points[a], points[b], (255, 255, 255), 2)

    for p in points:
        cv2.circle(frame, p, 4, (0, 255, 0), -1)


def calc_bounding_rect(image, landmarks):
    h, w = image.shape[:2]
    xs = [min(int(lm.x * w), w - 1) for lm in landmarks]
    ys = [min(int(lm.y * h), h - 1) for lm in landmarks]
    return [min(xs), min(ys), max(xs), max(ys)]


def draw_bounding_rect(image, brect, color=(0, 255, 255), pad=10):
    x1, y1, x2, y2 = brect
    cv2.rectangle(image, (x1 - pad, y1 - pad), (x2 + pad, y2 + pad), color, 2)


def draw_info_text(image, brect, side, hand_sign_text=""):
    pad = 10
    x1, y1, x2 = brect[0] - pad, brect[1] - pad, brect[2] + pad
    y1 = max(y1, 22)

    cv2.rectangle(image, (x1, y1), (x2, y1 - 22), (0, 0, 0), -1)

    info_text = side
    if hand_sign_text:
        info_text += ":" + hand_sign_text
    cv2.putText(image, info_text, (x1 + 5, y1 - 4),
                cv2.FONT_HERSHEY_SIMPLEX, 0.6, (255, 255, 255), 1, cv2.LINE_AA)
    return image


def draw_fps(image, fps: float, pos=(10, 30)):
    text = f"FPS: {fps:.1f}"
    cv2.putText(image, text, pos, cv2.FONT_HERSHEY_SIMPLEX, 0.8, (0, 0, 0), 4, cv2.LINE_AA)
    cv2.putText(image, text, pos, cv2.FONT_HERSHEY_SIMPLEX, 0.8, (255, 255, 255), 2, cv2.LINE_AA)
    return image


if __name__ == "__main__":
    options = GestureRecognizerOptions(
        base_options=mp_python.BaseOptions(model_asset_path="gesture_recognizer.task"),
        running_mode=RunningMode.LIVE_STREAM,
        num_hands=2,
        min_hand_detection_confidence=0.4,
        min_hand_presence_confidence=0.4,
        min_tracking_confidence=0.4,
        result_callback=on_result,
    )

    with GestureRecognizer.create_from_options(options) as recognizer:
        stream_webcam(recognizer)