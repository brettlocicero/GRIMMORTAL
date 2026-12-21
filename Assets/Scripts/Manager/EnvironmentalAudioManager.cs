using DG.Tweening;
using UnityEngine;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public class EnvironmentalAudioManager : MonoBehaviour
{
    public static EnvironmentalAudioManager Instance;

    [SerializeField] AudioSource audioSource;
    [SerializeField] float fadeTime = 1f;

    void Awake()
    {
        Instance = this;
        audioSource.loop = true;
    }

    public void Play(AudioClip clip, float volume = 0.05f)
    {
        audioSource.DOKill();

        DOTween.Sequence()
            .Append(audioSource.DOFade(0f, fadeTime))
            .AppendCallback(() => SwapClip(clip))
            .Append(audioSource.DOFade(volume, fadeTime))
            .SetTarget(audioSource);
    }

    void SwapClip(AudioClip clip)
    {
        audioSource.clip = clip;
        audioSource.Play();
    }
}