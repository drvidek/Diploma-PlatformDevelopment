using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Enemy : MonoBehaviour
{
    // An Action is similar to a UnityEvent but only for C# code
    // It's good for dynamic events, and actions which must be assigned at runtime
    // Just like with UnityEvents, we can define arguments for the action using Action<Type>
    public Action onDestroy;
    private float _speed;

    public void Initialise(float speed)
    {
        _speed = speed;

        // This is pretty poor for a rectangular screen, but it will do for now
        transform.position = Random.insideUnitCircle.normalized * 5f;
    }

    public void Move()
    {
        transform.position = Vector3.MoveTowards(transform.position, Vector3.zero, _speed * Time.deltaTime);
    }

    public void Kill()
    {
        // With C# actions, we must check if they are null before invoking them, or an error will throw
        // This is not required for UnityEvents, just C# actions
        onDestroy?.Invoke();

        ////// TEACHER! Write this line for now, and remove after creating the EnemyPool.
        // Destroy(gameObject);
    }
}
