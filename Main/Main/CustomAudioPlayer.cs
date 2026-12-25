using ItsBaldiTimeReworked.OtherStuff;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ItsBaldiTimeReworked.Main
{
    public class CustomAudioPlayer : MonoBehaviour
    {
        public static CustomAudioPlayer? Instance { get; internal set; }

        public AudioSource? audioSource1, audioSource2, audioSourceSecret;
        public int idk = 1;
        public float VolumeMax => BasePlugin.Instance.ConfigMusicVolume.Value / 10f;
        public List<IEnumerator> enumerators = new List<IEnumerator>();
        public bool isFadeing = false;
        public IEnumerator? queue;
        public bool isPlayingSecrctRoomMusic = false;

        public void Awake()
        {
            Initialize();
            Instance = this;
        }

        public void Ondestroy()
        {
            Singleton<MusicManager>.Instance.SetMidiVolume(1f);
        }

        public void Initialize()
        {
            idk = 1;
            isFadeing = false;

            AudioSource Fast()
            {
                var audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
                audioSource.spatialBlend = 0f;
                audioSource.ignoreListenerPause = false;
                audioSource.volume = 1f * VolumeMax;
                audioSource.ignoreListenerVolume = false;
                return audioSource;
            }

            audioSource1 = Fast();
            audioSource2 = Fast();
            audioSourceSecret = Fast();

            enumerators = new List<IEnumerator>();
        }

        public void Update()
        {
            if (!isFadeing && audioSource1 != null && audioSource2 != null)
            {
                audioSource1.volume = 1f * VolumeMax;
                audioSource2.volume = 1f * VolumeMax;
            }
        }

        public void StopAllCoroutinesIguess()
        {
            if (enumerators.Count <= 0)
            {
                return;
            }
            while (enumerators.Count > 0)
            {
                StopCoroutine(enumerators[0]);
                enumerators.RemoveAt(0);
            }
        }

        public void StartCoroutineIguess(IEnumerator enumerator)
        {
            enumerators.Add(enumerator);
            StartCoroutine(enumerator);
        }

        public void UpdateSecretMus(bool start)
        {
            if (audioSource1 == null || audioSource2 == null || audioSourceSecret == null || BaldiTimeManager.AllSecretRoomMusics.Count < 0)
            {
                return;
            }
            if (start)
            {
                if (!isPlayingSecrctRoomMusic)
                {
                    Singleton<MusicManager>.Instance.PauseMidi(true);
                    isPlayingSecrctRoomMusic = true;
                    audioSource1.Pause();
                    audioSource2.Pause();
                    audioSourceSecret.clip = BaldiTimeManager.AllSecretRoomMusics[Random.Range(0, BaldiTimeManager.AllSecretRoomMusics.Count - 1)];
                    audioSourceSecret.loop = true;
                    audioSourceSecret.Play();
                }
            }
            else
            {
                Singleton<MusicManager>.Instance.PauseMidi(false);
                isPlayingSecrctRoomMusic = false;
                audioSource1.UnPause();
                audioSource2.UnPause();
                audioSourceSecret.Stop();
            }
        }

        public void Play(AudioClip audioClip, bool isLoop = false, bool fade = false)
        {
            if (audioClip != null && audioSource1 != null && audioSource2 != null)
            {
                if (fade)
                {
                    StopAllCoroutinesIguess();
                    if (idk == 1)
                    {
                        idk = 2;
                        StartCoroutineIguess(FadeIn(audioSource2));
                        StartCoroutineIguess(FadeOut(audioSource1));
                        PlayAudioClip(audioClip, isLoop, audioSource2);
                    }
                    else
                    {
                        idk = 1;
                        StartCoroutineIguess(FadeIn(audioSource1));
                        StartCoroutineIguess(FadeOut(audioSource2));
                        PlayAudioClip(audioClip, isLoop, audioSource1);
                    }
                }
                else
                {
                    idk = 1;
                    Stop();
                    audioSource1.volume = 1f * VolumeMax;
                    audioSource2.volume = 1f * VolumeMax;
                    PlayAudioClip(audioClip, isLoop, audioSource1);
                }
            }
        }
        public void Queue(AudioClip audioClip1, AudioClip audioClip2, bool fade = false)
        {
            if (audioClip1 != null && audioClip2 != null && audioSource1 != null && audioSource2 != null)
            {
                if (queue != null)
                {
                    StopCoroutine(queue);
                }
                if (fade)
                {
                    if (idk == 1)
                    {
                        idk = 2;
                        StartCoroutineIguess(FadeIn(audioSource2));
                        StartCoroutineIguess(FadeOut(audioSource1));
                        queue = QueueAction(audioClip1, audioClip2, audioSource2);
                        StartCoroutineIguess(queue);
                    }
                    else
                    {
                        idk = 1;
                        StartCoroutineIguess(FadeIn(audioSource1));
                        StartCoroutineIguess(FadeOut(audioSource2));
                        queue = QueueAction(audioClip1, audioClip2, audioSource2);
                        StartCoroutineIguess(QueueAction(audioClip1, audioClip2, audioSource1));
                    }
                }
                else
                {
                    idk = 1;
                    Stop();
                    audioSource1.volume = 1f * VolumeMax;
                    audioSource2.volume = 1f * VolumeMax;
                    queue = QueueAction(audioClip1, audioClip2, audioSource1);
                    StartCoroutineIguess(queue);
                }
            }
        }
        public void Stop(bool instant = true)
        {
            if (audioSource1 != null && audioSource2 != null)
            {
                StopAllCoroutinesIguess();
                if (instant)
                {
                    audioSource1.Stop();
                    audioSource2.Stop();
                }
                else
                {
                    StartCoroutineIguess(FadeOut(audioSource1));
                    StartCoroutineIguess(FadeOut(audioSource2));
                }
            }
        }

        public IEnumerator Meatophobia(Notebook notebook, BaseGameManager baseGameManager)
        {
            if (audioSource1 != null && audioSource2 != null && BaldiTimeManager.Instance != null)
            {
                AudioClip audioClip = Other.GetClipFromAssetManWithPacksCompats("BT_Meatophobia");
                PlayerManager player = Singleton<CoreGameManager>.Instance.GetPlayer(0);
                /*
                SpriteRenderer spriteRenderer = notebook.ReflectionGetVariable("sprite") as SpriteRenderer;
                spriteRenderer.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Notebook_John");*/
                var i = notebook.GetComponentInChildren<CustomNotebookSprites>(true);
                if (i != null)
                {
                    i.gameObject.SetActive(true);
                    i.transform.parent.Find("ItemSprite").gameObject.SetActive(false);
                }
                else
                {
                    BasePlugin.LogStatic("i == null");
                }
                if (!Other.ShouldBTPlayMus(baseGameManager))
                {
                    yield break;
                }
                if (audioClip == null)
                {
                    Debug.LogWarning("Oh Fxxk Why BT_Meatophobia == null?");
                    yield break;
                }
                yield return null;
                if (idk == 1)
                {
                    audioSource2.Stop();
                    audioSource2.clip = audioClip;
                    audioSource2.loop = true;
                    audioSource2.Play();
                    while (!BaldiTimeManager.Instance.itsBaldiTime)
                    {
                        isFadeing = true;

                        if (notebook == null || player == null)
                        {
                            yield break;
                        }
                        float dist = Vector3.Distance(notebook.transform.position, player.transform.position);
                        if (dist <= 20f)
                        {
                            audioSource2.volume = 1f * VolumeMax;
                            audioSource1.volume = 0f;
                            Singleton<MusicManager>.Instance.SetMidiVolume(0f);
                        }
                        else if (dist <= 50f)
                        {
                            audioSource2.volume = (1f - (dist - 20f) / 30f) * VolumeMax;
                            audioSource1.volume = ((dist - 20f) / 30f) * VolumeMax;
                            Singleton<MusicManager>.Instance.SetMidiVolume((dist - 20f) / 30f);
                        }
                        else
                        {
                            audioSource2.volume = 0f;
                            audioSource1.volume = 1f * VolumeMax;
                            Singleton<MusicManager>.Instance.SetMidiVolume(1f);
                        }
                        yield return null;
                    }
                }
                else
                {
                    audioSource1.Stop();
                    audioSource1.clip = audioClip;
                    audioSource1.loop = true;
                    audioSource1.Play();
                    while (!BaldiTimeManager.Instance.itsBaldiTime)
                    {
                        isFadeing = true;

                        if (notebook == null || player == null)
                        {
                            yield break;
                        }
                        float dist = Vector3.Distance(notebook.transform.position, player.transform.position);
                        if (dist <= 20f)
                        {
                            audioSource1.volume = 1f * VolumeMax;
                            audioSource2.volume = 0f;
                            Singleton<MusicManager>.Instance.SetMidiVolume(0f);
                        }
                        else if (dist <= 50f)
                        {
                            audioSource1.volume = (1f - (dist - 20f) / 30f) * VolumeMax;
                            audioSource2.volume = ((dist - 20f) / 30f) * VolumeMax;
                            Singleton<MusicManager>.Instance.SetMidiVolume((dist - 20f) / 30f);
                        }
                        else
                        {
                            audioSource1.volume = 0f;
                            audioSource2.volume = 1f * VolumeMax;
                            Singleton<MusicManager>.Instance.SetMidiVolume(1f);
                        }
                        yield return null;
                    }
                }
                isFadeing = false;
                if (i != null)
                {
                    i.gameObject.SetActive(false);
                }
                Singleton<MusicManager>.Instance.SetMidiVolume(1f);
            }
            yield break;
        }

        private void PlayAudioClip(AudioClip audioClip, bool isLoop, AudioSource audioSource)
        {
            if (audioClip != null)
            {
                audioSource.Stop();
                audioSource.clip = audioClip;
                audioSource.loop = isLoop;
                audioSource.Play();
            }
        }

        private IEnumerator FadeIn(AudioSource audioSource)
        {
            float timer = 0f;
            audioSource.volume = 0f;
            while (timer < 1f)
            {
                isFadeing = true;

                audioSource.volume = timer * VolumeMax;
                timer += Time.deltaTime;
                yield return null;
            }
            audioSource.volume = 1f * VolumeMax;

            isFadeing = false;
            yield break;
        }

        private IEnumerator FadeOut(AudioSource audioSource)
        {
            float timer = 1f;
            audioSource.volume = 1f * VolumeMax;
            while (timer > 0f)
            {
                isFadeing = true;

                audioSource.volume = timer * VolumeMax;
                timer -= Time.deltaTime;
                yield return null;
            }
            audioSource.Stop();
            audioSource.volume = 1f * VolumeMax;

            isFadeing = false;
            yield break;
        }

        private IEnumerator QueueAction(AudioClip audioClip1, AudioClip audioClip2, AudioSource audioSource)
        {
            var old = queue;
            PlayAudioClip(audioClip1, false, audioSource);
            while (audioSource.isPlaying || isPlayingSecrctRoomMusic || (AudioListener.pause && !audioSource.ignoreListenerPause))
            {
                yield return null;
            }
            if (queue == old)
            {
                PlayAudioClip(audioClip2, true, audioSource);
                queue = null;
            }
            yield break;
        }
    }
}
