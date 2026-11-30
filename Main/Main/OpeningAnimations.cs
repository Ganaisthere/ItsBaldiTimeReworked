using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.UI;
using System.Collections;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace ItsBaldiTimeReworked.Main
{
    public class OpeningAnimations : MonoBehaviour
    {
        public static OpeningAnimations Setup()
        {
            Canvas white = UIHelpers.CreateBlankUIScreen("White", true, true);
            white.worldCamera = Singleton<GlobalCam>.Instance.Cam;
            white.renderMode = RenderMode.ScreenSpaceCamera;
            white.planeDistance = 0.31f;
            white.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
            RawImage image = new GameObject("Image").AddComponent<RawImage>();
            image.transform.SetParent(white.transform);
            image.transform.localScale = Vector3.one;
            image.rectTransform.anchoredPosition3D = Vector3.zero;
            image.rectTransform.anchorMax = Vector2.one;
            image.rectTransform.anchorMin = Vector2.zero;
            image.color = Color.white;

            Canvas canvas = UIHelpers.CreateBlankUIScreen("OpeningAnimations", true, true);
            //canvas.worldCamera = Singleton<GlobalCam>.Instance.Cam;
            //canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.planeDistance = 0.31f;
            canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
            CanvasScaler canvasScaler = canvas.gameObject.GetComponent<CanvasScaler>();
            canvasScaler.referenceResolution = new Vector2(1280f, 720f);
            OpeningAnimations openingAnimations = canvas.gameObject.AddComponent<OpeningAnimations>();
            openingAnimations.white = white;
            return openingAnimations;
        }

        public Canvas? white;
        public Image[]? layers;
        public AudioSource? audioSource;
        public IEnumerator[]? enumerators;

        public void Awake()
        {
            CursorController.Instance.DisableClick(true);
            GameObject gameObject = GameObject.Find("NameEntry");
            if (gameObject != null)
            {
                gameObject.SetActive(false);
            }
            GameObject NameList = FindObjectsOfType<GameObject>(true).First(x => x.name == "NameList");
            if (NameList != null)
            {
                AudioSource audioSource2 = NameList.GetComponent<AudioSource>();
                audioSource2.Stop();
                audioSource2.enabled = false;
            }
            layers = new Image[7];
            for (int i = 0; i < 7; i++)
            {
                layers[i] = new GameObject($"Layer ({i})").AddComponent<Image>();
                layers[i].transform.SetParent(transform);
                layers[i].rectTransform.anchoredPosition3D = Vector3.zero;
                layers[i].transform.localScale = Vector3.one;
                layers[i].rectTransform.sizeDelta = new Vector2(1280f, 720f);
                layers[i].color = Color.white;
                layers[i].gameObject.SetActive(false);
            }
            audioSource = this.gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            enumerators = new IEnumerator[2];
            enumerators[0] = Action();
            enumerators[1] = Skip();
            StartCoroutine(enumerators[0]);
            StartCoroutine(enumerators[1]);
        }

        public IEnumerator Action()
        {
            audioSource.loop = false;
            audioSource.PlayOneShot(Other.GetClipFromAssetManWithPacksCompats("BT_TimeForASmackdown"));
            float timer;

            //-

            layers[0].gameObject.SetActive(true);
            layers[0].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_0_0");

            layers[1].gameObject.SetActive(true);
            layers[1].rectTransform.anchoredPosition3D = new Vector3(-160f, 0f, 0f);
            layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_0_1");

            layers[2].gameObject.SetActive(true);
            layers[2].rectTransform.anchoredPosition3D = new Vector3(80f, 0f, 0f);
            layers[2].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_0_2");

            layers[3].gameObject.SetActive(true);
            layers[3].rectTransform.anchoredPosition3D = new Vector3(-80f, 0f, 0f);
            layers[3].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_0_3");

            layers[4].gameObject.SetActive(true);
            layers[4].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[4].sprite = null;
            layers[4].color = Color.black;

            layers[5].gameObject.SetActive(false);

            layers[6].gameObject.SetActive(false);

            timer = 0f;
            while (timer < 6f)
            {
                float edit = math.sin(timer / 6f * (math.PI / 2));
                layers[1].rectTransform.anchoredPosition3D = new Vector3(-160f + 160f * (timer / 6f), 0f, 0f);
                layers[2].rectTransform.anchoredPosition3D = new Vector3(80f - 80f * edit, 0f, 0f);
                layers[3].rectTransform.anchoredPosition3D = new Vector3(-80f + 80f * edit, 0f, 0f);
                float a = math.min(timer, 1f);
                layers[4].color = new Color(0f, 0f, 0f, 1f - a);
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            //-

            layers[0].gameObject.SetActive(true);
            layers[0].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_1_0");

            layers[1].gameObject.SetActive(true);
            layers[1].rectTransform.anchoredPosition3D = new Vector3(-80f, 0f, 0f);
            layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_1_1");

            layers[2].gameObject.SetActive(false);

            layers[3].gameObject.SetActive(false);

            layers[4].gameObject.SetActive(false);
            layers[4].color = Color.white;

            layers[5].gameObject.SetActive(false);

            layers[6].gameObject.SetActive(false);

            timer = 0f;
            while (timer < 3f)
            {
                float edit = math.sin(timer / 3f * (math.PI / 2));
                layers[1].rectTransform.anchoredPosition3D = new Vector3(-80f + 80f * edit, 0f, 0f);
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            //-

            layers[0].gameObject.SetActive(true);
            layers[0].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_2_0");

            layers[1].gameObject.SetActive(true);
            layers[1].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_2_1_0");

            layers[2].gameObject.SetActive(false);

            layers[3].gameObject.SetActive(false);

            layers[4].gameObject.SetActive(false);

            layers[5].gameObject.SetActive(false);

            layers[6].gameObject.SetActive(false);

            timer = 0f;
            while (timer < 3f)
            {
                int a = timer % 1f > 0.5f ? 0 : 1;
                layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_2_1_" + a.ToString());
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            //-

            layers[0].gameObject.SetActive(true);
            layers[0].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_3_0");

            layers[1].gameObject.SetActive(true);
            layers[1].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_3_1");

            layers[2].gameObject.SetActive(true);
            layers[2].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[2].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_3_2");

            layers[3].gameObject.SetActive(true);
            layers[3].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[3].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_3_3");

            layers[4].gameObject.SetActive(true);
            layers[4].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[4].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_3_4_0");

            layers[5].gameObject.SetActive(false);

            layers[6].gameObject.SetActive(false);

            timer = 0f;
            while (timer < 2f)
            {
                float b = math.min(timer, 1f);
                float edit = math.sin(b * (math.PI / 2));
                layers[1].rectTransform.anchoredPosition3D = new Vector3(-184f * edit, -320f + 320f * edit, 0f);
                layers[2].rectTransform.anchoredPosition3D = new Vector3(184f * edit, -320f + 320f * edit, 0f);
                layers[3].rectTransform.anchoredPosition3D = new Vector3(0f, -320f + 320f * edit, 0f);
                int a = 0;
                if (timer % 0.3f > 0.2f)
                {
                    a = 2;
                }
                else if (timer % 0.3f > 0.1f)
                {
                    a = 1;
                }
                layers[4].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_3_4_" + a.ToString());
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            //-

            layers[0].gameObject.SetActive(true);
            layers[0].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_4_0");

            layers[1].gameObject.SetActive(true);
            layers[1].rectTransform.anchoredPosition3D = new Vector3(0f, -720f, 0f);
            layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_4_1");

            layers[2].gameObject.SetActive(false);

            layers[3].gameObject.SetActive(false);

            layers[4].gameObject.SetActive(false);

            layers[5].gameObject.SetActive(false);

            layers[6].gameObject.SetActive(false);

            timer = 0f;
            while (timer < 2.25f)
            {
                float a = math.min(timer, 1.5f);
                float edit = math.sin(a / 1.5f * (math.PI / 2));
                layers[1].rectTransform.anchoredPosition3D = new Vector3(0f, -720f + 720f * edit, 0f); ;
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            //-

            layers[0].gameObject.SetActive(true);
            layers[0].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_5_0");

            layers[1].gameObject.SetActive(true);
            layers[1].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_5_1");

            layers[2].gameObject.SetActive(true);
            layers[2].rectTransform.anchoredPosition3D = new Vector3(0f, -720f, 0f);
            layers[2].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_5_2");

            layers[3].gameObject.SetActive(false);

            layers[4].gameObject.SetActive(false);

            layers[5].gameObject.SetActive(false);

            layers[6].gameObject.SetActive(false);

            timer = 0f;
            while (timer < 1.75f)
            {
                layers[1].rectTransform.anchoredPosition3D = new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0f);
                layers[2].rectTransform.anchoredPosition3D = new Vector3(0f, -720f + 720f * math.sin(math.min(timer, 0.75f) / 0.75f / 2f * math.PI), 0f);
                layers[2].rectTransform.anchoredPosition3D += new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0f);
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            //-

            layers[0].gameObject.SetActive(true);
            layers[0].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_6_0_0");

            layers[1].gameObject.SetActive(true);
            layers[1].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_6_1");

            layers[2].gameObject.SetActive(true);
            layers[2].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[2].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_6_2");

            layers[3].gameObject.SetActive(true);
            layers[3].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[3].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_6_3");

            layers[4].gameObject.SetActive(false);

            layers[5].gameObject.SetActive(false);

            layers[6].gameObject.SetActive(false);

            timer = 0f;
            while (timer < 3f)
            {
                int a = 0;
                if (timer % 0.3f > 0.2f)
                {
                    a = 2;
                }
                else if (timer % 0.3f > 0.1f)
                {
                    a = 1;
                }
                layers[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_6_0_" + a.ToString());
                layers[1].rectTransform.anchoredPosition3D = new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0f);
                float edit = math.sin(timer * math.PI * 1.25f);
                layers[2].rectTransform.anchoredPosition3D = new Vector3(0f, 32f * edit, 0f);
                layers[3].rectTransform.anchoredPosition3D = new Vector3(0f, -32f * edit, 0f);
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            //-

            layers[0].gameObject.SetActive(true);
            layers[0].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_7_0");

            layers[1].gameObject.SetActive(true);
            layers[1].rectTransform.anchoredPosition3D = new Vector3(0f, 360f, 0f);
            layers[1].rectTransform.sizeDelta = new Vector2(1280f, 1440f);
            layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_7_1");

            layers[2].gameObject.SetActive(true);
            layers[2].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[2].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_7_2_0");

            layers[3].gameObject.SetActive(true);
            layers[3].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[3].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_7_3");

            layers[4].gameObject.SetActive(true);
            layers[4].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[4].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_7_4");

            layers[5].gameObject.SetActive(false);

            layers[6].gameObject.SetActive(false);

            timer = 0f;
            while (timer < 3f)
            {
                layers[1].rectTransform.anchoredPosition3D = new Vector3(0f, 360f - 720f * (timer / 3f), 0f);
                int a = 0;
                if (timer % 0.3f > 0.2f)
                {
                    a = 2;
                }
                else if (timer % 0.3f > 0.1f)
                {
                    a = 1;
                }
                layers[2].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_7_2_" + a.ToString());
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            //-

            layers[0].gameObject.SetActive(true);
            layers[0].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_8_0");

            layers[1].gameObject.SetActive(true);
            layers[1].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[1].rectTransform.sizeDelta = new Vector2(1280f, 720f);
            layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_8_1_0");

            layers[2].gameObject.SetActive(true);
            layers[2].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[2].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_8_2");

            layers[3].gameObject.SetActive(true);
            layers[3].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[3].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_8_3_0");

            layers[4].gameObject.SetActive(false);

            layers[5].gameObject.SetActive(false);

            layers[6].gameObject.SetActive(true);
            layers[6].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[6].sprite = null;
            layers[6].color = Color.clear;

            timer = 0f;
            while (timer < 4f)
            {
                if (timer < 0.5f * 1f)
                {
                    layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_8_1_0");
                }
                else if (timer < 0.5f * 2f)
                {
                    layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_8_1_1");
                }
                else if (timer < 0.5f * 3f)
                {
                    layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_8_1_2");
                }
                else if (timer < 0.5f * 4f)
                {
                    layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_8_1_3");
                }
                else
                {
                    layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_8_1_4");
                }

                if (timer < 0.5f * 4f)
                {
                    layers[3].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_8_3_0");
                }
                else
                {
                    layers[0].rectTransform.anchoredPosition3D = new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0f);
                    layers[1].rectTransform.anchoredPosition3D = new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0f);
                    layers[3].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_8_3_1");
                }

                if (timer < 3.5f)
                {
                    layers[6].color = Color.clear;
                }
                else
                {
                    layers[6].color = new Color(1f, 1f, 1f, 2f * (timer - 3.5f));
                }

                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            //-

            layers[0].gameObject.SetActive(true);
            layers[0].rectTransform.anchoredPosition3D = new Vector3(640f, 0f, 0f);
            layers[0].rectTransform.sizeDelta = new Vector2(2560f, 720f);
            layers[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_9_0");

            layers[1].gameObject.SetActive(true);
            layers[1].rectTransform.anchoredPosition3D = new Vector3(640f, 0f, 0f);
            layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_9_1");

            layers[2].gameObject.SetActive(true);
            layers[2].rectTransform.anchoredPosition3D = new Vector3(-640f, 0f, 0f);
            layers[2].rectTransform.sizeDelta = new Vector2(2560f, 720f);
            layers[2].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_9_2");

            layers[3].gameObject.SetActive(true);
            layers[3].rectTransform.anchoredPosition3D = new Vector3(-640f, 0f, 0f);
            layers[3].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_9_3");

            layers[4].gameObject.SetActive(true);
            layers[4].rectTransform.anchoredPosition3D = new Vector3(-640f, 0f, 0f);
            layers[4].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_9_4");

            layers[5].gameObject.SetActive(false);
            layers[5].rectTransform.anchoredPosition3D = new Vector3(0f, -720f, 0f);
            layers[5].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_9_5");

            layers[6].gameObject.SetActive(true);
            layers[6].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[6].sprite = null;
            layers[6].color = Color.white;

            timer = 0f;
            while (timer < 8f)
            {

                layers[0].rectTransform.anchoredPosition3D = new Vector3(-320f * (timer / 6f), 0f, 0f);
                layers[1].rectTransform.anchoredPosition3D = new Vector3(320f - 320f * (timer / 10f), 0f);
                float b = timer % 2f;
                layers[2].rectTransform.anchoredPosition3D = new Vector3(640f - 1280f * (b / 2f), 0f, 0f);
                if (timer < 2f)
                {
                    float c = math.min(timer, 2f);
                    float d = math.sin(timer * math.PI * 1.25f);
                    layers[3].rectTransform.anchoredPosition3D = new Vector3(-640f + 640f * (c / 2f), 16f * d, 0f);
                    layers[4].rectTransform.anchoredPosition3D = new Vector3(-640f + 640f * (c / 2f), 0f, 0f);
                }
                else if (timer < 4.5f)
                {
                    layers[2].gameObject.SetActive(false);
                    layers[3].gameObject.SetActive(false);
                    layers[4].gameObject.SetActive(false);
                    layers[5].gameObject.SetActive(true);
                    float c = math.sin(timer * math.PI / 4f);
                    float d = math.min(timer - 2f, 1f);
                    float e = math.sin(d * math.PI / 2f);
                    layers[5].rectTransform.anchoredPosition3D = new Vector3(0f, -720f + 700f * e + 32f * c, 0f);
                }
                else
                {
                    layers[2].gameObject.SetActive(true);
                    layers[3].gameObject.SetActive(true);
                    layers[4].gameObject.SetActive(true);
                    layers[5].gameObject.SetActive(false);
                    float c = timer - 4.5f;
                    c *= c;
                    float d = math.sin(timer * math.PI * 1.25f);
                    layers[3].rectTransform.anchoredPosition3D = new Vector3(160f * (c - 1f), 16f * d, 0f);
                    layers[4].rectTransform.anchoredPosition3D = new Vector3(160f * (c - 1f), 0f, 0f);
                }

                if (timer < 7f)
                {
                    float a = math.min(timer, 0.5f);
                    layers[6].color = new Color(1f, 1f, 1f, 1f - a * 2f);
                }
                else
                {
                    layers[6].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_10_0");
                    layers[6].transform.localScale = Vector3.one * (20f - 19f * (timer - 7f));
                    layers[6].color = new Color(1f, 1f, 1f, timer - 7f);
                }

                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            //-

            layers[0].gameObject.SetActive(true);
            layers[0].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[0].rectTransform.sizeDelta = new Vector2(1280f, 720f);
            layers[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_10_0");

            layers[1].gameObject.SetActive(false);
            layers[1].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_10_1_0");

            layers[2].gameObject.SetActive(false);
            layers[2].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[2].rectTransform.sizeDelta = new Vector2(1280f, 720f);
            layers[2].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_10_2");

            layers[3].gameObject.SetActive(false);
            layers[3].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[3].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_10_3");

            layers[4].gameObject.SetActive(false);
            layers[4].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);

            layers[5].gameObject.SetActive(false);
            layers[5].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);

            layers[6].gameObject.SetActive(false);
            layers[6].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[6].transform.localScale = Vector3.one;
            layers[6].sprite = null;
            layers[6].color = Color.white;

            timer = 0f;
            while (timer < 6f)
            {
                if (timer < 0.75f)
                {
                    layers[1].gameObject.SetActive(true);
                    layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_10_1_0");
                }
                else if (timer < 1.5f)
                {
                    layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_10_1_1");
                }
                else if (timer < 2.25f)
                {
                    layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_10_1_2");
                }
                else if (timer < 3.25f)
                {
                    float a = math.sin((timer - 2.25f) * math.PI / 2f);
                    layers[2].gameObject.SetActive(true);
                    layers[2].rectTransform.anchoredPosition3D = new Vector3(0f, -720f + 720f * a, 0f);
                }
                else if (timer < 4f)
                {
                    layers[2].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
                }
                else
                {
                    layers[3].gameObject.SetActive(true);
                    layers[3].transform.localScale = Vector3.one * (timer - 4f) * 3f;
                }
                if (timer < 5f)
                {
                    layers[6].gameObject.SetActive(false);
                }
                else
                {
                    layers[6].gameObject.SetActive(true);
                    layers[6].color = new Color(1f, 1f, 1f, timer - 5f);
                }
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            //-

            layers[0].gameObject.SetActive(true);
            layers[0].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_11_0");

            layers[1].gameObject.SetActive(true);
            layers[1].rectTransform.anchoredPosition3D = new Vector3(-120f, 0f, 0f);
            layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_11_1");

            layers[2].gameObject.SetActive(true);
            layers[2].rectTransform.anchoredPosition3D = new Vector3(120f, 0f, 0f);
            layers[2].rectTransform.sizeDelta = new Vector2(1280f, 720f);
            layers[2].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_11_2");

            layers[3].gameObject.SetActive(false);
            layers[3].transform.localScale = Vector3.one;

            layers[4].gameObject.SetActive(false);

            layers[5].gameObject.SetActive(false);

            layers[6].gameObject.SetActive(true);
            layers[6].transform.localScale = Vector3.one;
            layers[6].sprite = null;
            layers[6].color = Color.white;

            timer = 0f;
            while (timer < 3f)
            {
                layers[1].rectTransform.anchoredPosition3D = new Vector3(-120f + timer / 3f * 120f, 0f, 0f);
                layers[2].rectTransform.anchoredPosition3D = new Vector3(120f - timer / 3f * 120f, 0f, 0f);

                float edit = math.min(timer, 1f);
                layers[6].color = new Color(1f, 1f, 1f, 1f - edit);

                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            //-

            layers[0].gameObject.SetActive(true);
            layers[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_12_0");

            layers[1].gameObject.SetActive(true);
            layers[1].rectTransform.anchoredPosition3D = new Vector3(120f, 0f, 0f);
            layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_12_1");

            layers[2].gameObject.SetActive(true);
            layers[2].rectTransform.anchoredPosition3D = new Vector3(-120f, 0f, 0f);
            layers[2].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_12_2");

            layers[3].gameObject.SetActive(false);

            layers[4].gameObject.SetActive(false);

            layers[5].gameObject.SetActive(false);

            layers[6].gameObject.SetActive(false);

            timer = 0f;
            while (timer < 3f)
            {
                layers[1].rectTransform.anchoredPosition3D = new Vector3(120f - timer / 3f * 120f, 0f, 0f);
                layers[2].rectTransform.anchoredPosition3D = new Vector3(-120f + timer / 3f * 120f, 0f, 0f);

                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            //-

            layers[0].gameObject.SetActive(true);
            layers[0].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_13_0");

            layers[1].gameObject.SetActive(true);
            layers[1].rectTransform.anchoredPosition3D = new Vector3(0f, 720f, 0f);
            layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_13_1");

            layers[2].gameObject.SetActive(true);
            layers[2].rectTransform.anchoredPosition3D = new Vector3(0f, -720f, 0f);
            layers[2].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_13_2");

            layers[3].gameObject.SetActive(true);
            layers[3].rectTransform.anchoredPosition3D = new Vector3(0f, 720f, 0f);
            layers[3].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_13_3");

            layers[4].gameObject.SetActive(true);
            layers[4].rectTransform.anchoredPosition3D = new Vector3(0f, -720f, 0f);
            layers[4].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_13_4");

            layers[5].gameObject.SetActive(false);

            layers[6].gameObject.SetActive(false);

            timer = 0f;
            while (timer < 4f)
            {
                if (timer < 0.75f)
                {
                    layers[1].rectTransform.anchoredPosition3D = new Vector3(0f, 720f - 720f * (timer % 0.75f / 0.75f), 0f);
                }
                else if (timer < 1.5f)
                {
                    layers[1].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
                    layers[2].rectTransform.anchoredPosition3D = new Vector3(0f, -720f + 720f * (timer % 0.75f / 0.75f), 0f);
                }
                else if (timer < 2.25f)
                {
                    layers[2].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
                    layers[3].rectTransform.anchoredPosition3D = new Vector3(0f, 720f - 720f * (timer % 0.75f / 0.75f), 0f);
                }
                else if (timer < 3f)
                {
                    layers[3].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
                    layers[4].rectTransform.anchoredPosition3D = new Vector3(0f, -720f + 720f * (timer % 0.75f / 0.75f), 0f);
                }
                else
                {
                    layers[4].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
                }
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            //-

            layers[0].gameObject.SetActive(true);
            layers[0].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_14_0");

            layers[1].gameObject.SetActive(true);
            layers[1].rectTransform.anchoredPosition3D = new Vector3(-1280f, 0f, 0f);
            layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_14_1");

            layers[2].gameObject.SetActive(true);
            layers[2].rectTransform.anchoredPosition3D = new Vector3(1280f, 0f, 0f);
            layers[2].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_14_2");

            layers[3].gameObject.SetActive(false);

            layers[4].gameObject.SetActive(false);

            layers[5].gameObject.SetActive(false);

            layers[6].gameObject.SetActive(false);

            timer = 0f;
            while (timer < 2f)
            {
                if (timer < 0.5f)
                {
                    layers[1].rectTransform.anchoredPosition3D = new Vector3(-1280f + 1280f * (timer % 0.5f / 0.5f), 0f, 0f);
                }
                else if (timer < 0.75f)
                {
                    layers[1].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
                }
                else if (timer < 1.25f)
                {
                    layers[2].rectTransform.anchoredPosition3D = new Vector3(1280f - 1280f * ((timer - 0.75f) % 0.5f / 0.5f), 0f, 0f);
                }
                else
                {
                    layers[2].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
                }
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            layers[0].gameObject.SetActive(true);
            layers[0].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_15_0");

            layers[1].gameObject.SetActive(true);
            layers[1].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[1].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_15_1");

            layers[2].gameObject.SetActive(false);

            layers[3].gameObject.SetActive(false);

            layers[4].gameObject.SetActive(false);

            layers[5].gameObject.SetActive(false);

            layers[6].gameObject.SetActive(true);
            layers[6].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            layers[6].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Opening_15_2");
            layers[6].color = Color.clear;

            timer = 0f;
            while (timer < 3f)
            {
                if (timer < 1f)
                {
                    float a = (1f - timer) * 8f;
                    layers[1].rectTransform.anchoredPosition3D = new Vector3(Random.Range(-a, a), Random.Range(-a, a), 0f);
                }
                else if (timer < 2f)
                {
                    layers[1].rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
                }
                else
                {
                    layers[6].color = new Color(1f, 1f, 1f, timer - 2f);
                }
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            timer = 0f;
            while (timer < 3f)
            {
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.04166667f);
            CursorController.Instance.DisableClick(false);

            GameObject NameList = FindObjectsOfType<GameObject>(true).First(x => x.name == "NameList");
            if (NameList != null)
            {
                NameList.transform.parent.gameObject.SetActive(true);
                AudioSource audioSource2 = NameList.GetComponent<AudioSource>();
                audioSource2.enabled = true;
                audioSource2.Stop();
                audioSource2.PlayOneShot(AssetFinder.FindOfTypeWithName<AudioClip>("BAL_WelcomeClickOn", true));
            }
            else
            {
                BasePlugin.LogStatic("?");
            }

            if (enumerators[1] != null)
            {
                StopCoroutine(enumerators[1]);
            }

            if (white != null)
            {
                Destroy(white.gameObject);
            }
            Destroy(gameObject);

            yield break;
        }

        public IEnumerator Skip()
        {
            yield return new WaitUntil(() => !Other.AnykeyDown());
            if (Singleton<GlobalCam>.Instance.TransitionActive)
            {
                Singleton<GlobalCam>.Instance.StopCurrentTransition();
            }
            yield return new WaitUntil(() => Other.AnykeyDown());

            Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.04166667f);
            CursorController.Instance.DisableClick(false);

            GameObject NameList = FindObjectsOfType<GameObject>(true).First(x => x.name == "NameList");
            if (NameList != null)
            {
                NameList.transform.parent.gameObject.SetActive(true);
                AudioSource audioSource2 = NameList.GetComponent<AudioSource>();
                audioSource2.enabled = true;
                audioSource2.Stop();
                audioSource2.clip = AssetFinder.FindOfTypeWithName<AudioClip>("BAL_WelcomeClickOn", true);
                audioSource2.Play();
            }
            else
            {
                BasePlugin.LogStatic("?");
            }

            if (enumerators[0] != null)
            {
                StopCoroutine(enumerators[0]);
            }

            if (white != null)
            {
                Destroy(white.gameObject);
            }
            Destroy(gameObject);

            yield break;
        }
    }
}
