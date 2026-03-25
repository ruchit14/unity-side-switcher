using UnityEngine;

[CreateAssetMenu(fileName ="Scriptable Objects", menuName = "Obstacle")]
public class ObstacleSO : ScriptableObject
{
    public GameObject prefab;
    public float frequency;
    public float YSpawnPosition;
    public float XSpawnPosition;
    public float Speed;
}
