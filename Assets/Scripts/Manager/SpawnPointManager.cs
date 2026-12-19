using UnityEngine;

public class SpawnPointManager : MonoBehaviour
{
    public static SpawnPointManager Instance;
    public Transform[] SpawnPoints;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        } 
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public Transform GetSpawnPoint(int index)
    {
        if (SpawnPoints == null || SpawnPoints.Length == 0) return null;
        return SpawnPoints[index % SpawnPoints.Length];
    }
}
