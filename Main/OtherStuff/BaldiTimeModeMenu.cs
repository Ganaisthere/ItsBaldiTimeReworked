using ItsBaldiTimeReworked.Effects;
using ItsBaldiTimeReworked.Main;
using ModdedModesAPI.ModesAPI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.Reflection;
using NilLib;
using System.Collections;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

namespace ItsBaldiTimeReworked.OtherStuff
{
    public class ActuallyIDKHowToNameIt : MonoBehaviour
    {
        public static ActuallyIDKHowToNameIt? Instance { get; internal set; }
        public GameObject? modeSelectScreen;

        public Canvas? canvas;
        public Image? PizzaImage;
        public AudioSource? audioSource;
        public RawImage? FlashImage;
        public IEnumerator? enumerator;

        public void Awake()
        {
            if (gameObject.TryGetComponent(out Canvas canvas))
            {
                this.canvas = canvas;
            }
            else
            {
                Destroy(this);
            }

            Instance = this;

            PizzaImage = new GameObject("Pizza").AddComponent<Image>();
            PizzaImage.transform.SetParent(transform);
            PizzaImage.transform.localScale = Vector3.zero;
            PizzaImage.rectTransform.anchoredPosition3D = Vector3.zero;
            PizzaImage.rectTransform.sizeDelta = new Vector2(640f, 640f);
            PizzaImage.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_LapPortal_1");
            PizzaImage.gameObject.SetActive(false);

            FlashImage = new GameObject("Flash").AddComponent<RawImage>();
            FlashImage.transform.SetParent(transform);
            FlashImage.transform.localScale = Vector3.one;
            FlashImage.rectTransform.anchorMax = Vector2.one;
            FlashImage.rectTransform.anchorMin = Vector2.zero;
            FlashImage.rectTransform.anchoredPosition3D = Vector3.zero;
            FlashImage.rectTransform.sizeDelta = new Vector2(480f, 480f);
            FlashImage.color = Color.clear;
            FlashImage.gameObject.SetActive(false);

            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
            audioSource.volume = 1f;
            audioSource.loop = false;
        }

        public void ModeEnter()
        {
            if (enumerator != null)
            {
                StopCoroutine(enumerator);
            }
            enumerator = ModeEnterAction();
            StartCoroutine(enumerator);
        }

        internal IEnumerator ModeEnterAction()
        {
            if (PizzaImage == null || audioSource == null || FlashImage == null)
            {
                enumerator = null;
                yield break;
            }

            CursorController.Instance.DisableClick(true);

            PizzaImage.transform.localScale = Vector3.zero;
            PizzaImage.gameObject.SetActive(true);
            FlashImage.color = Color.clear;
            FlashImage.gameObject.SetActive(true);

            BaldiTimeActions.StopAllMusOnce(true);
            audioSource.PlayOneShot(Other.GetClipFromAssetManWithPacksCompats("BT_sfx_lapenter"));

            float timer = 0f;
            while (timer < 2f)
            {
                timer += Time.unscaledDeltaTime;
                PizzaImage.transform.localScale = Vector3.one * (timer / 2f);
                FlashImage.color = new Color(1f, 1f, 1f, math.min(timer, 1f));
                yield return null;
            }

            timer = 0f;
            while (timer < 1f)
            {
                timer += Time.unscaledDeltaTime;
                FlashImage.color = new Color(1f - timer, 1f - timer, 1f - timer, 1f);
                yield return null;
            }

            yield return new WaitForSecondsRealtime(1f);

            PizzaImage.gameObject.SetActive(false);
            modeSelectScreen?.SetActive(false);
            BaldiTimeModeMenu.Instance?.gameObject.SetActive(true);
            BaldiTimeModeMenu.Instance?.StartIntroAnimation();

            timer = 0f;
            while (timer < 1f)
            {
                timer += Time.unscaledDeltaTime;
                FlashImage.color = new Color(0f, 0f, 0f, 1f - timer);
                yield return null;
            }

            FlashImage.gameObject.SetActive(false);

            enumerator = null;
            yield break;
        }

        public void PlayGame(SceneObject sceneObject)
        {
            if (enumerator != null)
            {
                StopCoroutine(enumerator);
            }
            enumerator = PlayGameAction(sceneObject);
            StartCoroutine(enumerator);
        }

        internal IEnumerator PlayGameAction(SceneObject sceneObject)
        {
            if (PizzaImage == null || audioSource == null || FlashImage == null || BaldiTimeModeMenu.Instance == null)
            {
                enumerator = null;
                yield break;
            }

            BaldiTimeModeMenu.Instance.musPlayer?.Stop();
            CursorController.Instance.DisableClick(true);

            PizzaImage.transform.localScale = Vector3.zero;
            PizzaImage.gameObject.SetActive(true);
            FlashImage.color = Color.clear;
            FlashImage.gameObject.SetActive(true);

            BaldiTimeActions.StopAllMusOnce(true);
            audioSource.PlayOneShot(Other.GetClipFromAssetManWithPacksCompats("BT_sfx_lapenter"));

            float timer = 0f;
            while (timer < 2f)
            {
                timer += Time.unscaledDeltaTime;
                PizzaImage.transform.localScale = Vector3.one * (timer / 2f);
                FlashImage.color = new Color(1f, 1f, 1f, math.min(timer, 1f));
                yield return null;
            }

            timer = 0f;
            while (timer < 1f)
            {
                timer += Time.unscaledDeltaTime;
                FlashImage.color = new Color(1f - timer, 1f - timer, 1f - timer, 1f);
                yield return null;
            }

            yield return new WaitForSecondsRealtime(1f);

            BaldiTimeModeMenu.Instance.LoadSceneObject(sceneObject);

            enumerator = null;
            yield break;
        }
    }

    public class BaldiTimeModeMenu : MonoBehaviour
    {
        public static BaldiTimeModeMenu? Instance { get; internal set; }

        public ModeObject? BT_ModeObjectScreen;
        public CustomAudioPlayer? musPlayer;
        public int seletedEpisode = 0;
        public bool Initialized { get; internal set; }
        //public StandardMenuButton? startGameButton;
        public SeedInput? seedInput;
        public bool InIntroAni { get; internal set; }
        public IEnumerator? IntroAni { get; internal set; }
        public Transform? BackButton;
        public IEnumerator? MoveAni { get; internal set; }

        public RectTransform? ModeScreenBase;

        public RectTransform? MainModeScreenBase;
        public Image? MainModeScreenBG, MainModeScreenStudent;
        public IEnumerator? StudentEnumerator;
        public StandardMenuButton[] MainModeScreenBaldiTVs = new StandardMenuButton[0];
        public TextMeshProUGUI? MainModeScreenDescText;

        public RectTransform? StoryModeMenuBase;
        public Image? StoryModeMenuBG, StoryModeMenuEpisodeBar;
        public StandardMenuButton[] StoryModeMenuEpisodeIcons = new StandardMenuButton[0];
        public StandardMenuButton? StoryModeMenuBackButton, StoryModeMenuNewGameButton;


        public void Initialize()
        {
            seletedEpisode = 0;

            if (IntroAni != null)
            {
                StopCoroutine(IntroAni);
                IntroAni = null;
            }
            if (MoveAni != null)
            {
                StopCoroutine(MoveAni);
                MoveAni = null;
            }
            if (StudentEnumerator != null)
            {
                StopCoroutine(StudentEnumerator);
                StudentEnumerator = null;
            }

            if (!Initialized && BT_ModeObjectScreen != null)
            {
                Initialized = true;
                Instance = this;
                InIntroAni = true;

                musPlayer = new GameObject("CustomAudioPlayer").AddComponent<CustomAudioPlayer>();
                musPlayer.transform.SetParent(transform);

                ModeScreenBase = new GameObject("ModeScreenBase").AddComponent<RectTransform>();
                ModeScreenBase.SetParent(transform);
                ModeScreenBase.sizeDelta = Vector2.zero;
                ModeScreenBase.localScale = Vector3.one;
                ModeScreenBase.anchoredPosition3D = Vector3.zero;
                ModeScreenBase.SetAsFirstSibling();
                ModeScreenBase.gameObject.layer = LayerMask.NameToLayer("UI");

                MainModeScreenBase = new GameObject("MainModeScreenBase").AddComponent<RectTransform>();
                MainModeScreenBase.SetParent(ModeScreenBase);
                MainModeScreenBase.sizeDelta = Vector2.zero;
                MainModeScreenBase.localScale = Vector3.one;
                MainModeScreenBase.anchoredPosition3D = Vector3.zero;
                MainModeScreenBase.SetAsFirstSibling();
                MainModeScreenBase.gameObject.layer = LayerMask.NameToLayer("UI");

                MainModeScreenBG = new GameObject("BackGround").AddComponent<Image>();
                MainModeScreenBG.transform.SetParent(MainModeScreenBase);
                MainModeScreenBG.rectTransform.sizeDelta = new Vector2(480f, 360f);
                MainModeScreenBG.rectTransform.localScale = Vector3.one;
                MainModeScreenBG.rectTransform.anchoredPosition3D = Vector3.zero;
                MainModeScreenBG.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ModeMain_BG_Black");
                MainModeScreenBG.gameObject.layer = LayerMask.NameToLayer("UI");

                MainModeScreenStudent = new GameObject("Student").AddComponent<Image>();
                MainModeScreenStudent.transform.SetParent(MainModeScreenBase);
                MainModeScreenStudent.rectTransform.sizeDelta = new Vector2(480f, 360f);
                MainModeScreenStudent.rectTransform.localScale = Vector3.one;
                MainModeScreenStudent.rectTransform.anchoredPosition3D = Vector3.zero;
                MainModeScreenStudent.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ModeMain_Student_Black");
                MainModeScreenStudent.gameObject.layer = LayerMask.NameToLayer("UI");

                MainModeScreenBaldiTVs = new StandardMenuButton[3];

                StandardMenuButton DoThisQuiz(string name, Vector3 pos, Vector2 sizeDelta, string on)
                {
                    var button = Other.CreateBlankButton(MainModeScreenBase, name);
                    var rectTransform = button.gameObject.AddComponent<RectTransform>();
                    rectTransform.anchoredPosition3D = pos;
                    rectTransform.sizeDelta = sizeDelta;
                    button.AddVisual(AssetFinder.FindOfTypeWithName<Sprite>("Transparent", true));
                    button.AddHighlightAnimation(BasePlugin.AssetMan.Get<Sprite>(on), AssetFinder.FindOfTypeWithName<Sprite>("Transparent", true));
                    button.swapOnHigh = true;
                    button.image.sprite = AssetFinder.FindOfTypeWithName<Sprite>("Transparent", true);
                    button.eventOnHigh = true;
                    button.OnPress.AddListener(delegate
                    {
                        Singleton<MusicManager>.Instance.PlaySoundEffect(AssetFinder.FindOfTypeWithName<SoundObject>("ItemPickup", true));
                    });
                    return button;
                }

                MainModeScreenBaldiTVs[0] = DoThisQuiz("BaldiTV_Story", new Vector3(-165f, 91f, 0f), new Vector2(126f, 88f), "BT_ModeMain_Story");
                MainModeScreenBaldiTVs[1] = DoThisQuiz("BaldiTV_Endless", new Vector3(12f, 112f, 0f), new Vector2(108f, 70f), "BT_ModeMain_Endless");
                MainModeScreenBaldiTVs[2] = DoThisQuiz("BaldiTV_Extra", new Vector3(160f, 64f, 0f), new Vector2(136f, 126f), "BT_ModeMain_Extra");

                MainModeScreenBaldiTVs[0].OnHighlight.AddListener(delegate
                {
                    if (MainModeScreenDescText != null)
                    {
                        MainModeScreenDescText.text = Other.GLT("Desc_Story");
                    }
                    ChangeStudentSprite("BT_ModeMain_Student_Story");
                });
                MainModeScreenBaldiTVs[0].OnPress.AddListener(delegate
                {
                    Move(new Vector3(-480f, 0f, 0f));
                });
                MainModeScreenBaldiTVs[1].OnHighlight.AddListener(delegate
                {
                    if (MainModeScreenDescText != null)
                    {
                        MainModeScreenDescText.text = Other.GLT("Desc_Endless");
                    }
                    ChangeStudentSprite("BT_ModeMain_Student_Endless");
                });
                MainModeScreenBaldiTVs[2].OnHighlight.AddListener(delegate
                {
                    if (MainModeScreenDescText != null)
                    {
                        MainModeScreenDescText.text = Other.GLT("Desc_Extra");
                    }
                    ChangeStudentSprite("BT_ModeMain_Student_Extra");
                });

                MainModeScreenBaldiTVs[0].gameObject.SetActive(false);
                MainModeScreenBaldiTVs[1].gameObject.SetActive(false);
                MainModeScreenBaldiTVs[2].gameObject.SetActive(false);

                MainModeScreenDescText = new GameObject("MainModeScreenDescText").AddComponent<TextMeshProUGUI>();
                MainModeScreenDescText.transform.SetParent(MainModeScreenBase);
                MainModeScreenDescText.transform.localScale = Vector3.one;
                MainModeScreenDescText.rectTransform.sizeDelta = new Vector2(480f, 360f);
                MainModeScreenDescText.rectTransform.anchoredPosition3D = new Vector3(0f, -100f, 0f);
                MainModeScreenDescText.alignment = TextAlignmentOptions.Center;
                MainModeScreenDescText.color = Color.white;
                //MainModeScreenDescText.font = BaldiFonts.ComicSans12.FontAsset();
                MainModeScreenDescText.fontSize = 24;
                MainModeScreenDescText.text = ""; //Other.GLT("Desc_Shut");
                TextOutline.CreateOutline(MainModeScreenDescText, Color.black, Color.white);

                StoryModeMenuBase = new GameObject("StoryModeMenuBase").AddComponent<RectTransform>();
                StoryModeMenuBase.SetParent(ModeScreenBase);
                StoryModeMenuBase.SetSiblingIndex(4);
                StoryModeMenuBase.localScale = Vector3.one;
                StoryModeMenuBase.sizeDelta = Vector2.zero;
                StoryModeMenuBase.anchoredPosition3D = new Vector3(-480f, 0f, 0f);

                StoryModeMenuBG = new GameObject("BackGround").AddComponent<Image>();
                StoryModeMenuBG.transform.SetParent(StoryModeMenuBase);
                StoryModeMenuBG.rectTransform.sizeDelta = new Vector2(480f, 360f);
                StoryModeMenuBG.rectTransform.localScale = Vector3.one;
                StoryModeMenuBG.rectTransform.anchoredPosition3D = Vector3.zero;
                StoryModeMenuBG.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ModeStory_BG");
                StoryModeMenuBG.gameObject.layer = LayerMask.NameToLayer("UI");

                StoryModeMenuEpisodeBar = new GameObject("EpisodeBar").AddComponent<Image>();
                StoryModeMenuEpisodeBar.transform.SetParent(StoryModeMenuBase);
                StoryModeMenuEpisodeBar.rectTransform.sizeDelta = new Vector2(198f, 184f);
                StoryModeMenuEpisodeBar.rectTransform.localScale = Vector3.one;
                StoryModeMenuEpisodeBar.rectTransform.anchoredPosition3D = new Vector3(-112f, 30f, 0f);
                StoryModeMenuEpisodeBar.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ModeStory_EpisodeBar");
                StoryModeMenuEpisodeBar.gameObject.layer = LayerMask.NameToLayer("UI");

                StandardMenuButton Quiz(string name, Vector3 pos, Vector2 sizeDelta, string spriteKey, int a)
                {
                    var button = Other.CreateBlankButton(StoryModeMenuEpisodeBar.transform, name);
                    var rectTransform = button.gameObject.AddComponent<RectTransform>();
                    rectTransform.anchoredPosition3D = pos;
                    rectTransform.sizeDelta = sizeDelta;
                    button.AddVisual(BasePlugin.AssetMan.Get<Sprite>(spriteKey));
                    button.image.color = new Color(0.25f, 0.25f, 0.25f, 1f);
                    button.eventOnHigh = true;
                    button.OnHighlight.AddListener(delegate {
                        button.image.color = new Color(0.75f, 0.75f, 0.75f, 1f);
                        if (seletedEpisode == a)
                        {
                            button.image.color = Color.white;
                        }
                    });
                    button.OffHighlight.AddListener(delegate {
                        button.image.color = new Color(0.25f, 0.25f, 0.25f, 1f);
                        if (seletedEpisode == a)
                        {
                            button.image.color = Color.white;
                        }
                    });
                    button.OnPress.AddListener(delegate
                    {
                        Singleton<MusicManager>.Instance.PlaySoundEffect(AssetFinder.FindOfTypeWithName<SoundObject>("ItemPickup", true));
                        if (button.image.sprite == BasePlugin.AssetMan.Get<Sprite>("BT_ModeStory_EpisodeIcon_Sheet_5"))
                        {
                            return;
                        }
                        foreach (var b in StoryModeMenuEpisodeIcons)
                        {
                            if (b != button)
                            {
                                b.image.color = new Color(0.25f, 0.25f, 0.25f, 1f);
                            }
                        }
                        seletedEpisode = a;
                        button.image.color = Color.white;
                    });
                    return button;
                }

                StoryModeMenuEpisodeIcons = new StandardMenuButton[5];

                for (int i = 0; i < 5; i++)
                {
                    StoryModeMenuEpisodeIcons[i] = Quiz($"Episode{i + 1}Button", new Vector3(0f, -72f + 36f * i, 0f), new Vector2(192f, 36f), $"BT_ModeStory_EpisodeIcon_Sheet_{i}", i);
                }
                StoryModeMenuEpisodeIcons[0].image.color = Color.white;
                for (int i = 1; i < 5; i++)
                {
                    StoryModeMenuEpisodeIcons[i].image.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ModeStory_EpisodeIcon_Sheet_5");
                }

                StoryModeMenuBackButton = Other.CreateBlankButton(StoryModeMenuBase, "BackButton");
                var SMMBBRectTransform = StoryModeMenuBackButton.gameObject.AddComponent<RectTransform>();
                SMMBBRectTransform.anchoredPosition3D = new Vector3(224f, 0f, 0f);
                SMMBBRectTransform.sizeDelta = Vector2.one * 32f;
                StoryModeMenuBackButton.AddVisual(Other.MenuArrowRight);
                StoryModeMenuBackButton.eventOnHigh = true;
                StoryModeMenuBackButton.OnHighlight.AddListener(delegate {
                    StoryModeMenuBackButton.image.sprite = Other.MenuArrowRightHighlight;
                });
                StoryModeMenuBackButton.OffHighlight.AddListener(delegate {
                    StoryModeMenuBackButton.image.sprite = Other.MenuArrowRight;
                });
                StoryModeMenuBackButton.OnPress.AddListener(delegate
                {
                    Singleton<MusicManager>.Instance.PlaySoundEffect(AssetFinder.FindOfTypeWithName<SoundObject>("ItemPickup", true));
                    Move(new Vector3(0f, 0f, 0f));
                });

                StoryModeMenuNewGameButton = Other.CreateBlankButton(StoryModeMenuBase, "NewGameButton");
                StoryModeMenuNewGameButton.AddTextVisual("But_StartGame", out _);
                StoryModeMenuNewGameButton.text.rectTransform.anchoredPosition3D = new Vector3(108f, 0f, 0f);
                TextOutline.CreateOutline(StoryModeMenuNewGameButton.GetComponent<TextMeshProUGUI>(), Color.black, Color.white);
                StoryModeMenuNewGameButton.name = "NewGameButton";
                StoryModeMenuNewGameButton.OnPress.AddListener(delegate
                {
                    Singleton<MusicManager>.Instance.PlaySoundEffect(AssetFinder.FindOfTypeWithName<SoundObject>("ItemPickup", true));
                    CursorController.Instance.DisableClick(true);
                    ActuallyIDKHowToNameIt.Instance?.PlayGame(BasePlugin.AssetMan.Get<SceneObject>("BT_Monday_1"));
                });


                if (StoryModeMenuBase != null)
                {
                    /*if (startGameButton != null)
                    {
                        startGameButton.transform.SetParent(StoryModeMenuBase);
                        startGameButton.GetComponent<RectTransform>().anchoredPosition3D = new Vector3(0f, 100f, 0f);
                    }*/
                    if (seedInput != null)
                    {
                        seedInput.transform.SetParent(StoryModeMenuBase);
                        seedInput.GetComponent<RectTransform>().anchoredPosition3D = new Vector3(0f, 140f, 0f);
                    }
                }
            }

            transform.Find("BG").GetComponent<Image>().color = Color.black;
            transform.Find("BG").SetAsFirstSibling();

            if (ModeScreenBase != null)
            {
                ModeScreenBase.anchoredPosition3D = Vector2.zero;
            }
        }

        public void Awake()
        {
            Initialize();
        }

        public void StartIntroAnimation()
        {
            InIntroAni = true;
            if (IntroAni != null)
            {
                StopCoroutine(IntroAni);
            }
            IntroAni = IntroAnimation();
            StartCoroutine(IntroAni);
        }

        public IEnumerator IntroAnimation()
        {
            if (MainModeScreenBase == null
                || StoryModeMenuBase == null
                || musPlayer == null
                || MainModeScreenBG == null
                || MainModeScreenStudent == null
                || MainModeScreenDescText == null)
            {
                InIntroAni = false;
                IntroAni = null;
                yield break;
            }

            BackButton?.gameObject.SetActive(false);
            MainModeScreenDescText.text = "";

            MainModeScreenBase.anchoredPosition3D = Vector3.zero;
            StoryModeMenuBase.anchoredPosition3D = new Vector3(-480f, 0f, 0f);

            CursorController.Instance.DisableClick(true);
            MainModeScreenBG.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ModeMain_BG_Black");
            MainModeScreenStudent.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ModeMain_Student_Black");
            MainModeScreenBaldiTVs[0].gameObject.SetActive(false);
            MainModeScreenBaldiTVs[1].gameObject.SetActive(false);
            MainModeScreenBaldiTVs[2].gameObject.SetActive(false);

            musPlayer.Stop();
            musPlayer.Play(Other.GetClipFromAssetManWithPacksCompats("BT_PizzaDeluxe-Intro"), true);

            yield return new WaitUntil(() => !Other.AnykeyDown());
            yield return new WaitUntil(() => Other.AnykeyDown());

            musPlayer.Play(Other.GetClipFromAssetManWithPacksCompats("BT_PizzaDeluxe-Loop"), true);
            MainModeScreenBG.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ModeMain_BG");
            MainModeScreenStudent.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ModeMain_Student_Idle");
            Singleton<MusicManager>.Instance.PlaySoundEffect(AssetFinder.FindOfTypeWithName<SoundObject>("Sfx_Button_Press", true));

            for (int i = 0; i < 3; i++)
            {
                yield return new WaitForSecondsRealtime(0.1f);
                MainModeScreenBG.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ModeMain_BG_Black");
                MainModeScreenStudent.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ModeMain_Student_Black");
                yield return new WaitForSecondsRealtime(0.1f);
                MainModeScreenBG.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ModeMain_BG");
                MainModeScreenStudent.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ModeMain_Student_Idle");
            }

            yield return new WaitForSecondsRealtime(1f);

            Sprite Transparent = AssetFinder.FindOfTypeWithName<Sprite>("Transparent", true);

            MainModeScreenBaldiTVs[0].image.sprite = Transparent;
            MainModeScreenBaldiTVs[0].gameObject.SetActive(true);
            MainModeScreenBaldiTVs[1].image.sprite = Transparent;
            MainModeScreenBaldiTVs[1].gameObject.SetActive(true);
            MainModeScreenBaldiTVs[2].image.sprite = Transparent;
            MainModeScreenBaldiTVs[2].gameObject.SetActive(true);

            CursorController.Instance.DisableClick(false);
            MainModeScreenDescText.text = Other.GLT("Desc_Shut");
            ChangeStudentSprite("BT_ModeMain_Student_Story");
            BackButton?.gameObject.SetActive(true);

            InIntroAni = false;
            IntroAni = null;
            yield break;
        }

        public void Update()
        {
            if (transform.TryFind("BackButton", out var i))
            {
                if (BackButton == null)
                {
                    BackButton = i;
                }
                if (InIntroAni)
                {
                    i.gameObject.SetActive(false);
                }
                else if (MainModeScreenBase != null)
                {
                    i.SetParent(MainModeScreenBase);
                    i.GetComponent<RectTransform>().anchoredPosition3D = new Vector3(-240f, 180f, 0f);
                }
            }

            /*if (startGameButton != null)
            {
                startGameButton.gameObject.SetActive(false);
            }*/

        }

        public void ChangeStudentSprite(string spriteKey)
        {
            if (MainModeScreenStudent == null)
            {
                return;
            }
            if (StudentEnumerator != null)
            {
                StopCoroutine(StudentEnumerator);
            }
            StudentEnumerator = ChangeStudent(BasePlugin.AssetMan.Get<Sprite>(spriteKey));
            StartCoroutine(StudentEnumerator);
        }

        public IEnumerator ChangeStudent(Sprite sprite)
        {
            if (MainModeScreenStudent == null)
            {
                StudentEnumerator = null;
                yield break;
            }

            MainModeScreenStudent.sprite = sprite;

            float timer = 0.25f;
            while (timer > 0f)
            {
                timer -= Time.unscaledDeltaTime;
                MainModeScreenStudent.rectTransform.localScale = new Vector3(1f + timer * 1.5f, 1f - timer, 1f);
                yield return null;
            }

            StudentEnumerator = null;
            yield break;
        }

        public void Move(float x, float y)
        {
            if (MoveAni != null)
            {
                StopCoroutine(MoveAni);
            }
            MoveAni = MoveTo(new Vector3(x * 480f, y * 360f, 0f));
            StartCoroutine(MoveAni);
        }

        public void Move(Vector3 pos)
        {
            if (MoveAni != null)
            {
                StopCoroutine(MoveAni);
            }
            MoveAni = MoveTo(pos);
            StartCoroutine(MoveAni);
        }

        public IEnumerator MoveTo(Vector3 pos)
        {
            pos = -pos;
            if (ModeScreenBase == null)
            {
                MoveAni = null;
                yield break;
            }
            CursorController.Instance.DisableClick(true);
            Vector3 orginalPos = ModeScreenBase.anchoredPosition3D;
            float timer = 0f;
            while (timer < 0.5f)
            {
                timer += Time.unscaledDeltaTime;
                ModeScreenBase.anchoredPosition3D = orginalPos + (pos - orginalPos) * math.sin(timer * math.PI);
                yield return null;
            }
            CursorController.Instance.DisableClick(false);
            ModeScreenBase.anchoredPosition3D = pos;
            MoveAni = null;
            yield break;
        }

        //Why
        public void LoadSceneObject(SceneObject sceneToStart, bool createsASave = false, int lives = 2, Mode mode = Mode.Main, ElevatorScreen? elevatorScreen = null)
        {
            if (BT_ModeObjectScreen == null || sceneToStart == null)
            {
                return;
            }

            GameLoader? gameLoader;
            if (NilLibPlugin.assetMan.TryGet("loader", out GameLoader loader))
            {
                if (elevatorScreen == null)
                {
                    if (NilLibPlugin.assetMan.TryGet("Elevator", out ElevatorScreen Elevator))
                    {
                        elevatorScreen = Instantiate(Elevator);
                    }
                }
                if (elevatorScreen != null)
                {
                    gameLoader = Instantiate(loader);
                    gameLoader.AssignElevatorScreen(elevatorScreen);
                }
                else
                {
                    BasePlugin.LogStatic("No ElevatorScreen?", 2);
                    return;
                }
            }
            else
            {
                BasePlugin.LogStatic("No GameLoader?", 2);
                return;
            }

            BT_ModeObjectScreen.ScreenTransform.gameObject.SetActive(false);
            if (seedInput == null)
            {
                gameLoader.useSeed = false;
            }
            else
            {
                gameLoader.ReflectionSetVariable("seedInput", seedInput);
                gameLoader.CheckSeed();
            }
            gameLoader.Initialize(math.min(math.max(0, lives), 2));
            gameLoader.SetMode((int)mode);
            gameLoader.SetSave(createsASave);
            gameLoader.LoadLevel(sceneToStart);
            elevatorScreen.gameObject.SetActive(true);
        }
    }
}
