using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool; // Access Unity's Object Pooling system

public class EnemyPool : MonoBehaviour
{
    public Enemy prefab;
    public float spawnInterval = 0.5f;
    public float enemySpeedMin = 0.5f, enemySpeedMax = 0.75f;
    private List<Enemy> enemiesActive = new();
    private ObjectPool<Enemy> enemies;

    void Awake()
    {
        // Define how to:
        //  1. create a new item for the pool
        //  2. get an item from the pool
        //  3. return an item to the pool
        //  4. remove excess items in the pool
        //  5. special checks on pooled items
        //  6. the default target capacity for the pool
        // Unfortunately C# does not allow this when declaring variables
        enemies = new ObjectPool<Enemy>(AddEnemyToPool, GetEnemyFromPool, ReleaseEnemyToPool, DestroyPooledEnemy, false, 50);
    }

    // How to create a new pooled item if there aren't enough in the pool
    // Must return the same type as the pooled type (here, Enemy)
    private Enemy AddEnemyToPool()
    {
        Enemy enemy = Instantiate(prefab);
        enemy.onDestroy += () => enemies.Release(enemy);
        return enemy;
    }

    // What to do with a pooled item when getting one from the pool
    // Must take one param of the pooled type
    private void GetEnemyFromPool(Enemy enemy)
    {
        enemy.Initialise(Random.Range(enemySpeedMin, enemySpeedMax));
        enemy.transform.position = Random.insideUnitCircle.normalized * 5f;
        enemy.gameObject.SetActive(true);
        enemiesActive.Add(enemy);
    }

    // What to do when sending an enemy back to the pool
    // Must take one param of the pooled type
    private void ReleaseEnemyToPool(Enemy enemy)
    {
        enemiesActive.Remove(enemy);
        enemy.gameObject.SetActive(false);
    }

    // What to do when the pool has excess items
    // Must take one param of the pooled type
    private void DestroyPooledEnemy(Enemy enemy)
    {
        Destroy(enemy.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time % spawnInterval < Time.deltaTime)
        {
            enemies.Get();
        }

        foreach (var enemy in enemiesActive)
        {
            enemy.Move();
        }
    }
}
