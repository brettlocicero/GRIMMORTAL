using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RegionSO", menuName = "Scriptable Objects/RegionSO")]
public class RegionSO : ScriptableObject
{
    [SerializeField] string regionName;
    [SerializeField] RoomObject[] rooms;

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