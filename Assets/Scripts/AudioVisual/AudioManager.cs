using UnityEngine;

namespace TaxiRush2D
{
    /// <summary>
    /// Owner: Fares Sellami
    /// Central AudioManager for BGM (menu, daytime, night/rush) and balanced SFX.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("SFX Clips")]
        [SerializeField] private AudioClip crashClip;
        [SerializeField] private AudioClip pickupClip;
        [SerializeField] private AudioClip cashClip;
        [SerializeField] private AudioClip nitroClip;
        [SerializeField] private AudioClip hornClip;
        [SerializeField] private AudioClip sirenClip;
        [SerializeField] private AudioClip buttonClickClip;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void PlayBGM(AudioClip clip, float volume = 0.5f)
        {
            if (bgmSource == null || clip == null) return;
            bgmSource.clip = clip;
            bgmSource.volume = volume;
            bgmSource.loop = true;
            bgmSource.Play();
        }

        public void PlaySFX(AudioClip clip, float volume = 1f)
        {
            if (sfxSource == null || clip == null) return;
            sfxSource.PlayOneShot(clip, volume);
        }

        // TODO (Fares Sellami): Add convenience methods (PlayCrash, PlayPickup, PlayCash, PlayNitro, PlayButtonClick)
        // and volume balance settings across all 3 levels.
    }
}
