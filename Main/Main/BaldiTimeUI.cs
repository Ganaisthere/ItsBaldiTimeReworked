using ItsBaldiTimeReworked.CompatsAndSupports;
using ItsBaldiTimeReworked.Effects;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace ItsBaldiTimeReworked.Main
{
    public class BaldiTimeHudManager : MonoBehaviour
    {
        public static BaldiTimeHudManager? Instance { get; internal set; }
        public RectTransform RectTransform => gameObject.GetOrAddComponent<RectTransform>();

        public float displayedPoint = 0f, rankAniTimer = 0f, numOld = 0f;

        public GameObject? TimerBar_Obj;
        public Image? TimerBarBackground, TimerBarOverlay, TimerBarNiddle, TimerBarBaldiFace;
        public Mask? TimerBarBackgroundMask;
        public TextMeshProUGUI? TimerBarTextShadow, TimerBarText;
        public float TimerBarTimer = 0f;

        public GameObject? PointDisplay_Obj;
        public Image? Rank, RankOverlay;
        public Mask? RankOverlayMask;
        public TextMeshProUGUI? PointDisplayText;
        public float oldPoint = 0f;

        public GameObject? ComboBar_Obj;
        public Image? ComboBarBackGround, ComboBarNiddle, ComboBarOverlay;
        public TextMeshProUGUI? ComboBarText;
        public float ComboBarTimer = 0f, ComboTimer = 0f;

        public GameObject? WarTimerBase_Obj;
        public Image? WarTimer;
        public TextMeshProUGUI? WarTimerText;

        public GameObject? BBIGTimerBase_Obj;
        public Image? BBIGTimer;
        public Image[] BBIGTimerTexts = new Image[0];
        public Sprite[] Segment_Sheet = new Sprite[0];

        public GameObject? SMBRStyleComboBarBase_Obj;
        public RawImage? SMBRStyleComboBarBG, SMBRStyleComboBar;
        public TextMeshProUGUI? SMBRStyleComboBarText;


        public void Awake()
        {
            Instance = this;
            Initialize();
        }

        public void Initialize()
        {
            displayedPoint = 0f;
            rankAniTimer = 0f;
            numOld = 0f;
            ComboBarTimer = 0f;
            ComboTimer = 0f;
            TimerBarTimer = 0f;

            transform.SetAsFirstSibling();

            KeepSame();
            if (PointDisplay_Obj == null)
            {
                SetupPointDisplay();
            }
            if (BasePlugin.Instance?.ConfigMoreBBIGStyleHud == null || !BasePlugin.Instance.ConfigMoreBBIGStyleHud.Value)
            {
                if (ComboBar_Obj == null)
                {
                    SetupComboBar();
                }
                if (WarTimerBase_Obj == null)
                {
                    SetupWarTimer();
                }
                if (TimerBar_Obj == null)
                {
                    SetupTimerBar();
                }
                RectTransform TimerBar_Obj_RectTransform = TimerBar_Obj.GetOrAddComponent<RectTransform>();
                TimerBar_Obj_RectTransform.anchoredPosition3D = new Vector3(0f, -48f, 0f);
                RectTransform WarTimer_Obj_RectTransform = WarTimerBase_Obj.GetOrAddComponent<RectTransform>();
                WarTimer_Obj_RectTransform.anchoredPosition3D = new Vector3(0f, 35f, 0f);
            }
            else
            {
                if (BBIGTimerBase_Obj == null)
                {
                    SetupBBIGTimer();
                }
                if (SMBRStyleComboBarBase_Obj == null)
                {
                    SetupSMBRStyleComboBar();
                }
                BBIGTimerBase_Obj.GetOrAddComponent<RectTransform>().anchoredPosition3D = Vector3.zero;
            }
        }
        public void Update()
        {
            KeepSame();
            if (TimerBar_Obj != null)
            {
                UpdateTimerBar();
            }
            if (PointDisplay_Obj != null)
            {
                UpdatePointDisplay();
            }
            if (ComboBar_Obj != null)
            {
                UpdateComboBar();
            }
            if (WarTimerBase_Obj != null)
            {
                UpdateWarTimer();
            }
            if (BBIGTimerBase_Obj != null)
            {
                UpdateBBIGTimer();
            }
            if (SMBRStyleComboBarBase_Obj != null)
            {
                UpdateSMBRStyleComboBar();
            }
        }

        public void KeepSame()
        {
            RectTransform parentRectTransform = transform.parent.gameObject.GetComponent<RectTransform>();
            RectTransform.anchoredPosition3D = parentRectTransform.anchoredPosition3D;
            RectTransform.sizeDelta = parentRectTransform.sizeDelta;
            transform.rotation = parentRectTransform.rotation;

            transform.localScale = Vector3.one;
            if (Singleton<BaseGameManager>.Instance == null)
            {
                displayedPoint = 0f;
                numOld = 0f;
                transform.localScale = Vector3.zero;
            }
            else if (Singleton<BaseGameManager>.Instance.managerNameKey.Contains("Pit") || Singleton<BaseGameManager>.Instance.InPitstop())
            {
                transform.localScale = Vector3.zero;
            }
        }

        public void SetupBBIGTimer()
        {
            BBIGTimerBase_Obj = new GameObject("BBIGTimer");
            BBIGTimerBase_Obj.transform.SetParent(gameObject.transform);
            BBIGTimerBase_Obj.transform.localScale = Vector3.one;
            var BBIGTimerBase_Obj_RectTransform = BBIGTimerBase_Obj.GetOrAddComponent<RectTransform>();
            BBIGTimerBase_Obj_RectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            BBIGTimerBase_Obj_RectTransform.anchorMax = new Vector2(0.5f, 1f);
            BBIGTimerBase_Obj_RectTransform.anchorMin = new Vector2(0.5f, 1f);
            BBIGTimerBase_Obj_RectTransform.pivot = new Vector2(0.5f, 0.5f);

            BBIGTimer = new GameObject("Image").AddComponent<Image>();
            BBIGTimer.transform.SetParent(BBIGTimerBase_Obj.transform);
            BBIGTimer.transform.localScale = Vector3.one;
            BBIGTimer.rectTransform.sizeDelta = new Vector2(158f, 54f);
            BBIGTimer.rectTransform.pivot = new Vector2(0.5f, 0f);
            BBIGTimer.rectTransform.anchoredPosition3D = Vector3.zero;
            BBIGTimer.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_BBIGTimerBar");

            Segment_Sheet = new Sprite[11];
            for (int i = 0; i < 11; i++)
            {
                Segment_Sheet[i] = AssetFinder.FindOfTypeWithName<Sprite>($"Segment_Sheet_{i}", true);
            }

            BBIGTimerTexts = new Image[5];
            Image OhYes(string i, Vector3 Pos, int sprite = 0)
            {
                var image = new GameObject($"Text ({i})").AddComponent<Image>();
                image.transform.SetParent(BBIGTimerBase_Obj.transform);
                image.transform.localScale = Vector3.one;
                image.rectTransform.sizeDelta = new Vector2(32f, 32f);
                image.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                image.rectTransform.anchoredPosition3D = Pos;
                image.sprite = Segment_Sheet[sprite];
                return image;
            }
            BBIGTimerTexts[0] = OhYes("0", new Vector3(-34f, 25f, 0f));
            BBIGTimerTexts[1] = OhYes("1", new Vector3(-12f, 25f, 0f));
            BBIGTimerTexts[2] = OhYes("2", new Vector3(20f, 25f, 0f));
            BBIGTimerTexts[3] = OhYes("3", new Vector3(42f, 25f, 0f));
            BBIGTimerTexts[4] = OhYes(":", new Vector3(-20f, 25f, 0f), 10);
            BBIGTimerTexts[4].rectTransform.sizeDelta = new Vector2(64f, 32f);
        }

        public void SetupTimerBar()
        {
            TimerBar_Obj = new GameObject("TimerBar");
            TimerBar_Obj.transform.SetParent(gameObject.transform);
            TimerBar_Obj.transform.localScale = Vector3.one;
            RectTransform TimerBar_Obj_RectTransform = TimerBar_Obj.GetOrAddComponent<RectTransform>();
            TimerBar_Obj_RectTransform.anchoredPosition3D = new Vector3(0f, -48f, 0f);
            TimerBar_Obj_RectTransform.anchorMax = new Vector2(0.5f, 0f);
            TimerBar_Obj_RectTransform.anchorMin = new Vector2(0.5f, 0f);

            GameObject TimerBarBackgroundMask_Obj = new GameObject("TimerBarBackgroundMask");
            TimerBarBackgroundMask_Obj.transform.SetParent(TimerBar_Obj.transform, false);
            TimerBarBackgroundMask_Obj.AddComponent<RawImage>();
            TimerBarBackgroundMask = TimerBarBackgroundMask_Obj.AddComponent<Mask>();
            TimerBarBackgroundMask.rectTransform.sizeDelta = new Vector2(0f, 32f);
            TimerBarBackgroundMask.rectTransform.pivot = new Vector2(0f, 0.5f);
            TimerBarBackgroundMask.rectTransform.anchoredPosition3D = new Vector3(-128f, 0f, 0f);
            TimerBarBackgroundMask.showMaskGraphic = false;

            GameObject TimerBarBackground_Obj = new GameObject("TimerBarBackground");
            TimerBarBackground_Obj.transform.SetParent(TimerBarBackgroundMask_Obj.transform, false);
            TimerBarBackground = TimerBarBackground_Obj.AddComponent<Image>();
            TimerBarBackground.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_TimerBar_1");
            TimerBarBackground.rectTransform.sizeDelta = new Vector2(512f, 32f);
            TimerBarBackground.rectTransform.anchoredPosition3D = new Vector3(256f, 0f, 0f);
            TimerBarBackground.maskable = true;

            GameObject TimerBarOverlay_Obj = new GameObject("TimerBarOverlay");
            TimerBarOverlay_Obj.transform.SetParent(TimerBar_Obj.transform, false);
            TimerBarOverlay = TimerBarOverlay_Obj.AddComponent<Image>();
            TimerBarOverlay.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_TimerBar_0");
            TimerBarOverlay.rectTransform.sizeDelta = new Vector2(256f, 32f);
            TimerBarOverlay.rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);

            GameObject TimerBarNiddle_Obj = new GameObject("TimerBarNiddle");
            TimerBarNiddle_Obj.transform.SetParent(TimerBar_Obj.transform, false);
            TimerBarNiddle = TimerBarNiddle_Obj.AddComponent<Image>();
            TimerBarNiddle.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_TimerBar_2");
            TimerBarNiddle.rectTransform.sizeDelta = new Vector2(48f, 48f);
            TimerBarNiddle.rectTransform.anchoredPosition3D = new Vector3(-128f, 0f, 0f);

            GameObject TimerBarBaldiFace_Obj = new GameObject("TimerBarBaldiFace");
            TimerBarBaldiFace_Obj.transform.SetParent(TimerBar_Obj.transform, false);
            TimerBarBaldiFace = TimerBarBaldiFace_Obj.AddComponent<Image>();
            TimerBarBaldiFace.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_TimerBar_Baldi_Sheet_0");
            TimerBarBaldiFace.rectTransform.sizeDelta = new Vector2(96f, 96f);
            TimerBarBaldiFace.rectTransform.anchoredPosition3D = new Vector3(128f, 0f, 0f);

            GameObject TimerBarTextShadow_Obj = new GameObject("TimerBarTextShadow");
            TimerBarTextShadow_Obj.transform.SetParent(TimerBar_Obj.transform, false);
            TimerBarTextShadow = TimerBarTextShadow_Obj.AddComponent<TextMeshProUGUI>();
            TimerBarTextShadow.rectTransform.sizeDelta = new Vector2(128f, 128f);
            TimerBarTextShadow.rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            TimerBarTextShadow.alignment = TextAlignmentOptions.Center;
            TimerBarTextShadow.color = Color.black;
            TimerBarTextShadow.fontSize = 24f;
            TimerBarTextShadow.text = "0:00";

            GameObject TimerBarText_Obj = new GameObject("TimerBarText");
            TimerBarText_Obj.transform.SetParent(TimerBarTextShadow_Obj.transform, false);
            TimerBarText = TimerBarText_Obj.AddComponent<TextMeshProUGUI>();
            TimerBarText.rectTransform.sizeDelta = new Vector2(128f, 128f);
            TimerBarText.rectTransform.anchoredPosition3D = new Vector3(-1f, 1f, 0f);
            TimerBarText.alignment = TextAlignmentOptions.Center;
            TimerBarText.color = Color.white;
            TimerBarText.fontSize = 24f;
            TimerBarText.text = TimerBarTextShadow.text;
        }

        public void UpdateBBIGTimer()
        {
            if (BaldiTimeManager.Instance == null || BBIGTimerBase_Obj == null)
            {
                return;
            }
            BBIGTimerBase_Obj.transform.localScale = Vector3.one;
            if (Other.CLC("Nil.NullscapeinBB"))
            {
                if (NullscapeinBBCompats.ContainCurse("NoBaldiTimeTimerDisplay"))
                {
                    BBIGTimerBase_Obj.transform.localScale = Vector3.zero;
                }
            }
            float displayTime = BaldiTimeManager.Instance.pizzaTimer;
            if (BaldiTimeManager.Instance.war)
            {
                displayTime = BaldiTimeManager.Instance.warTimer;
            }
            string m = Mathf.Floor(displayTime / 60f).ToString("00");
            if (m.Length > 2)
            {
                m = "99";
            }
            string n = (displayTime % 60f).ToString("00");
            void JustDoIt(int i, string text)
            {
                if (BBIGTimerTexts.Length <= i + 1 || BBIGTimerTexts[i] == null)
                {
                    return;
                }
                string find = text == "-" ? "0" : text;
                BBIGTimerTexts[i].sprite = Segment_Sheet[int.Parse(find)];
            }
            JustDoIt(0, m.Substring(0, 1));
            JustDoIt(1, m.Substring(1, 1));
            JustDoIt(2, n.Substring(0, 1));
            JustDoIt(3, n.Substring(1, 1));
            foreach (var i in BBIGTimerTexts)
            {
                if (i != null)
                {
                    if (BaldiTimeManager.Instance.war || BaldiTimeManager.Instance.pizzaTimer <= 0f)
                    {
                        i.color = Color.red;
                    }
                    else if (BaldiTimeManager.Instance.pizzaTimer >= 60f)
                    {
                        i.color = Color.white;
                    }
                    else
                    {
                        var edit = BaldiTimeManager.Instance.pizzaTimer / 60f;
                        i.color = new Color(1f, edit, edit, 1f);
                    }
                }
            }
        }

        public void UpdateTimerBar()
        {
            if (BaldiTimeManager.Instance == null || TimerBar_Obj == null)
            {
                return;
            }
            TimerBar_Obj.transform.localScale = Vector3.one;
            if (Other.CLC("Nil.NullscapeinBB"))
            {
                if (NullscapeinBBCompats.ContainCurse("NoBaldiTimeTimerDisplay"))
                {
                    TimerBar_Obj.transform.localScale = Vector3.zero;
                }
            }
            if (BaldiTimeManager.Instance.pizzaTimer > 0)
            {
                if (TimerBarTimer < 20f)
                {
                    TimerBarTimer += Time.deltaTime;
                }
                else
                {
                    TimerBarTimer = 0f;
                }

                if (TimerBarTimer % 2f > 1f)
                {
                    TimerBarBaldiFace.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_TimerBar_Baldi_Sheet_0");
                }
                else
                {
                    TimerBarBaldiFace.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_TimerBar_Baldi_Sheet_1");
                }

                TimerBarBackground.rectTransform.anchoredPosition3D = new Vector3(128f - 256f * (TimerBarTimer / 20f), 0f, 0f);

                TimerBarBackgroundMask.rectTransform.sizeDelta = new Vector2(256f * (1f - BaldiTimeManager.Instance.pizzaTimer / BaldiTimeManager.Instance.pizzaTimerTotal), 32f);

                TimerBarNiddle.rectTransform.anchoredPosition3D = new Vector3(-128f + 256f * (1f - BaldiTimeManager.Instance.pizzaTimer / BaldiTimeManager.Instance.pizzaTimerTotal), 0f, 0f);

                TimerBarNiddle.transform.localScale = new Vector3(1f + 0.5f * math.sin(BaldiTimeManager.Instance.pizzaTimer * math.PI / 2f), 1f - 0.5f * math.sin(BaldiTimeManager.Instance.pizzaTimer * math.PI / 2f), 1f);

                TimerBarTextShadow.text = string.Format("{0}:{1}", Mathf.Floor(BaldiTimeManager.Instance.pizzaTimer / 60f).ToString("0"), (BaldiTimeManager.Instance.pizzaTimer % 60f).ToString("00"));
                TimerBarText.text = TimerBarTextShadow.text;
            }
            else
            {
                TimerBarTimer = 0f;
            }
        }

        public IEnumerator BBIGTimerFall(float time = 3f)
        {
            if (BBIGTimerBase_Obj == null)
            {
                yield break;
            }
            float timer = 0f;
            while (timer < time)
            {
                timer += Time.deltaTime;
                BBIGTimerBase_Obj.GetComponent<RectTransform>().anchoredPosition3D = new Vector3(0f, 0f - 54f * (timer / time), 0f);
                yield return null;
            }
            BBIGTimerBase_Obj.GetComponent<RectTransform>().anchoredPosition3D = new Vector3(0f, -54f, 0f);
            yield break;
        }

        public IEnumerator TimerBarRaise()
        {
            if (TimerBar_Obj == null)
            {
                yield break;
            }

            yield return new WaitForSeconds(2f);

            RectTransform TimerBar_Obj_RectTransform = TimerBar_Obj.GetOrAddComponent<RectTransform>();
            float timer = 0f;
            while (timer < 3f)
            {
                timer += Time.deltaTime;
                TimerBar_Obj_RectTransform.anchoredPosition3D = new Vector3(0f, -48f + 140f * math.sin(timer / 3f * math.PI / 2f), 0f);
                yield return null;
            }
            TimerBar_Obj_RectTransform.anchoredPosition3D = new Vector3(0f, 92f, 0f);
            yield break;
        }

        public IEnumerator BBIGTimerRaise(float time = 3f)
        {
            if (BBIGTimerBase_Obj == null)
            {
                yield break;
            }
            float timer = 0f;
            while (timer < time)
            {
                timer += Time.deltaTime;
                BBIGTimerBase_Obj.GetComponent<RectTransform>().anchoredPosition3D = new Vector3(0f, -54f + 54f * (timer / time), 0f);
                yield return null;
            }
            BBIGTimerBase_Obj.GetComponent<RectTransform>().anchoredPosition3D = Vector3.zero;
            yield break;
        }

        public IEnumerator TimerBarFall()
        {
            if (TimerBar_Obj == null || TimerBarBaldiFace == null)
            {
                yield break;
            }

            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_BaldiFaceLaugh"));

            float timer = 0f;
            while (timer < 0.4f)
            {
                timer += Time.deltaTime;
                for (int i = 0; i < 8; i++)
                {
                    if (timer < 0.4f / 8f * (i + 1))
                    {
                        TimerBarBaldiFace.sprite = BasePlugin.AssetMan.Get<Sprite>($"BT_TimerBar_Baldi_Sheet_{i + 2}");
                        break;
                    }
                }
                yield return null;
            }
            TimerBarBaldiFace.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_TimerBar_Baldi_Sheet_9");

            yield return new WaitForSeconds(2.6f);

            RectTransform TimerBar_Obj_RectTransform = TimerBar_Obj.GetOrAddComponent<RectTransform>();
            timer = 0f;
            while (timer < 3f)
            {
                timer += Time.deltaTime;
                TimerBar_Obj_RectTransform.anchoredPosition3D = new Vector3(0f, -48f + 140f * math.sin((1f - timer / 3f) * math.PI / 2f), 0f);
                yield return null;
            }
            TimerBar_Obj_RectTransform.anchoredPosition3D = new Vector3(0f, -48f, 0f);
            yield break;
        }

        public void SetupPointDisplay()
        {
            PointDisplay_Obj = new GameObject("PointDisplay");
            PointDisplay_Obj.transform.SetParent(gameObject.transform);
            PointDisplay_Obj.transform.localScale = Vector3.one;
            RectTransform PointDisplay_Obj_RectTransform = PointDisplay_Obj.GetOrAddComponent<RectTransform>();
            PointDisplay_Obj_RectTransform.anchoredPosition3D = new Vector3(130f, -68f, 0f);
            PointDisplay_Obj_RectTransform.anchorMax = new Vector2(0f, 1f);
            PointDisplay_Obj_RectTransform.anchorMin = new Vector2(0f, 1f);
            PointDisplay_Obj_RectTransform.sizeDelta = new Vector2(240f, 60f);

            GameObject Rank_Obj = new GameObject("Rank");
            Rank_Obj.transform.SetParent(PointDisplay_Obj.transform, false);
            Rank = Rank_Obj.AddComponent<Image>();
            Rank.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Rank_D_0");
            Rank.rectTransform.sizeDelta = new Vector2(40f, 40f);
            Rank.rectTransform.anchoredPosition3D = new Vector3(-106f, 0f, 0f);

            GameObject RankOverlayMask_Obj = new GameObject("RankOverlayMask");
            RankOverlayMask_Obj.transform.SetParent(Rank_Obj.transform, false);
            RankOverlayMask_Obj.AddComponent<RawImage>();
            RankOverlayMask = RankOverlayMask_Obj.AddComponent<Mask>();
            RankOverlayMask.rectTransform.sizeDelta = Rank.rectTransform.sizeDelta;
            RankOverlayMask.rectTransform.anchoredPosition3D = new Vector3(0f, -48f, 0f);
            RankOverlayMask.showMaskGraphic = false;

            GameObject RankOverlay_Obj = new GameObject("RankOverlay");
            RankOverlay_Obj.transform.SetParent(RankOverlayMask_Obj.transform, false);
            RankOverlay = RankOverlay_Obj.AddComponent<Image>();
            RankOverlay.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Rank_D_1");
            RankOverlay.rectTransform.sizeDelta = Rank.rectTransform.sizeDelta;
            RankOverlay.rectTransform.anchoredPosition3D = new Vector3(0f, 48f, 0f);
            RankOverlay.maskable = true;

            GameObject PointDisplayText_Obj = new GameObject("PointDisplayText");
            PointDisplayText_Obj.transform.SetParent(PointDisplay_Obj.transform, false);
            PointDisplayText = PointDisplayText_Obj.AddComponent<TextMeshProUGUI>();
            PointDisplayText.rectTransform.anchoredPosition3D = new Vector3(40f, 0f, 0f);
            PointDisplayText.rectTransform.sizeDelta = new Vector2(240f, 60f);
            PointDisplayText.alignment = TextAlignmentOptions.Left;
            PointDisplayText.font = UIExtensions.FontAsset(BaldiFonts.ComicSans36);
            PointDisplayText.fontSize = 36f;
            PointDisplayText.text = "0";
            PointDisplayText.color = Color.black;
        }
        public void UpdatePointDisplay()
        {
            if (BaldiTimeManager.Instance == null)
            {
                return;
            }
            if (displayedPoint < BaldiTimeManager.Instance.points - 5)
            {
                displayedPoint += 5;
            }
            else if (displayedPoint > BaldiTimeManager.Instance.points + 5)
            {
                displayedPoint -= 5;
            }
            if (math.abs(displayedPoint - BaldiTimeManager.Instance.points) <= 5)
            {
                displayedPoint = BaldiTimeManager.Instance.points;
            }
            PointDisplayText.text = displayedPoint.ToString();

            int num = 4;
            float fill = 1f;
            void JustDoIt(float a, float b, int c)
            {
                float totalPoints = BaldiTimeManager.Instance.points + BaldiTimeManager.Instance.comboPoints;
                if (totalPoints >= BaldiTimeManager.Instance.pointsForPRank * a && totalPoints < BaldiTimeManager.Instance.pointsForPRank * b)
                {
                    num = c;
                    fill = (totalPoints - BaldiTimeManager.Instance.pointsForPRank * a) / (BaldiTimeManager.Instance.pointsForPRank * b - BaldiTimeManager.Instance.pointsForPRank * a);
                }
            }
            JustDoIt(-1f, 1f / 8f, 0);
            JustDoIt(0f, 1f / 8f, 0);
            JustDoIt(1f / 8f, 1f / 4f, 1);
            JustDoIt(1f / 4f, 1f / 2f, 2);
            JustDoIt(1f / 2f, 1f, 3);
            if (num == 4 && BaldiTimeManager.Instance.CanGetPRank)
            {
                num = 5;
                if (BaldiTimeManager.Instance.lap >= 5)
                {
                    num = 6;
                }
            }
            fill = math.abs(fill);
            RankOverlayMask.rectTransform.anchoredPosition = new Vector2(0f, -48f + fill * 48f);
            RankOverlay.rectTransform.anchoredPosition = new Vector2(0f, 48f - fill * 48f);

            BaldiTimeManager.Instance.rank = BaldiTimeManager.ranks[num];

            Rank.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Rank_" + BaldiTimeManager.Instance.rank + "_0");
            Sprite Rank_1 = BasePlugin.AssetMan.Get<Sprite>("BT_Rank_" + BaldiTimeManager.Instance.rank + "_1");
            if (Rank_1 == null)
            {
                RankOverlay.color = new Color(0f, 0f, 0f, 0f);
            }
            else
            {
                RankOverlay.sprite = Rank_1;
                RankOverlay.color = new Color(1f, 1f, 1f, 1f);
            }
            if (numOld != num && BaldiTimeManager.Instance.pointsForPRank > 0 && BaldiTimeManager.Instance.points > 0)
            {
                if (Time.timeScale > 0)
                {
                    if (numOld < num)
                    {
                        Singleton<CoreGameManager>.Instance.audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_rankup" + (math.min(num, 4) + 1).ToString()));
                    }
                    else
                    {
                        Singleton<CoreGameManager>.Instance.audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_rankdown" + (math.max(num, 0) + 1).ToString()));
                    }
                }
                numOld = num;
                rankAniTimer = 0.25f;
            }
            if (rankAniTimer > 0f)
            {
                Rank.rectTransform.localScale = new Vector3(1f + rankAniTimer * 2f, 1f + rankAniTimer * 2f, 1f);
                rankAniTimer -= Time.deltaTime;
            }
            else
            {
                Rank.rectTransform.localScale = Vector3.one;
            }

            if (oldPoint != BaldiTimeManager.Instance.points + BaldiTimeManager.Instance.comboPoints)
            {
                float chaju = BaldiTimeManager.Instance.points + BaldiTimeManager.Instance.comboPoints - oldPoint;
                oldPoint = BaldiTimeManager.Instance.points + BaldiTimeManager.Instance.comboPoints;

                IEnumerator PDAni()
                {
                    GameObject pd_Obj = new GameObject("pd");
                    pd_Obj.transform.SetParent(PointDisplayText.transform);
                    TMP_Text pd = pd_Obj.AddComponent<TextMeshProUGUI>();
                    pd.rectTransform.localScale = Vector3.one;
                    pd.rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
                    pd.rectTransform.sizeDelta = PointDisplayText.rectTransform.sizeDelta;
                    pd.alignment = TextAlignmentOptions.Left;
                    pd.fontSize = 24f;
                    pd.text = chaju.ToString();
                    pd.color = Color.red;
                    if (chaju > 0f)
                    {
                        pd.text = "+" + chaju.ToString();
                        pd.color = Color.green;
                    }

                    Vector3 vector = pd.rectTransform.anchoredPosition;
                    float timer = 0f;
                    while (timer < 0.5f)
                    {
                        if (Singleton<BaseGameManager>.Instance == null)
                        {
                            Destroy(pd.gameObject);
                            yield break;
                        }
                        pd.rectTransform.anchoredPosition = vector + new Vector3(0f, 64f, 0f) * timer;
                        timer += Time.unscaledDeltaTime;
                        pd.color = new Color(pd.color.r, pd.color.g, pd.color.b, 1f - timer * 2f);
                        yield return null;
                    }

                    Destroy(pd_Obj);
                    yield break;
                }

                StartCoroutine(PDAni());
            }
        }

        public void SetupSMBRStyleComboBar()
        {
            SMBRStyleComboBarBase_Obj = new GameObject("SMBRStyleComboBarBase");
            SMBRStyleComboBarBase_Obj.transform.SetParent(transform);
            SMBRStyleComboBarBase_Obj.transform.localScale = Vector3.one;
            var rectTransform = SMBRStyleComboBarBase_Obj.AddComponent<RectTransform>();
            rectTransform.anchorMax = new Vector2(0f, 1f);
            rectTransform.anchorMin = new Vector2(0f, 1f);
            rectTransform.anchoredPosition3D = new Vector3(4f, -94f, 0f);

            SMBRStyleComboBarBG = new GameObject("BG").AddComponent<RawImage>();
            SMBRStyleComboBarBG.transform.SetParent(SMBRStyleComboBarBase_Obj.transform);
            SMBRStyleComboBarBG.transform.localScale = Vector3.one;
            SMBRStyleComboBarBG.rectTransform.anchoredPosition3D = Vector3.zero;
            SMBRStyleComboBarBG.rectTransform.sizeDelta = new Vector2(120f, 5f);
            SMBRStyleComboBarBG.rectTransform.pivot = new Vector2(0f, 0.5f);
            SMBRStyleComboBarBG.color = Color.black;

            SMBRStyleComboBar = new GameObject("Overlay").AddComponent<RawImage>();
            SMBRStyleComboBar.transform.SetParent(SMBRStyleComboBarBase_Obj.transform);
            SMBRStyleComboBar.transform.localScale = Vector3.one;
            SMBRStyleComboBar.rectTransform.anchoredPosition3D = new Vector3(1f, 0f, 0f);
            SMBRStyleComboBar.rectTransform.sizeDelta = new Vector2(118f, 3f);
            SMBRStyleComboBar.rectTransform.pivot = new Vector2(0f, 0.5f);
            SMBRStyleComboBar.color = new Color(0.666f, 0f, 1f, 1f);

            SMBRStyleComboBarText = new GameObject("Text").AddComponent<TextMeshProUGUI>();
            SMBRStyleComboBarText.transform.SetParent(SMBRStyleComboBarBase_Obj.transform);
            SMBRStyleComboBarText.transform.localScale = Vector3.one;
            SMBRStyleComboBarText.rectTransform.anchoredPosition3D = Vector3.zero;
            SMBRStyleComboBarText.rectTransform.sizeDelta = new Vector2(200f, 200f);
            SMBRStyleComboBarText.rectTransform.pivot = new Vector2(0f, 1f);
            SMBRStyleComboBarText.color = Color.black;
            SMBRStyleComboBarText.alignment = TextAlignmentOptions.TopLeft;
            SMBRStyleComboBarText.text = "325 Combo!";
        }

        public void SetupComboBar()
        {
            ComboBar_Obj = new GameObject("ComboBar");
            ComboBar_Obj.transform.SetParent(gameObject.transform);
            ComboBar_Obj.transform.localScale = Vector3.one;
            RectTransform ComboBar_Obj_RectTransform = ComboBar_Obj.GetOrAddComponent<RectTransform>();
            ComboBar_Obj_RectTransform.anchoredPosition3D = new Vector3(-96f, 80f, 0f);
            ComboBar_Obj_RectTransform.anchorMax = Vector2.one;
            ComboBar_Obj_RectTransform.anchorMin = Vector2.one;
            ComboBar_Obj_RectTransform.sizeDelta = new Vector2(192f, 192f);

            GameObject ComboBarBackGround_Obj = new GameObject("ComboBarBackGround");
            ComboBarBackGround_Obj.transform.SetParent(ComboBar_Obj.transform);
            ComboBarBackGround = ComboBarBackGround_Obj.AddComponent<Image>();
            ComboBarBackGround.transform.localScale = Vector3.one;
            ComboBarBackGround.rectTransform.anchoredPosition3D = Vector3.zero;
            ComboBarBackGround.rectTransform.sizeDelta = new Vector2(192f, 192f);
            ComboBarBackGround.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ComboDisplay_1");

            GameObject ComboBarNiddle_Obj = new GameObject("ComboBarNiddle");
            ComboBarNiddle_Obj.transform.SetParent(ComboBar_Obj.transform);
            ComboBarNiddle = ComboBarNiddle_Obj.AddComponent<Image>();
            ComboBarNiddle.transform.localScale = Vector3.one;
            ComboBarNiddle.rectTransform.anchoredPosition3D = new Vector3(120f, 0f, 0f);
            ComboBarNiddle.rectTransform.sizeDelta = new Vector2(192f, 192f);
            ComboBarNiddle.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ComboDisplay_3");

            GameObject ComboBarOverlay_Obj = new GameObject("ComboBarOverlay");
            ComboBarOverlay_Obj.transform.SetParent(ComboBar_Obj.transform);
            ComboBarOverlay = ComboBarOverlay_Obj.AddComponent<Image>();
            ComboBarOverlay.transform.localScale = Vector3.one;
            ComboBarOverlay.rectTransform.anchoredPosition3D = Vector3.zero;
            ComboBarOverlay.rectTransform.sizeDelta = new Vector2(192f, 192f);
            ComboBarOverlay.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ComboDisplay_0");

            GameObject ComboBarText_Obj = new GameObject("ComboBarText");
            ComboBarText_Obj.transform.SetParent(ComboBar_Obj.transform);
            ComboBarText = ComboBarText_Obj.AddComponent<TextMeshProUGUI>();
            ComboBarText.transform.localScale = Vector3.one;
            ComboBarText.rectTransform.anchoredPosition3D = new Vector3(10f, -60f, 0f);
            ComboBarText.rectTransform.sizeDelta = new Vector2(130f, 32f);
            ComboBarText.alignment = TextAlignmentOptions.Right;
            ComboBarText.fontSize = 24;
            ComboBarText.color = Color.green;
            ComboBarText.text = Other.GLT("Hud_Combo");
            TextOutline.CreateOutline(ComboBarText, Color.black, Color.white);
        }

        public void UpdateComboBar()
        {
            if (BaldiTimeManager.Instance == null || ComboBarNiddle == null || ComboBar_Obj == null || ComboBarText == null)
            {
                return;
            }
            float shouldXPos = math.round(120f * (BaldiTimeManager.Instance.comboTimer / BaldiTimeManager.Instance.comboTimerMax));
            if (BaldiTimeManager.Instance.comboTimer > 0 && BaldiTimeManager.Instance.combo > 0)
            {
                ComboBarTimer += Time.deltaTime;
                ComboBarTimer = math.min(0.75f, ComboBarTimer);
            }
            else
            {
                ComboBarTimer -= Time.deltaTime;
                ComboBarTimer = math.max(0f, ComboBarTimer);
                shouldXPos = 120f;
            }

            if (ComboBarNiddle.rectTransform.anchoredPosition3D.x < shouldXPos - 1)
            {
                ComboBarNiddle.rectTransform.anchoredPosition3D += new Vector3(1f, 0f, 0f);
            }
            else if (ComboBarNiddle.rectTransform.anchoredPosition3D.x > shouldXPos + 1)
            {
                ComboBarNiddle.rectTransform.anchoredPosition3D -= new Vector3(1f, 0f, 0f);
            }
            else
            {
                ComboBarNiddle.rectTransform.anchoredPosition3D = new Vector3(shouldXPos, 0f, 0f);
            }

            RectTransform ComboBar_Obj_RectTransform = ComboBar_Obj.GetOrAddComponent<RectTransform>();
            ComboBar_Obj_RectTransform.anchoredPosition3D = new Vector3(-96f, 96f - 192f * math.sin((ComboBarTimer / 0.75f) * math.PI / 2f), 0f);

            ComboBarText.text = string.Format(Other.GLT("Hud_Combo"), BaldiTimeManager.Instance.combo.ToString());
            //ComboBarTextShadow.text = BaldiTimeActions.combo + " " + Other.GLT("Hud_Combo");

            if (BaldiTimeManager.Instance.comboKeep)
            {
                ComboBarNiddle.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ComboDisplay_3");
            }
            else
            {
                ComboBarNiddle.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ComboDisplay_2");
            }
        }

        public void UpdateSMBRStyleComboBar()
        {
            if (BaldiTimeManager.Instance == null || SMBRStyleComboBar == null || SMBRStyleComboBarText == null || SMBRStyleComboBarBase_Obj == null)
            {
                return;
            }
            float comboTimer = BaldiTimeManager.Instance.comboTimer;
            float comboTimerMax = BaldiTimeManager.Instance.comboTimerMax;
            if (comboTimer > 0 && BaldiTimeManager.Instance.combo > 0)
            {
                ComboBarTimer += Time.deltaTime;
                ComboBarTimer = math.min(0.75f, ComboBarTimer);
                SMBRStyleComboBar.rectTransform.sizeDelta = new Vector2(118f * (comboTimer / comboTimerMax), 3f);
            }
            else
            {
                ComboBarTimer -= Time.deltaTime;
                ComboBarTimer = math.max(0f, ComboBarTimer);
                SMBRStyleComboBar.rectTransform.sizeDelta = Vector3.zero;
            }
            RectTransform rectTransform = SMBRStyleComboBarBase_Obj.GetOrAddComponent<RectTransform>();
            rectTransform.anchoredPosition3D = new Vector3(-124f + Mathf.Round(128f * Mathf.Sin((ComboBarTimer / 0.75f) * Mathf.PI / 2f)), -94f, 0f);

            SMBRStyleComboBarText.text = string.Format(Other.GLT("Hud_Combo"), BaldiTimeManager.Instance.combo.ToString());

            if (BaldiTimeManager.Instance.comboKeep)
            {
                SMBRStyleComboBar.color = new Color(0.666f, 0f, 1f, 1f);
            }
            else
            {
                SMBRStyleComboBar.color = Color.white;
            }
        }

        public IEnumerator ShowComboLevel()
        {
            if (BaldiTimeUI.AllComboLevels.Count <= 0)
            {
                yield break;
            }

            GameObject ComboLevel_Obj = new GameObject("ComboLevel");
            ComboLevel_Obj.transform.SetParent(gameObject.transform);
            ComboLevel_Obj.transform.SetAsFirstSibling();
            Image ComboLevel = ComboLevel_Obj.AddComponent<Image>();
            ComboLevel.rectTransform.anchorMax = Vector2.one;
            ComboLevel.rectTransform.anchorMin = Vector2.one;
            ComboLevel.rectTransform.anchoredPosition3D = new Vector3(96f, -216f, 0f);
            ComboLevel.rectTransform.sizeDelta = new Vector2(160f, 96f);
            ComboLevel.transform.localScale = Vector3.one;
            ComboLevel.sprite = BaldiTimeUI.AllComboLevels[Random.Range(0, BaldiTimeUI.AllComboLevels.Count - 1)];

            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_comboup" + Random.Range(1, 3).ToString()));

            float timer = 0f;
            while (timer < 3f)
            {
                timer += Time.deltaTime;
                float edit = math.sin(timer / 3f * math.PI);
                ComboLevel.rectTransform.anchoredPosition3D = new Vector3(96f - 192f * edit, -232f, 0f);
                yield return null;
            }

            Destroy(ComboLevel_Obj);
            yield break;
        }

        public IEnumerator YouFoundSecret()
        {
            if (BaldiTimeManager.Instance == null)
            {
                yield break;
            }

            GameObject FoundSecretTextShadow_Obj = new GameObject("FoundSecretTextShadow");
            FoundSecretTextShadow_Obj.transform.SetParent(transform.parent.transform);
            TextMeshProUGUI FoundSecretTextShadow = FoundSecretTextShadow_Obj.AddComponent<TextMeshProUGUI>();
            FoundSecretTextShadow.transform.localScale = Vector3.one;
            FoundSecretTextShadow.rectTransform.anchorMax = new Vector2(0.5f, 0f);
            FoundSecretTextShadow.rectTransform.anchorMin = new Vector2(0.5f, 0f);
            FoundSecretTextShadow.rectTransform.sizeDelta = new Vector2(400f, 240f);
            float i = FoundSecretTextShadow.rectTransform.sizeDelta.y / 2f;
            FoundSecretTextShadow.rectTransform.anchoredPosition3D = new Vector3(0f, -i, 0f);
            FoundSecretTextShadow.text = string.Format(Other.GLT("Hud_FoundSecret"), BaldiTimeManager.Instance.secretRoomFound.Count.ToString(), BaldiTimeManager.Instance.secretRoomTotal.ToString());
            FoundSecretTextShadow.fontSize = 24;
            FoundSecretTextShadow.alignment = TextAlignmentOptions.Top;
            FoundSecretTextShadow.color = Color.black;

            GameObject FoundSecretText_Obj = new GameObject("FoundSecretText");
            FoundSecretText_Obj.transform.SetParent(FoundSecretTextShadow_Obj.transform);
            TextMeshProUGUI FoundSecretText = FoundSecretText_Obj.AddComponent<TextMeshProUGUI>();
            FoundSecretText.transform.localScale = Vector3.one;
            FoundSecretText.rectTransform.anchoredPosition3D = new Vector3(-1f, 1f, 0f);
            FoundSecretText.rectTransform.sizeDelta = FoundSecretTextShadow.rectTransform.sizeDelta;
            FoundSecretText.text = FoundSecretTextShadow.text;
            FoundSecretText.fontSize = 24;
            FoundSecretText.alignment = TextAlignmentOptions.Top;
            FoundSecretText.color = Color.white;

            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_sfx_secretfound"));

            float timer = 0f;
            while (timer < 3f)
            {
                timer += Time.deltaTime;
                float edit = math.sin(timer / 3f * math.PI);
                FoundSecretTextShadow.rectTransform.anchoredPosition3D = new Vector3(0f, -i + i * edit, 0f);
                yield return null;
            }

            Destroy(FoundSecretTextShadow_Obj);
            yield break;
        }

        public void SetupWarTimer()
        {
            WarTimerBase_Obj = new GameObject("WarTimerBase");
            WarTimerBase_Obj.transform.SetParent(gameObject.transform);
            WarTimerBase_Obj.transform.localScale = Vector3.one;
            RectTransform WarTimer_Obj_RectTransform = WarTimerBase_Obj.GetOrAddComponent<RectTransform>();
            WarTimer_Obj_RectTransform.anchoredPosition3D = new Vector3(0f, 35f, 0f);
            WarTimer_Obj_RectTransform.anchorMax = new Vector2(0.5f, 1f);
            WarTimer_Obj_RectTransform.anchorMin = new Vector2(0.5f, 1f);

            GameObject WarTimer_Obj = new GameObject("WarTimer");
            WarTimer_Obj.transform.SetParent(WarTimerBase_Obj.transform);
            WarTimer = WarTimer_Obj.AddComponent<Image>();
            WarTimer.rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
            WarTimer.rectTransform.sizeDelta = new Vector2(210f, 70f);
            WarTimer.transform.localScale = Vector3.one;
            WarTimer.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_WarTimer_0");

            GameObject WarTimerText_Obj = new GameObject("WarTimerText");
            WarTimerText_Obj.transform.SetParent(WarTimerBase_Obj.transform);
            WarTimerText = WarTimerText_Obj.AddComponent<TextMeshProUGUI>();
            WarTimerText.rectTransform.anchoredPosition3D = new Vector3(16f, 8f, 0f);
            WarTimerText.rectTransform.sizeDelta = new Vector2(165f, 55f);
            WarTimerText.transform.localScale = Vector3.one;
            WarTimerText.alignment = TextAlignmentOptions.Center;
            WarTimerText.font = UIExtensions.FontAsset(BaldiFonts.ComicSans36);
            WarTimerText.fontSize = 36f;
            WarTimerText.text = "0 0 : 0 0";
            WarTimerText.color = Color.red;
        }
        public void UpdateWarTimer()
        {
            if (BaldiTimeManager.Instance == null || WarTimerText == null)
            {
                return;
            }
            WarTimerBase_Obj.transform.localScale = Vector3.one;
            if (Other.CLC("Nil.NullscapeinBB"))
            {
                if (NullscapeinBBCompats.ContainCurse("NoWarTimerDisplay"))
                {
                    WarTimerBase_Obj.transform.localScale = Vector3.zero;
                }
            }
            WarTimerText.text = "0 0 : 0 0";
            if (BaldiTimeManager.Instance.warTimer > 0f)
            {
                string m = Mathf.Floor(BaldiTimeManager.Instance.warTimer / 60f).ToString("00");
                string n = (BaldiTimeManager.Instance.warTimer % 60f).ToString("00");

                WarTimerText.text = $"{m.Substring(0, 1)} {m.Substring(1, 1)} : {n.Substring(0, 1)} {n.Substring(1, 1)}";
            }

            if (BaldiTimeManager.Instance.warTimer >= 11f)
            {
                WarTimer.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_WarTimer_0");
            }
            else
            {
                WarTimer.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_WarTimer_1");
            }
        }

        public IEnumerator WarTimerRaise()
        {
            if (WarTimerBase_Obj == null)
            {
                yield break;
            }
            RectTransform WarTimer_Obj_RectTransform = WarTimerBase_Obj.GetOrAddComponent<RectTransform>();

            float timer = 0f;
            while (timer < 5f)
            {
                yield return null;
                WarTimer_Obj_RectTransform.anchoredPosition3D = new Vector3(0f, 35f - 70f * timer / 5f, 0f);
                timer += Time.deltaTime;
            }

            WarTimer_Obj_RectTransform.anchoredPosition3D = new Vector3(0f, -35f, 0f);
            yield break;
        }
    }

    public class BaldiTimeUI
    {
        public static List<Sprite> AllComboLevels = new List<Sprite>();

        public static IEnumerator LappingAnimations(BaseGameManager baseGameManager)
        {
            HudManager hudManager = Singleton<CoreGameManager>.Instance.GetHud(0);
            if (BaldiTimeManager.Instance.lap == 1 && !BasePlugin.Instance.ConfigAlwaysWarTimer.Value)
            {
                GameObject whiteFlash_Obj = new GameObject("WhiteFlash");
                whiteFlash_Obj.transform.SetParent(hudManager.transform, false);
                RawImage whiteFlash = whiteFlash_Obj.AddComponent<RawImage>();
                whiteFlash.color = new Color(1f, 1f, 1f, 1f);
                whiteFlash.rectTransform.anchorMin = new Vector2(0f, 0f);
                whiteFlash.rectTransform.anchorMax = Vector2.one;

                GameObject baldiTimeLogo_Obj = new GameObject("BaldiTimeLogo");
                baldiTimeLogo_Obj.transform.SetParent(hudManager.transform, false);
                Image baldiTimeLogoImage = baldiTimeLogo_Obj.AddComponent<Image>();
                baldiTimeLogoImage.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_BaldiTimeLogo_0");
                baldiTimeLogoImage.rectTransform.sizeDelta = new Vector2(250f, 200f);
                baldiTimeLogoImage.rectTransform.anchorMin = new Vector2(0.5f, -0.5f);
                baldiTimeLogoImage.rectTransform.anchorMax = new Vector2(0.5f, -0.5f);

                float timer = 0f;
                float timerBTLI = 0f;
                int frame = 0;
                while (timer < 2f)
                {
                    if (baseGameManager == null)
                    {
                        Object.Destroy(whiteFlash_Obj);
                        Object.Destroy(baldiTimeLogo_Obj);
                        yield break;
                    }
                    if (timer < 0.5f)
                    {
                        whiteFlash.color = new Color(1f, 1f, 1f, 1f - timer * 2f);
                    }
                    else
                    {
                        whiteFlash.color = new Color(1f, 1f, 1f, 0f);
                    }
                    baldiTimeLogoImage.rectTransform.anchorMin = new Vector2(0.5f, -0.5f + 2f * (timer / 2f));
                    baldiTimeLogoImage.rectTransform.anchorMax = new Vector2(0.5f, -0.5f + 2f * (timer / 2f));
                    if (timerBTLI < 0.08f)
                    {
                        timerBTLI += Time.deltaTime * Time.timeScale;
                    }
                    else
                    {
                        timerBTLI = 0f;
                        if (frame == 0)
                        {
                            frame = 1;
                            baldiTimeLogoImage.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_BaldiTimeLogo_0");
                        }
                        else
                        {
                            frame = 0;
                            baldiTimeLogoImage.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_BaldiTimeLogo_1");
                        }
                    }
                    timer += Time.deltaTime * Time.timeScale;
                    yield return null;
                }
                Object.Destroy(whiteFlash_Obj);
                Object.Destroy(baldiTimeLogo_Obj);
            }
            else if (BaldiTimeManager.Instance.lap >= 2)
            {
                GameObject LapFlag_Obj = new GameObject("LapFlag");
                LapFlag_Obj.transform.SetParent(hudManager.Canvas().transform, false);
                Image LapFlag = LapFlag_Obj.AddComponent<Image>();
                LapFlag.rectTransform.anchorMax = new Vector2(0.5f, 1f);
                LapFlag.rectTransform.anchorMin = new Vector2(0.5f, 1f);
                LapFlag.rectTransform.sizeDelta = new Vector2(190f, 90f);
                LapFlag.rectTransform.pivot = new Vector2(0.5f, 0f);
                LapFlag.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_Lap" + BaldiTimeManager.Instance.lap.ToString() + "Flag");//LapFlagSprites[BaldiTimeManager.Instance.lap - 2];

                float timer = 0f;
                while (timer < 3f)
                {
                    if (baseGameManager == null)
                    {
                        Object.Destroy(LapFlag_Obj);
                        yield break;
                    }
                    if (timer < 0.5f)
                    {
                        LapFlag.rectTransform.anchoredPosition3D = new Vector3(0f, -120f * timer * 2f, 0f);
                    }
                    else if (timer < 2.5f)
                    {
                        LapFlag.rectTransform.anchoredPosition3D = new Vector3(0f, -120f, 0f);
                    }
                    else
                    {
                        LapFlag.rectTransform.anchoredPosition3D = new Vector3(0f, -120f * (3f - timer) * 2f, 0f);
                    }
                    LapFlag.rectTransform.anchoredPosition3D += new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0f);
                    timer += Time.deltaTime;
                    yield return null;
                }

                Object.Destroy(LapFlag_Obj);
            }
            yield break;
        }

        public static void UpdateCam(GameCamera gameCamera)
        {
            if (BaldiTimeManager.Instance == null)
            {
                return;
            }
            if (Singleton<BaseGameManager>.Instance == null)
            {
                return;
            }
            if (Singleton<BaseGameManager>.Instance.Ec.notebookTotal <= 0)
            {
                return;
            }
            if (!BaldiTimeManager.Instance.itsBaldiTime || Time.timeScale == 0f)
            {
                return;
            }
            float lmd = BasePlugin.Instance.ConfigCameraShakeSpeed.Value;
            float sd = BasePlugin.Instance.ConfigCameraShakeIntensity.Value;
            CameraShakeStyle value = BasePlugin.Instance.ConfigCameraShakeStyle.Value;
            if (value == CameraShakeStyle.Smooth)
            {
                float f0 = math.sin(Time.time * lmd * math.PI / 4f);
                gameCamera.transform.rotation *= Quaternion.Euler(0f, 0f, f0 * sd);
            }
            else if (value == CameraShakeStyle.Beat)
            {
                float f0 = math.abs(Time.time % lmd);
                float f1 = (Time.time - f0) / lmd;
                float f2 = f1 % 2f;
                float e0;
                if (f2 == 0)
                {
                    e0 = math.sin((f0 / lmd) * math.PI / 2f + math.PI) + 1f;
                }
                else
                {
                    e0 = math.sin((f0 / lmd) * math.PI / 2f) - 1f;
                }
                gameCamera.transform.rotation *= Quaternion.Euler(0f, 0f, e0 * sd);
            }
            else if (value == CameraShakeStyle.Vibration)
            {
                gameCamera.transform.position += gameCamera.transform.up * (Random.Range(15f, -15f) / 100f * sd / 4f);
                gameCamera.transform.position += gameCamera.transform.right * (Random.Range(15f, -15f) / 100f * sd / 4f);
            }
        }
    }
}
