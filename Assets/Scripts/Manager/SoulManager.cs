using DG.Tweening;
using UnityEngine;

public class SoulManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject soulPrefab;

    [Header("Flight")]
    [SerializeField] Vector2 flightTime = new(0.8f, 1.2f);
    [SerializeField] float startHeight = 1f;
    [SerializeField] Ease ease = Ease.InQuad;

    [Header("Noise")]
    [SerializeField] float noiseAmount = 1.5f;
    [SerializeField] float noiseFrequency = 3f;

    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        EnemyAI.OnAnyEnemyKilled += SpawnSoul;
    }

    void OnDisable()
    {
        EnemyAI.OnAnyEnemyKilled -= SpawnSoul;
    }

    void SpawnSoul(EnemyAI enemy)
    {
        Vector3 start = enemy.transform.position + Vector3.up * startHeight;
        Transform soul = Instantiate(soulPrefab, start, Quaternion.identity).transform;

        Vector3 seed = Random.insideUnitSphere * 100f;

        DOVirtual.Float(0f, 1f, Random.Range(flightTime.x, flightTime.y), t =>
        {
            Vector3 end = PlayerState.Instance.GetPlayerTransform().position;
            Vector3 direction = (end - start).normalized;

            Vector3 side = Vector3.Cross(direction, Vector3.up).normalized;
            Vector3 up = Vector3.Cross(side, direction);

            float fade = 1f - t;
            float time = t * noiseFrequency;

            Vector3 noise = side * (Mathf.PerlinNoise(seed.x, time + seed.y) - 0.5f) + up * (Mathf.PerlinNoise(seed.z, time + seed.y) - 0.5f);

            soul.position = Vector3.Lerp(start, end, t) + noise * noiseAmount * fade;
        })
        .SetEase(ease)
        .OnComplete(() =>
        {
            // Add player currency
            PlayerState.Instance.AddCurrency(10);
            audioSource.Play();

            // Get the cube mesh
            soul.GetComponentInChildren<MeshRenderer>().enabled = false;

            Destroy(soul.gameObject, 2f);
        });
    }

}