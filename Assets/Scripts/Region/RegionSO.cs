using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "RegionSO", menuName = "Scriptable Objects/RegionSO")]
public class RegionSO : ScriptableObject
{
    [SerializeField] string regionName;

    [Header("Rooms")]
    [SerializeField] RoomObject entranceRoom;
    [SerializeField] RoomObject[] rooms;
    [SerializeField] int roomCount = 5;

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
        GameObject region = new(regionName);
        List<Transform> openSpots = new();
        List<Transform> deadEnds = new();

        Spawn(entranceRoom, region.transform, region.transform, openSpots);

        while (region.transform.childCount < roomCount && openSpots.Count > 0)
        {
            Transform spot = openSpots[Random.Range(0, openSpots.Count)];
            openSpots.Remove(spot);

            RoomObject[] fitting = rooms.Where(room => room.Fits(spot)).ToArray();

            if (fitting.Length > 0)
                Spawn(fitting[Random.Range(0, fitting.Length)], spot, region.transform, openSpots);
            else
                deadEnds.Add(spot);
        }

        return region;
    }

    void Spawn(RoomObject prefab, Transform spot, Transform parent, List<Transform> openSpots)
    {
        RoomObject room = Instantiate(prefab, spot.position, spot.rotation, parent);
        openSpots.AddRange(room.Connectors);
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