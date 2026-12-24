using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Terrain), typeof(TerrainCollider))]
public class RegionTerrain : MonoBehaviour
{
    // Normalized height that sits at world Y = 0
    const float GroundLevel = 0.5f;

    [Header("Hills")]
    [SerializeField] float hillHeight = 30f;
    [SerializeField] float hillSize = 120f;

    [Header("Flat Areas")]
    [SerializeField] float spawnFlatRadius = 30f;
    [SerializeField] float blendDistance = 30f;

    Terrain terrain;
    TerrainData data;
    Vector2 noiseOffset;

    public void Generate(float regionRadius, List<(LandmarkSO landmark, Vector3 position)> placed)
    {
        terrain = GetComponent<Terrain>();

        // Work on a copy so the terrain asset is never overwritten
        data = Instantiate(terrain.terrainData);

        float size = regionRadius * 2f;
        int resolution = data.heightmapResolution;
        float[,] heights = new float[resolution, resolution];

        noiseOffset = new Vector2(Random.Range(0f, 1000f), Random.Range(0f, 1000f));

        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                Vector2 point = new Vector2(x, z) / (resolution - 1) * size - Vector2.one * regionRadius;
                heights[z, x] = HeightAt(point, placed);
            }
        }

        data.size = new Vector3(size, hillHeight, size);
        data.SetHeights(0, 0, heights);

        terrain.terrainData = data;
        GetComponent<TerrainCollider>().terrainData = data;

        transform.position = new Vector3(-regionRadius, -hillHeight * GroundLevel, -regionRadius);
    }

    public float GetHeight(Vector3 position)
    {
        return terrain.SampleHeight(position) + transform.position.y;
    }

    float HeightAt(Vector2 point, List<(LandmarkSO landmark, Vector3 position)> placed)
    {
        float height = Flatten(Noise(point), point, Vector2.zero, spawnFlatRadius, GroundLevel);

        foreach ((LandmarkSO landmark, Vector3 position) in placed)
        {
            Vector2 center = new(position.x, position.z);
            height = Flatten(height, point, center, landmark.Radius, Noise(center));
        }

        return height;
    }

    // Fully flat inside the radius, then eases back into the hills
    float Flatten(float height, Vector2 point, Vector2 center, float radius, float flatHeight)
    {
        float blend = Mathf.InverseLerp(radius, radius + blendDistance, Vector2.Distance(point, center));

        return Mathf.Lerp(flatHeight, height, Mathf.SmoothStep(0f, 1f, blend));
    }

    float Noise(Vector2 point)
    {
        Vector2 sample = noiseOffset + point / hillSize;

        return Mathf.PerlinNoise(sample.x, sample.y);
    }

    void OnDestroy()
    {
        Destroy(data);
    }
}