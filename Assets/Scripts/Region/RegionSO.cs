using UnityEngine;

[CreateAssetMenu(fileName = "RegionSO", menuName = "Scriptable Objects/RegionSO")]
public class RegionSO : ScriptableObject
{
    [SerializeField] string regionName;

    [Header("")]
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
        Transform spot = region.transform;

        for (int i = 0; i < roomCount; i++)
        {
            if (i == 0) 
                spot = Spawn(entranceRoom, spot, region.transform);
            else 
                spot = Spawn(rooms[Random.Range(0, rooms.Length)], spot, region.transform);
        }

        return region;
    }

    Transform Spawn(RoomObject prefab, Transform spot, Transform parent)
    {
        return Instantiate(prefab, spot.position, spot.rotation, parent).Connector;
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