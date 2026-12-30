using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class RoomStartShrine : MonoBehaviour, IInteractable
{
    [Header("Spawning")]
    [SerializeField] List<EnemyAI> enemies;
    [SerializeField] float spawnRadius = 10f;
    [SerializeField] float spawnDelay = 1f;

    [Header("Shockwave")]
    [SerializeField] MeshFilter shockwavePrefab;
    [SerializeField] float expandDuration = 1f;
    [SerializeField] float fadeDuration = 0.5f;

    public string Prompt => "Summon the Horde";

    public void Interact()
    {
        gameObject.layer = 0;
        PlayShockwave();
    }

    void PlayShockwave()
    {
        MeshFilter shockwave = Instantiate(shockwavePrefab, transform.position, Quaternion.identity, transform.parent);
        Material material = shockwave.GetComponent<MeshRenderer>().material;

        float scale = spawnRadius / shockwave.sharedMesh.bounds.extents.x;
        shockwave.transform.localScale = Vector3.zero;

        DOTween.Sequence()
            .Append(shockwave.transform.DOScale(scale, expandDuration).SetEase(Ease.OutCubic))
            .Append(material.DOFade(0.25f, "_Color", fadeDuration))
            .SetLink(shockwave.gameObject)
            .OnComplete(() =>
            {
                StartCoroutine(SpawnEnemies());
            });
    }

    IEnumerator SpawnEnemies()
    {
        foreach (EnemyAI enemy in enemies)
        {
            yield return new WaitForSeconds(spawnDelay);
            Spawn(enemy);
        }
    }

    void Spawn(EnemyAI prefab)
    {
        Vector2 circle = Random.insideUnitCircle * spawnRadius;
        Vector3 position = transform.position + new Vector3(circle.x, 0f, circle.y);

        Instantiate(prefab, position, Quaternion.identity, transform.parent);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}