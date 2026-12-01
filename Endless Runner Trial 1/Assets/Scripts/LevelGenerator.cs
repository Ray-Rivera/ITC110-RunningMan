using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private Transform level1;
    private void Awake()
    {
        SpawnLevelPart(new Vector3(134, 9));
    }


    private void SpawnLevelPart(Vector3 spawnPosition)
    {
        Instantiate(level1, new Vector3(134, 9), Quaternion.identity);
    }
}
