using MTM101BaldAPI;
using UnityEngine;

namespace ItsBaldiTimeReworked.Main
{
    public class PauseMusicPlayer : MonoBehaviour
    {
        public static PauseMusicPlayer? Instance { get; internal set; }
        public AudioSource? AudioSource;

        public void Awake()
        {
            Instance = this;
            Initialize();
        }

        public void Update()
        {
            if (AudioSource == null || BasePlugin.Instance?.ConfigMusicVolume == null)
            {
                return;
            }
            AudioSource.volume = BasePlugin.Instance.ConfigMusicVolume.Value / 10f;
        }

        public void Initialize()
        {
            AudioSource = gameObject.GetOrAddComponent<AudioSource>();
            AudioSource.playOnAwake = false;
            AudioSource.ignoreListenerPause = true;
        }

        public void Play()
        {
            if (AudioSource == null)
            {
                return;
            }
            AudioClip clip = Other.GetClipFromAssetManWithPacksCompats("BT_LeaningDream");
            if (clip.length > 0.5f)
            {
                AudioSource.clip = clip;
                AudioSource.loop = true;
                AudioSource.Play();
            }
        }

        public void Stop()
        {
            if (AudioSource == null)
            {
                return;
            }
            AudioSource.Stop();
        }
    }
}
