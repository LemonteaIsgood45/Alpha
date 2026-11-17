using UnityEngine;

public class WorldCurve : MonoBehaviour
{
    [SerializeField] public float bendStart = 30f;
    [SerializeField] public float maxHorizontal = 0.003f;
    [SerializeField] public float maxVertical = 0.002f;
    [SerializeField] public float speed = 0.15f;

    static readonly int H = Shader.PropertyToID("_Horizontal");
    static readonly int V = Shader.PropertyToID("_Vertical");
    static readonly int BS = Shader.PropertyToID("_BendStart");

    float seedX, seedY;

    void Start()
    {
        seedX = Random.Range(0f, 1000f);
        seedY = Random.Range(0f, 1000f);
    }

    void Update()
    {
        float t = Time.time * speed;

        float h = (Mathf.PerlinNoise(seedX + t, 0f) * 2f - 1f) * maxHorizontal;
        float v = (Mathf.PerlinNoise(seedY + t, 0f) * 2f - 1f) * maxVertical;

        Shader.SetGlobalFloat(H, h);
        Shader.SetGlobalFloat(V, v);
        Shader.SetGlobalFloat(BS, bendStart);
    }

    void OnDisable()
    {
        Shader.SetGlobalFloat(H, 0f);
        Shader.SetGlobalFloat(V, 0f);
    }
}
