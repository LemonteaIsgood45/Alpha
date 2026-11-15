using System.Collections.Generic;
using UnityEngine;

public class HorizontalCylinderEnemyHoveringRegion : MonoBehaviour, IEnemyRegion
{
    [Header("Zone Shape")]
    public float radius = 10;
    public float height = 20;

    [Header("Gizmo Visuals")]
    public Color zoneColor = new Color(0f, 1f, 0.5f, 0.3f);
    public int wireSegments = 24;

    [Header("Number of NavPoints")]
    [SerializeField] private int _numberNavPoints = 30;
    private List<Transform> _navPoints = new();

    private void Awake()
    {
        if (_navPoints.Count == 0 || _navPoints == null)
        {
            GenerateNavPoints();
        }
    }

    public Transform GetNavPoint()
    {
        if (_navPoints.Count == 0 || _navPoints == null)
        {
            GenerateNavPoints();
        }

        int index = UnityEngine.Random.Range(0, _navPoints.Count);
        return _navPoints[index];
    }

    private void GenerateNavPoints()
    {
        _navPoints = new List<Transform>();

        for (int i = 0; i < _numberNavPoints; i++)
        {
            float angle = Random.Range(0, 2 * Mathf.PI);
            float distance = Random.Range(0, 0.9f * radius);
            float zPos = Random.Range(-height / 2, height / 2);

            Vector3 offset = (transform.right * Mathf.Cos(angle) + transform.up * Mathf.Sin(angle)) * distance;
            Vector3 point = transform.position + offset + transform.forward * zPos;
            GameObject navPoint = new GameObject();
            navPoint.transform.position = point;
            navPoint.transform.SetParent(gameObject.transform);
            _navPoints.Add(navPoint.transform);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = zoneColor;

        float halfHeight = height / 2;

        Vector3 topCenter = transform.position + transform.forward * halfHeight;
        Vector3 bottomCenter = transform.position + transform.forward * -halfHeight;

        Vector3 lastTop = topCenter + transform.right * radius;
        Vector3 lastBottom = bottomCenter + transform.right * radius;

        for (int i = 1; i <= wireSegments; i++)
        {
            float angle = i * (2 * Mathf.PI / wireSegments);
            Vector3 offset = (transform.right * Mathf.Cos(angle) + transform.up * Mathf.Sin(angle)) * radius;

            Vector3 top = topCenter + offset;
            Vector3 bottom = bottomCenter + offset;

            Gizmos.DrawLine(lastTop, top);
            Gizmos.DrawLine(lastBottom, bottom);
        
            if (i % (wireSegments / 10) == 0)
            {
                Gizmos.DrawLine(top, bottom);
                Gizmos.DrawLine(top, topCenter);
                Gizmos.DrawLine(bottom, bottomCenter);
            }

            lastTop = top;
            lastBottom = bottom;
        }
    }
}
