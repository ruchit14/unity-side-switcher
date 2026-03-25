using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public ObstacleSO so;
    public Transform SpawnParent;
    Vector2 positionToSpawn;
    public List<GameObject> Obstacles;

    public int[] difficultyBarriers;
    public int[] obstacleSpeeds;
    private void Start()
    {
        StartCoroutine(Delay());
    }

    private void Update()
    {
        UpdateDifficulty();
    }

    private void LateUpdate()
    {
        UpdateObstaclesList();
    }

    void SpawnObject()
    {
        RandomizeVector2();
        GameObject obs = Instantiate(so.prefab, positionToSpawn, Quaternion.identity, SpawnParent);
        Obstacles.Add(obs);
    }

    IEnumerator Delay()
    {
        while (true)
        {
            yield return new WaitForSeconds(so.frequency);
            SpawnObject();
        }
    }

    void RandomizeVector2()
    {
        float X = Random.value;
        float XPos;
        if (X > 0.5f)
            XPos = -so.XSpawnPosition;
        else
            XPos = so.XSpawnPosition;

        positionToSpawn = new Vector2(XPos, so.YSpawnPosition);
    }

    void UpdateObstaclesList()
    {
        for (var i = Obstacles.Count - 1; i > -1; i--)
        {
            if (Obstacles[i] == null)
                Obstacles.RemoveAt(i);
        }
    }

    void UpdateDifficulty()
    {
        int score = ScoreManager.ScoreManagerInstance.currentScore;

        if(score < difficultyBarriers[0])
        {
            so.Speed = obstacleSpeeds[0];
        }

        if(score > difficultyBarriers[0])
        {
            so.Speed = Mathf.Lerp(obstacleSpeeds[0], obstacleSpeeds[1], 1);
        }

        if(score > difficultyBarriers[1])
        {
            so.Speed = Mathf.Lerp(obstacleSpeeds[1], obstacleSpeeds[2], 1);
        }

        if(score > difficultyBarriers[2])
        {
            so.Speed = Mathf.Lerp(obstacleSpeeds[2], obstacleSpeeds[3], 1);
        }
    }
}
