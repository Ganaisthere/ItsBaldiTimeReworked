using ItsBaldiTimeReworked.Effects;
using MTM101BaldAPI.Reflection;
using MTM101BaldAPI.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ItsBaldiTimeReworked.Main
{
    public class GameoverAnimations : MonoBehaviour
    {
        public static GameoverAnimations? Instance { get; internal set; }
        public static List<Sprite> GameoverExtraBackGrounds = new List<Sprite>();

        public Canvas? MyCanvas;
        public Image? BG, EXBG, TimesUpTextImage, Explosion, Student, Flash;
        public AudioSource? effect, music;
        public IEnumerator? oldPlaying;

        public static GameoverAnimations Setup()
        {
            if (Instance == null)
            {
                Canvas canvas = UIHelpers.CreateBlankUIScreen("GameoverAnimations", true, true);
                canvas.planeDistance = 0.31f;
                canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
                CanvasScaler canvasScaler = canvas.gameObject.GetComponent<CanvasScaler>();
                canvasScaler.referenceResolution = new Vector2(1280f, 720f);
                Instance = canvas.gameObject.AddComponent<GameoverAnimations>();

                Image Pizdi(string name, string spriteName)
                {
                    var image = new GameObject(name).AddComponent<Image>();
                    image.transform.SetParent(canvas.transform);
                    image.transform.localScale = Vector3.one;
                    image.rectTransform.sizeDelta = new Vector2(1280f, 720f);
                    image.rectTransform.anchoredPosition3D = Vector3.zero;
                    image.sprite = BasePlugin.AssetMan.Get<Sprite>(spriteName);
                    return image;
                }
                Instance.BG = Pizdi("BG", "BT_TimesUp_BG");
                Instance.EXBG = Pizdi("EXBG", "BT_TimesUp_BG");
                if (GameoverExtraBackGrounds.Count > 0)
                {
                    Instance.EXBG.sprite = GameoverExtraBackGrounds[Random.Range(0, GameoverExtraBackGrounds.Count - 1)];
                    Instance.EXBG.color = new Color(1f, 1f, 1f, 0f);
                }
                else
                {
                    Instance.EXBG.gameObject.SetActive(false);
                }
                Instance.TimesUpTextImage = Pizdi("TimesUpTextImage", "BT_TimesUp_Title");
                Instance.TimesUpTextImage.rectTransform.anchoredPosition3D = new Vector3(0f, 720f, 0f);
                Instance.Explosion = Pizdi("Explosion", "BT_TimesUp_Student_0");
                Instance.Explosion.gameObject.SetActive(false);
                Instance.Explosion.rectTransform.sizeDelta = new Vector2(384f, 384f);
                Instance.Student = Pizdi("Student", "BT_TimesUp_Student_0");
                Instance.Flash = Pizdi("Flash", "BT_TimesUp_BG");
                Instance.Flash.sprite = null;
                Instance.Flash.color = new Color(0f, 0f, 0f, 0f);

                AudioSource Time(bool loop)
                {
                    var add = Instance.gameObject.AddComponent<AudioSource>();
                    add.playOnAwake = false;
                    add.loop = loop;
                    add.volume = BasePlugin.Instance.ConfigMusicVolume.Value / 10f;
                    add.ignoreListenerPause = true;
                    return add;
                }
                Instance.effect = Time(false);
                Instance.music = Time(false);
            }
            return Instance;
        }

        public void Play()
        {
            if (oldPlaying != null)
            {
                StopCoroutine(oldPlaying);
            }
            oldPlaying = Playing();
            StartCoroutine(oldPlaying);
        }

        public IEnumerator Playing()
        {
            if (BG == null || EXBG == null || TimesUpTextImage == null || Student == null || effect == null || music == null || Explosion == null || Flash == null)
            {
                oldPlaying = null;
                yield break;
            }
            var Cgm = Singleton<CoreGameManager>.Instance;
            var extraLives = Cgm.ReflectionGetVariableAs<int>("extraLives");
            var attempts = Cgm.ReflectionGetVariableAs<int>("attempts");
            TimesUpTextImage.rectTransform.anchoredPosition3D = new Vector3(0f, 720f, 0f);
            if (Cgm.Lives < 1 && extraLives < 1)
            {
                TimesUpTextImage.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Gameover_Title");
            }
            else
            {
                TimesUpTextImage.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_TimesUp_Title");
            }
            Explosion.gameObject.SetActive(false);
            Student.rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            Student.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_TimesUp_Student_0");
            Student.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
            effect.Stop();
            effect.PlayOneShot(Other.GetClipFromAssetManWithPacksCompats("BT_sfx_explosion"));
            music.Stop();
            music.PlayOneShot(Other.GetClipFromAssetManWithPacksCompats("BT_Gameover"));

            yield return new WaitForSecondsRealtime(2f);

            float timer = 0f;
            while (timer < 0.5f)
            {
                TimesUpTextImage.rectTransform.anchoredPosition3D = new Vector3(0f, 720f * Mathf.Sin((0.5f + timer) * Mathf.PI), 0f);
                timer += Time.unscaledDeltaTime;
                yield return null;
            }
            TimesUpTextImage.rectTransform.anchoredPosition3D = Vector3.zero;

            effect.PlayOneShot(Other.GetClipFromAssetManWithPacksCompats("BT_Explosion"));
            Student.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_TimesUp_Student_1");
            Explosion.sprite = ExplosionEffect.ExplosionSprites[0];
            Explosion.gameObject.SetActive(true);
            float x = Random.Range(-800f, 800f);
            timer = 0f;
            while (timer < 3f)
            {
                EXBG.color = new Color(1f, 1f, 1f, Mathf.Min(timer / 2f, 0.5f));
                if (timer < 1f)
                {
                    Student.rectTransform.anchoredPosition3D = new Vector3(x * timer, 180f * Mathf.Sin(timer * Mathf.PI), 0f);
                }
                else
                {
                    Student.rectTransform.anchoredPosition3D = new Vector3(x * timer, -1200f * (timer - 1f), 0f);
                }
                Student.transform.localRotation = Quaternion.Euler(0f, 0f, x * timer / 800f * 180f);
                if (timer < 1.2f)
                {
                    Explosion.sprite = ExplosionEffect.ExplosionSprites[(int)(timer * 10f)];
                }
                else
                {
                    Explosion.gameObject.SetActive(false);
                }
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            yield return new WaitForSecondsRealtime(1f);

            timer = 0f;
            while (timer < 1f)
            {
                Flash.color = new Color(0f, 0f, 0f, timer);
                timer += Time.unscaledDeltaTime;
                yield return null;
            }
            Flash.color = new Color(0f, 0f, 0f, 1f);

            oldPlaying = null;

            BG.gameObject.SetActive(false);
            EXBG.gameObject.SetActive(false);
            Explosion.gameObject.SetActive(false);
            Student.gameObject.SetActive(false);
            TimesUpTextImage.gameObject.SetActive(false);

            if (Cgm.Lives < 1 && extraLives < 1)
            {
                Singleton<GlobalCam>.Instance.SetListener(true);
                Cgm.ReturnToMenu();
            }
            else
            {
                if (Cgm.Lives > 0)
                {
                    Cgm.ReflectionSetVariable("lives", Cgm.Lives - 1);
                    Cgm.ReflectionSetVariable("attempts", attempts + 1);
                }
                else
                {
                    Cgm.ReflectionSetVariable("extraLives", extraLives - 1);
                }
                Singleton<BaseGameManager>.Instance.RestartLevel();
            }

            Flash.color = new Color(0f, 0f, 0f, 0f);
            timer = 0f;
            while (timer < 1f)
            {
                Flash.color = new Color(0f, 0f, 0f, 1f - timer);
                timer += Time.unscaledDeltaTime;
                yield return null;
            }
            Flash.color = new Color(0f, 0f, 0f, 0f);

            Destroy(gameObject);
            yield break;
        }
    }
}
