using System.Threading;
using UnityEngine;

public abstract class BaseEnemy : MonoBehaviour
{
    [SerializeField] protected EnemyData _enemyData;

    public Rigidbody Rb { get; protected set; }
    public Transform PlayerTransform { get; set; }

    public abstract void OnMove();
    public abstract void OnStopMove();
}
