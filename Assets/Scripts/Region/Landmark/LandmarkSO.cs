using UnityEngine;

[CreateAssetMenu(fileName = "LandmarkSO", menuName = "Scriptable Objects/LandmarkSO")]
public class LandmarkSO : ScriptableObject
{
    [SerializeField] string landmarkName;
    [SerializeField] LandmarkSize size;
    [SerializeField] GameObject landmarkObject;
    [SerializeField] Vector2Int spawnCount;
}
