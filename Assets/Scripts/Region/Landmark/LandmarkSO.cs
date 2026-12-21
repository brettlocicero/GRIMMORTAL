using UnityEngine;

[CreateAssetMenu(fileName = "LandmarkSO", menuName = "Scriptable Objects/LandmarkSO")]
public class LandmarkSO : ScriptableObject
{
    [SerializeField] LandmarkObject landmarkObject;
    [SerializeField] Vector2Int count = new(1, 3);
    [SerializeField] float radius = 20f;

    public LandmarkObject LandmarkObject => landmarkObject;
    public Vector2Int Count => count;
    public float Radius => radius;
}