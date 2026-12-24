using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RegionSO", menuName = "Scriptable Objects/RegionSO")]
public class RegionSO : ScriptableObject
{
    [SerializeField] string regionName;
    [SerializeField] GameObject regionBase;
    [SerializeField] float radius = 500f;

    [Header("")]
    [SerializeField] LandmarkSO[] landmarks;
    [SerializeField] float minDistanceFromOrigin = 60f;
    [SerializeField] float landmarkSpacing = 40f;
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
        RegionTerrain terrain = regionBaseObj.GetComponentInChildren<RegionTerrain>();
        List<(LandmarkSO landmark, Vector3 position)> placed = PlaceLandmarks();

        terrain.Generate(radius, placed);
        SpawnLandmarks(regionBaseObj.transform, terrain, placed);

        return regionBaseObj;
    }

    List<(LandmarkSO landmark, Vector3 position)> PlaceLandmarks()
    {
        List<(LandmarkSO landmark, Vector3 position)> placed = new();

        foreach (LandmarkSO landmark in landmarks)
        {
            int count = Random.Range(landmark.Count.x, landmark.Count.y + 1);

            for (int i = 0; i < count; i++)
                TryPlaceLandmark(landmark, placed);
        }

        return placed;
    }

    void TryPlaceLandmark(LandmarkSO landmark, List<(LandmarkSO landmark, Vector3 position)> placed)
    {
        Vector3 bestPoint = Vector3.zero;
        float bestGap = landmarkSpacing;
        bool found = false;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector3 point = RandomPointInRing(landmark.Radius);
            float gap = GetGap(point, landmark.Radius, placed);

            if (gap >= bestGap)
            {
                bestPoint = point;
                bestGap = gap;
                found = true;
            }
        }

        if (found)
            placed.Add((landmark, bestPoint));
    }

    void SpawnLandmarks(Transform parent, RegionTerrain terrain, List<(LandmarkSO landmark, Vector3 position)> placed)
    {
        foreach ((LandmarkSO landmark, Vector3 position) in placed)
        {
            Vector3 ground = position + Vector3.up * terrain.GetHeight(position);
            Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            Instantiate(landmark.LandmarkObject, ground, rotation, parent);
        }
    }

    // Empty space between this landmark's edge and the nearest placed landmark's edge
    float GetGap(Vector3 point, float landmarkRadius, List<(LandmarkSO landmark, Vector3 position)> placed)
    {
        float gap = float.MaxValue;

        foreach ((LandmarkSO landmark, Vector3 position) in placed)
            gap = Mathf.Min(gap, Vector3.Distance(point, position) - landmarkRadius - landmark.Radius);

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