using MTM101BaldAPI.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ItsBaldiTimeReworked.Main
{
    public class TitleCardAnimations : MonoBehaviour
    {
        public sealed class TitleCardThings
        {
            public string TitleCardName = "NoName";
            public Sprite? TitleCardBackSprite;
            public Sprite? TitleCardTitleSprite;
            public SoundObject? TitleCardSound;
            public TitleCardThings()
            {
            }
        }
        public static List<TitleCardThings> AllTitleCards = new List<TitleCardThings>();

        public static void SetupTitleCard(CoreGameManager coreGameManager, BaseGameManager baseGameManager, string? titleCardName = null)
        {
            if (coreGameManager == null || baseGameManager == null || AllTitleCards.Count <= 0)
            {
                return;
            }
            Canvas TitleCardCanvas = UIHelpers.CreateBlankUIScreen("TitleCard", true, true);
            TitleCardCanvas.planeDistance = 0.31f;
            TitleCardCanvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
            CanvasScaler canvasScaler = TitleCardCanvas.gameObject.GetComponent<CanvasScaler>();
            canvasScaler.referenceResolution = new Vector2(1280f, 720f);

            TitleCardThings titleCard;
            if (titleCardName == null)
            {
                titleCard = AllTitleCards[Random.Range(0, AllTitleCards.Count - 1)];
            }
            else
            {
                titleCard = AllTitleCards.First(x => x.TitleCardName == titleCardName);
                if (titleCard == null)
                {
                    return;
                }
            }

            Image TitleCardBack = new GameObject("TitleCardBack").AddComponent<Image>();
            TitleCardBack.transform.SetParent(TitleCardCanvas.transform, false);
            TitleCardBack.rectTransform.anchoredPosition3D = Vector3.zero;
            TitleCardBack.rectTransform.sizeDelta = new Vector2(1280f, 720f);
            TitleCardBack.rectTransform.localScale = Vector3.one;
            if (titleCard.TitleCardBackSprite == null)
            {
                TitleCardBack.color = Color.clear;
            }
            else
            {
                TitleCardBack.sprite = titleCard.TitleCardBackSprite;
            }

            Image TitleCardTitle = new GameObject("TitleCardTitle").AddComponent<Image>();
            TitleCardTitle.transform.SetParent(TitleCardCanvas.transform, false);
            TitleCardTitle.rectTransform.anchoredPosition3D = Vector3.zero;
            TitleCardTitle.rectTransform.sizeDelta = new Vector2(1280f, 720f);
            TitleCardTitle.rectTransform.localScale = Vector3.one;
            if (titleCard.TitleCardBackSprite == null)
            {
                TitleCardTitle.color = Color.clear;
            }
            else
            {
                TitleCardTitle.sprite = titleCard.TitleCardTitleSprite;
            }

            RawImage Flash = new GameObject("Flash").AddComponent<RawImage>();
            Flash.transform.SetParent(TitleCardCanvas.transform);
            Flash.color = Color.clear;
            Flash.rectTransform.anchoredPosition3D = Vector3.zero;
            Flash.transform.localScale = Vector3.one * 3f;
            Flash.rectTransform.anchorMin = new Vector2(0f, 0f);
            Flash.rectTransform.anchorMax = new Vector2(1f, 1f);

            TitleCardAnimations me = TitleCardCanvas.gameObject.AddComponent<TitleCardAnimations>();
            me.coreGameManager = coreGameManager;
            me.baseGameManager = baseGameManager;
            me.Flash = Flash;
            me.sound = titleCard.TitleCardSound;
            me.TitleCardBack = TitleCardBack;
            me.TitleCardTitle = TitleCardTitle;

            TitleCardBack.gameObject.SetActive(false);
            TitleCardTitle.gameObject.SetActive(false);
        }

        public CoreGameManager? coreGameManager;
        public BaseGameManager? baseGameManager;
        public Image? TitleCardBack;
        public Image? TitleCardTitle;
        public RawImage? Flash;
        public SoundObject? sound;

        public void Awake()
        {
            if (!gameObject.TryGetComponent<Canvas>(out _))
            {
                Destroy(this);
            }
            StartCoroutine(Action());
        }

        public IEnumerator Action()
        {
            yield return new WaitWhile(() => coreGameManager == null);
            yield return new WaitWhile(() => baseGameManager == null);
            yield return new WaitWhile(() => TitleCardBack == null);
            yield return new WaitWhile(() => TitleCardTitle == null);
            yield return new WaitWhile(() => Flash == null);

            coreGameManager.GetCamera(0).SetControllable(false);
            coreGameManager.GetPlayer(0).plm.Entity.SetFrozen(true);
            baseGameManager.Ec.PauseEnvironment(true);
            coreGameManager.disablePause = true;

            float timer = 0f;
            while (timer < 1f)
            {
                coreGameManager.disablePause = true;
                Flash.color = new Color(0f, 0f, 0f, timer);
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            while (!coreGameManager.readyToStart)
            {
                coreGameManager.disablePause = true;
                yield return null;
            }
            timer = 0f;
            while (timer < 0.5f)
            {
                coreGameManager.disablePause = true;
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            yield return new WaitUntil(() => baseGameManager?.Ec.Npcs.Count > 0);
            if (Other.ShouldBTPlayMus(baseGameManager) && sound != null)
            {
                yield return BaldiTimeActions.StopAllMus(baseGameManager);
                coreGameManager.audMan.PlaySingle(sound);
            }

            TitleCardBack.gameObject.SetActive(true);
            TitleCardTitle.gameObject.SetActive(true);

            timer = 0f;
            while (timer < 0.5f)
            {
                Flash.color = new Color(0f, 0f, 0f, 1f - timer * 2f);
                TitleCardTitle.rectTransform.anchoredPosition = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            timer = 0f;
            while (timer < 3.5f)
            {
                TitleCardTitle.rectTransform.anchoredPosition = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            timer = 0f;
            while (timer < 0.5f)
            {
                if (coreGameManager == null)
                {
                    yield break;
                }
                Flash.color = new Color(0f, 0f, 0f, timer * 2f);
                TitleCardTitle.rectTransform.anchoredPosition = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            Destroy(TitleCardBack.gameObject);
            Destroy(TitleCardTitle.gameObject);

            coreGameManager.GetCamera(0).SetControllable(true);
            coreGameManager.GetPlayer(0).plm.Entity.SetFrozen(false);
            baseGameManager.Ec.PauseEnvironment(false);
            coreGameManager.disablePause = false;

            if (Other.ShouldBTPlayMus(baseGameManager) && BaldiTimeManager.Instance != null)
            {
                if (BasePlugin.Instance.ConfigAlwaysWarTimer.Value && CustomAudioPlayer.Instance != null)
                {
                    if (!Other.ShouldBTSpawnNpcs(baseGameManager))
                    {
                        AudioClip clip = Other.GetClipFromAssetManWithPacksCompats("BT_War");
                        if (clip.length > 0.5f)
                        {
                            CustomAudioPlayer.Instance.Play(clip, true, false);
                        }
                    }
                }
                else
                {
                    BaldiTimeManager.Instance.PlaySpoopMusic();
                }
            }

            timer = 0f;
            while (timer < 0.5f)
            {
                if (coreGameManager == null)
                {
                    yield break;
                }
                Flash.color = new Color(0f, 0f, 0f, 1f - timer * 2f);
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            Destroy(Flash.gameObject);
            Destroy(gameObject);

            yield break;
        }
    }
}
