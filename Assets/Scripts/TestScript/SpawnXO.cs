using System.Collections.Generic;
using UnityEngine;

public class SpawnXO : MonoBehaviour
{
    //[SerializeField] private GameObject prefab;
    //[SerializeField] private float _radius = 10;
    //[SerializeField] private float _spacing = 2;
    //[SerializeField] private float _projectileRadius = 1;
    //[SerializeField] private Vector3 _center;
    //[SerializeField] private int _row;
    //[SerializeField] private int _col;
    //private List<Vector3> _positions = new();

    //private void Start()
    //{
    //    //for (int i = 0; i < _row; i++)
    //    //{
    //    //    float stepRow = _spacing + _projectileRadius;
    //    //    float distRow = ((-_row / 2) + i) * stepRow;

    //    //    for (int j = 0; j < _col; j++)
    //    //    {
    //    //        float stepCol = _spacing + _projectileRadius;
    //    //        float distCol = ((-_col / 2) + j) * stepCol;
    //    //        Vector3 position = new Vector3(distRow, distCol, _center.z);

    //    //        if (Vector3.Distance(position, _center) <= _radius)
    //    //        {
    //    //            _positions.Add(position);
    //    //        }
    //    //    }
    //    //}

    //    //for (int i = 1; i < _row; i++)
    //    //{
    //    //    float stepRow = _spacing + _projectileRadius;
    //    //    float distRow = (((float)-_row / 2) + i) * stepRow;

    //    //    for (int j = 1; j < _col; j++)
    //    //    {
    //    //        float stepCol = _spacing + _projectileRadius;
    //    //        float distCol = (((float)-_col / 2) + j) * stepCol;
    //    //        Vector3 position = new Vector3(distRow, distCol, _center.z);

    //    //        if (Vector3.Distance(position, _center) <= _radius)
    //    //        {
    //    //            _positions.Add(position);
    //    //        }
    //    //    }
    //    //}

    //    _positions = GetPolarHalfTunnelPositions(10f, 1f, 50, 0);
    //    var unique = new HashSet<Vector3>(_positions);
    //    Debug.Log($"{name}: total={_positions.Count}, unique={unique.Count}", this);

    //    foreach (var position in _positions)
    //    {
    //        var gameObject = Instantiate(prefab);
    //        gameObject.transform.position = position;
    //        gameObject.SetActive(true);
    //    }
    //}

    //public List<Vector3> GetPolarHalfTunnelPositions(float tunnelRadius, float projectileRadius = 1.0f, float zOffset = 0f, float rollAngleDegrees = 0f)
    //{
    //    {
    //        List<Vector3> positions = new();

    //        if (projectileRadius <= 0f || tunnelRadius < projectileRadius)
    //            return positions;

    //        float diameter = projectileRadius * 2f;
    //        float rowSpacing = diameter * Mathf.Sqrt(3f) / 2f;

    //        float radius = tunnelRadius - projectileRadius;
    //        float radiusSqr = radius * radius;

    //        float rotation = rollAngleDegrees * Mathf.Deg2Rad;
    //        float cos = Mathf.Cos(rotation);
    //        float sin = Mathf.Sin(rotation);

    //        int maxRows = Mathf.FloorToInt(radius / rowSpacing);

    //        for (int row = -maxRows; row <= maxRows; row++)
    //        {
    //            float y = row * rowSpacing;
    //            float offsetX = (Mathf.Abs(row) % 2) * projectileRadius;

    //            for (int col = 0; ; col++)
    //            {
    //                float x = offsetX + col * diameter;

    //                if (x > radius)
    //                    break;

    //                if (x * x + y * y > radiusSqr)
    //                    continue;

    //                float rotatedX = x * cos - y * sin;
    //                float rotatedY = x * sin + y * cos;

    //                positions.Add(new Vector3(rotatedX, rotatedY, zOffset));
    //            }
    //        }

    //        return positions;
    //    }
    //}
}

