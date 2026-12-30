using System.Collections;
using Unity.AI.Navigation;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.AI;

[NoAutoStaticsCleanup]
public class RegionGenerator : MonoBehaviour
{
    public static RegionGenerator Instance;

    [SerializeField] Animator playerTransitionAnimator;
    [SerializeField] GameObject hubObjects;
    [SerializeField] RegionSO hubRegion;

    [Header("Navigation")]
    [SerializeField] LayerMask navMeshMask;

    GameObject regionObject;
    AudioSource audioSource;

    void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public void GenerateRegion(RegionSO region)
    {
        GenerateRegion(region, System.Guid.NewGuid().GetHashCode());
    }

    public void GenerateRegion(RegionSO region, int seed)
    {
        Debug.Log($"Generating {region.RegionName} with seed {seed}");

        StartCoroutine(GenerateRegionWorker(region, seed));
    }

    IEnumerator GenerateRegionWorker(RegionSO region, int seed)
    {
        playerTransitionAnimator.SetTrigger("RegionEnter");
        audioSource.Play();
        RunStats.Instance.Reset();

        yield return new WaitForSeconds(1f);

        hubObjects.SetActive(false);

        Random.InitState(seed);
        regionObject = region.SpawnRegion();
        BuildNavMesh();
        region.SetRegionAmbience();
    }

    void BuildNavMesh()
    {
        NavMeshSurface surface = regionObject.AddComponent<NavMeshSurface>();
        surface.collectObjects = CollectObjects.Children;
        surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        surface.layerMask = navMeshMask;
        surface.BuildNavMesh();
    }

    public void ReturnToHub()
    {
        if (regionObject)
            Destroy(regionObject);

        hubObjects.SetActive(true);
        hubRegion.SetRegionAmbience();
    }
}