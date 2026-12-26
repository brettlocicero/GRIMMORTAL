using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Terrain), typeof(TerrainCollider))]
public class RegionTerrain : MonoBehaviour
{
    // Normalized hill height that sits at world Y = 0
    const float GroundLevel = 0.5f;

    [Header("Hills")]
    [SerializeField] float hillHeight = 30f;
    [SerializeField] float hillSize = 120f;

    [Header("Flat Areas")]
    [SerializeField] float spawnFlatRadius = 30f;
    [SerializeField] float blendDistance = 30f;

    [Header("Void Edge")]
    [SerializeField] float falloffDistance = 60f;
    [SerializeField] float edgeNoise = 40f;
    [SerializeField] float voidDepth = 5f;

    [Header("Grass")]
    [SerializeField] int detailResolution = 1024;
    [SerializeField] int grassPerCell = 1;

    Terrain terrain;
    TerrainData data;
    Vector2 noiseOffset;

    public float EdgeWidth => falloffDistance + edgeNoise;

    public void Generate(float regionRadius, List<(LandmarkSO landmark, Vector3 position)> placed)
    {
        terrain = GetComponent<Terrain>();

        // Work on a copy so the terrain asset is never overwritten
        data = Instantiate(terrain.terrainData);

        float size = regionRadius * 2f;
        float totalHeight = hillHeight + voidDepth;
        int resolution = data.heightmapResolution;
        float[,] heights = new float[resolution, resolution];

        noiseOffset = new Vector2(Random.Range(0f, 1000f), Random.Range(0f, 1000f));

        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                Vector2 point = new Vector2(x, z) / (resolution - 1) * size - Vector2.one * regionRadius;
                float landHeight = voidDepth + HeightAt(point, placed) * hillHeight;

                heights[z, x] = landHeight * LandAt(point, regionRadius) / totalHeight;
            }
        }

        data.size = new Vector3(size, totalHeight, size);
        data.SetHeights(0, 0, heights);
        // PaintGrass(regionRadius, placed);

        terrain.terrainData = data;
        GetComponent<TerrainCollider>().terrainData = data;

        transform.position = new Vector3(-regionRadius, -voidDepth - hillHeight * GroundLevel, -regionRadius);
    }

    void PaintGrass(float regionRadius, List<(LandmarkSO landmark, Vector3 position)> placed)
    {
        data.SetDetailResolution(detailResolution, 32);
        data.SetDetailScatterMode(DetailScatterMode.InstanceCountMode);

        int resolution = data.detailResolution;
        float cellSize = regionRadius * 2f / resolution;
        int[,] grass = new int[resolution, resolution];

        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                Vector2 point = new Vector2(x + 0.5f, z + 0.5f) * cellSize - Vector2.one * regionRadius;

                if (CanGrow(point, regionRadius, placed))
                    grass[z, x] = grassPerCell;
            }
        }

        data.SetDetailLayer(0, 0, 0, grass);
    }

    bool CanGrow(Vector2 point, float regionRadius, List<(LandmarkSO landmark, Vector3 position)> placed)
    {
        // Anything below 1 is on the falloff slope or in the void
        bool canGrow = LandAt(point, regionRadius) >= 1f;

        foreach ((LandmarkSO landmark, Vector3 position) in placed)
            canGrow &= Vector2.Distance(point, new Vector2(position.x, position.z)) > landmark.Radius;

        return canGrow;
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

    // 1 on the island, easing down to 0 at the noisy edge
    float LandAt(Vector2 point, float regionRadius)
    {
        float edge = regionRadius - Noise(point * 3f) * edgeNoise;
        float land = Mathf.InverseLerp(edge, edge - falloffDistance, point.magnitude);

        return Mathf.SmoothStep(0f, 1f, land);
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