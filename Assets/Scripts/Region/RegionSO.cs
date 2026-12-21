using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RegionSO", menuName = "Scriptable Objects/RegionSO")]
public class RegionSO : ScriptableObject
{
    [SerializeField] string regionName;
    [SerializeField] GameObject regionBase;
    [SerializeField] float radius = 500f;
    [SerializeField] LayerMask groundMask;

    [Header("")]
    [SerializeField] LandmarkSO[] landmarks;
    [SerializeField] float minDistanceFromOrigin = 60f;
    [SerializeField] float landmarkSpacing = 40f;
    [SerializeField] float rayHeight = 500f;
    [SerializeField] int maxAttempts = 30;

    [Header("Ambience")]
    [SerializeField] Material skybox;
    [SerializeField] Color ambientSkyColor;
    [SerializeField] Color fogColor;
    [SerializeField] Color sunColor;
    [SerializeField] AudioClip regionAmbience;
    [SerializeField] float regionAmbienceVolume = 0.05f;

    public string RegionName => regionName;

    public GameObject SpawnRegion()
    {
        GameObject regionBaseObj = Instantiate(regionBase, Vector3.zero, Quaternion.identity);

        SpawnLandmarks(regionBaseObj.transform);

        return regionBaseObj;
    }

    void SpawnLandmarks(Transform parent)
    {
        List<(Vector3 position, float radius)> placed = new();

        foreach (LandmarkSO landmark in landmarks)
        {
            int count = Random.Range(landmark.Count.x, landmark.Count.y + 1);

            for (int i = 0; i < count; i++)
                TrySpawnLandmark(landmark, parent, placed);
        }
    }

    void TrySpawnLandmark(LandmarkSO landmark, Transform parent, List<(Vector3 position, float radius)> placed)
    {
        Vector3 bestPoint = Vector3.zero;
        Vector3 bestGround = Vector3.zero;
        float bestGap = landmarkSpacing;
        bool found = false;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector3 point = RandomPointInRing(landmark.Radius);
            float gap = GetGap(point, landmark.Radius, placed);

            if (gap >= bestGap && Physics.Raycast(point + Vector3.up * rayHeight, Vector3.down, out RaycastHit hit, rayHeight * 2f, groundMask))
            {
                bestPoint = point;
                bestGround = hit.point;
                bestGap = gap;
                found = true;
            }
        }

        if (found)
        {
            Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            Instantiate(landmark.LandmarkObject, bestGround, rotation, parent);

            placed.Add((bestPoint, landmark.Radius));
        }
    }

    // Empty space between this landmark's edge and the nearest placed landmark's edge
    float GetGap(Vector3 point, float landmarkRadius, List<(Vector3 position, float radius)> placed)
    {
        float gap = float.MaxValue;

        foreach ((Vector3 position, float radius) other in placed)
            gap = Mathf.Min(gap, Vector3.Distance(point, other.position) - landmarkRadius - other.radius);

        return gap;
    }

    // Square root keeps points evenly spread across the ring instead of bunched near the center
    Vector3 RandomPointInRing(float landmarkRadius)
    {
        float min = minDistanceFromOrigin + landmarkRadius;
        float max = radius - landmarkRadius;

        float distance = Mathf.Sqrt(Random.Range(min * min, max * max));
        Vector2 direction = Random.insideUnitCircle.normalized;

        return new Vector3(direction.x, 0f, direction.y) * distance;
    }

    public void SetRegionAmbience()
    {
        RenderSettings.skybox = skybox;
        RenderSettings.fogColor = fogColor;
        RenderSettings.sun.color = sunColor;
        RenderSettings.ambientSkyColor = ambientSkyColor;

        if (regionAmbience)
            EnvironmentalAudioManager.Instance.Play(regionAmbience, regionAmbienceVolume);
    }
}