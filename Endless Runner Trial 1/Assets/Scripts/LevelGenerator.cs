using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class LevelGenerator : MonoBehaviour
{
    private const float PLAYER_DISTANCE_SPAWN_LEVEL_PART = 50f;
    [SerializeField] private Transform levelStart;
    [SerializeField] private List<Transform> levelPartList;
    [SerializeField] private Transform player;
    private Vector3 lastEndPosition;
    private void Awake()
    {
        lastEndPosition = levelStart.Find("EndPosition").position;
        int startingSpawnLevelParts = 1;
        for (int i = 0; i < startingSpawnLevelParts; i++)
        {
            SpawnLevelPart();
        }



    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }
        if (Vector3.Distance(player.position, lastEndPosition) < PLAYER_DISTANCE_SPAWN_LEVEL_PART)
        {
            //Spawn another level
            SpawnLevelPart();
        }
    }
    private Transform SpawnLevelPart(Transform levelPart, Vector3 spawnPosition)
    {
       Transform levelPartTransform = Instantiate(levelPart,spawnPosition, Quaternion.identity);
        return levelPartTransform;
    }

    private void SpawnLevelPart()
    {
        Transform chosenLevelPart = levelPartList[Random.Range(0, levelPartList.Count)];
        Transform lastLevelPartTransform = SpawnLevelPart(chosenLevelPart, lastEndPosition);
        lastEndPosition = lastLevelPartTransform.Find("EndPosition").position;
    }
}
