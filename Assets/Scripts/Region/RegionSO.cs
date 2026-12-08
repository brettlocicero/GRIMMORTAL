using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RegionSO", menuName = "Scriptable Objects/RegionSO")]
public class RegionSO : ScriptableObject
{
    [SerializeField] string regionName;
    [SerializeField] RoomObject[] rooms;

    [Header("Object Spawning")]
    [SerializeField] float regionRadius = 500f;
    [SerializeField] LayerMask groundMask;

    [Header("Shrine Spawning")]
    [SerializeField] int shrineCount = 3;
    [SerializeField] ShrineObject[] shrines;

    [Header("Ambience")]
    [SerializeField] Material skybox;
    [SerializeField] Color ambientSkyColor;
    [SerializeField] Color fogColor;
    [SerializeField] Color sunColor;
    [SerializeField] AudioClip regionAmbience;
    [SerializeField] float regionAmbienceVolume = 0.05f;

    public string RegionName => regionName;
    public int RoomCount => rooms.Length;

    public RoomObject SpawnRoom(int roomIndex, Vector3 position, System.Random rng)
    {
        RoomObject prefab = rooms[rng.Next(rooms.Length)];
        return Instantiate(prefab, position, Quaternion.identity);
    }

    public void SpawnShrines(RoomObject room, System.Random rng)
    {
        int count = shrines.Length > 0 ? shrineCount : 0;
        float rayHeight = 50f;
        for (int i = 0; i < count; i++)
        {
            float angle = (float)rng.NextDouble() * Mathf.PI * 2f;
            float distance = Mathf.Sqrt((float)rng.NextDouble()) * regionRadius;

            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * distance;
            Vector3 origin = room.transform.position + offset + Vector3.up * rayHeight;

            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, rayHeight * 2f, groundMask))
            {
                ShrineObject prefab = shrines[rng.Next(shrines.Length)];
                Instantiate(prefab, hit.point, Quaternion.identity, room.transform);
            }
        }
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