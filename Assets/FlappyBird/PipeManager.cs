using UnityEngine;

/////// TEACHER! Like before, do not implement the interfaces at first
public class PipeManager : MonoBehaviour, IStop, IRestart
{
    [Tooltip("The pair of pipes to spawn")]
    [SerializeField] private PipePair pipePrefab;
    [Tooltip("How far up or down the pipes can spawn from centre")]
    [SerializeField] private float pipeSpawnRange;
    [Tooltip("How long to wait between pipes")]
    [SerializeField] private float pipeSpawnDelay;

    private float pipeLastSpawnTime;
    private PipePair[] pipesInScene = new PipePair[4];
    private int pipeIndex = 0;

    private void Update()
    {
        #region Exclude this until after we write the Singleton code
        if (!RoundManager.Singleton.roundActive)
            return;
        #endregion

        // If the current time has elapsed beyond the last spawn time plus the spawn delay, spawn a new pipe
        if (Time.time > pipeLastSpawnTime + pipeSpawnDelay)
        {
            SpawnPipe();
        }
    }

    // This function creates basic object pooling behaviour
    // It reuses existing pipe objects instead of instantiating new ones
    private void SpawnPipe()
    {
        // Refresh the last spawn time to now
        pipeLastSpawnTime = Time.time;

        // Get a random vertical offset for the pipe within the range
        float yOffset = Random.Range(-pipeSpawnRange, pipeSpawnRange);

        // Calculate the index in the pipes array using modulo to wrap around
        int index = pipeIndex % pipesInScene.Length;

        // If we don't have a pipe at the current index, instantiate a new one
        if (pipesInScene[index] == null)
            pipesInScene[index] = Instantiate(pipePrefab, transform.position, Quaternion.identity);

        // Position the pipe at the calculated offset and start its movement
        pipesInScene[index].transform.position = transform.position + Vector3.up * yOffset;
        pipesInScene[index].Go();

        // Increase the index for the next pipe spawn
        pipeIndex++;
    }

    #region Exclude these interface implementations at first
    public void Restart()
    {
        pipeLastSpawnTime = Time.time;
        pipeIndex = 0;

        foreach (var pipe in pipesInScene)
        {
            // If we haven't instantiated this pipe yet, skip it
            if (pipe == null)
                continue;
            pipe.transform.position = transform.position;
        }
    }

    public void Stop()
    {
        foreach (var pipe in pipesInScene)
        {
            if (pipe == null)
                continue;

            pipe.Stop();
        }
    }
    #endregion
}
