using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public Enemy prefab;
    public float spawnInterval = 0.5f;
    public float enemySpeedMin = 0.25f, enemySpeedMax = 0.75f;
    private List<Enemy> enemiesActive = new();

    // Update is called once per frame
    void Update()
    {
        // Quick and dirty timer - don't use this in production code!
        if (Time.time % spawnInterval < Time.deltaTime)
        {
            SpawnEnemy();
        }

        foreach (var enemy in enemiesActive)
        {
            enemy.Move();
        }
    }

    void SpawnEnemy()
    {
        // Spawn a new enemy
        var enemy = Instantiate(prefab);

        // Initialise the enemy with a random speed within the specified range
        enemy.Initialise(Random.Range(enemySpeedMin, enemySpeedMax));

        // Add the enemy to the active list
        enemiesActive.Add(enemy);

        // Remove the enemy from the active list when it is destroyed
        // += adds a new listener to the event
        enemy.onDestroy += () => enemiesActive.Remove(enemy);

        // This pattern ' () => DoThing(); ' is called an Anonymous Function
        // It allows us to define a function on the fly, specifically for us to use right here
        // This lets us slightly break the rules of which functions can subscribe to actions, and how
        
        // Here, enemy.onDestroy has no parameters, so we can't use a function that needs parameters like one to remove a specific enemy
        // Our anonymous function can use the 'enemy' variable from its surrounding context, without needing it as a parameter

        // () represents the parameters - (i) would represent one parameter named 'i', with the data type defined by the action
        // => indicates the body of the function follows
        // You can contain more than one line within { } if needed, like a normal function
        
    }
}
