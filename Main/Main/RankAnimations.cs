using ItsBaldiTimeReworked.CompatsAndSupports;
using ItsBaldiTimeReworked.Effects;
using MTM101BaldAPI.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ItsBaldiTimeReworked.Main
{
    public class RankAnimations
    {
        public static IEnumerator Rank(CoreGameManager coreGameManager, BaseGameManager baseGameManager)
        {
            if (BaldiTimeManager.Instance == null)
            {
                baseGameManager.LoadNextLevel();
                yield break;
            }

            float realTime = baseGameManager.realTime;

            BaldiTimeActions.StopAllMusOnce(true);
            coreGameManager.GetCamera(0).SetControllable(false);
            coreGameManager.GetPlayer(0).plm.Entity.SetFrozen(true);
            coreGameManager.disablePause = true;
            baseGameManager.Ec.PauseEnvironment(true);
            AudioManager audMan = coreGameManager.audMan;
            AudioManager musicMan = coreGameManager.musicMan;

            if (Other.CLC("skid.librarylib"))
            {
                if (BaldiTimeManager.Instance.rank == "D")
                {
                    LibrarylibAchievementsSupport.RewardAchievement("DRank");
                }
                else if (Singleton<CoreGameManager>.Instance.sceneObject.levelTitle != "F1")
                {
                    if (BaldiTimeManager.Instance.rank == "S")
                    {
                        LibrarylibAchievementsSupport.RewardAchievement("SRank");
                    }
                    else if (BaldiTimeManager.Instance.rank == "P")
                    {
                        LibrarylibAchievementsSupport.RewardAchievement("PRank");
                    }
                    else if (BaldiTimeManager.Instance.rank == "L")
                    {
                        LibrarylibAchievementsSupport.RewardAchievement("LRank");
                    }
                }

                for (int i = 1; i <= 6; i++)
                {
                    if (BaldiTimeManager.Instance.lap >= i)
                    {
                        LibrarylibAchievementsSupport.RewardAchievement("Lap" + i.ToString());
                    }
                }

                if (Singleton<CoreGameManager>.Instance.sceneObject.levelTitle != "F1" && Singleton<CoreGameManager>.Instance.sceneObject.levelTitle != "F2")
                {
                    if (Other.CLC("il.modded.raldi.items") && (Other.CLC("il.modded.mrbeast") || Other.CLC("il.modded.polishcow") || Other.CLC("il.modded.present")))
                    {
                        LibrarylibAchievementsSupport.RewardAchievement("CrackTower");
                    }
                    if (Other.CLC("pixelguy.pixelmodding.baldiplus.bbextracontent"))
                    {
                        LibrarylibAchievementsSupport.RewardAchievement("OtherTower");
                    }
                    if (Other.CLC("skid.newhires"))
                    {
                        LibrarylibAchievementsSupport.RewardAchievement("HiresTower");
                    }
                    if (Other.CLC("charissa.rmscastinplus") || Other.CLC("char.rmscastinplus"))
                    {
                        LibrarylibAchievementsSupport.RewardAchievement("MusicTower");
                    }
                    if (Other.CLC("com.milk.item"))
                    {
                        LibrarylibAchievementsSupport.RewardAchievement("MilkTower");
                    }
                }
            }

            Canvas RankCanvas = UIHelpers.CreateBlankUIScreen("Rank", true, true);
            RankCanvas.planeDistance = 0.31f;
            RankCanvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
            RankCanvas.gameObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1280f, 720f);

            GameObject Background_Obj = new GameObject("Background");
            Background_Obj.transform.SetParent(RankCanvas.transform, false);
            RawImage Background = Background_Obj.AddComponent<RawImage>();
            Background.color = new Color(1f, 1f, 1f, 0f);
            Background.rectTransform.anchoredPosition3D = Vector3.zero;
            Background.rectTransform.sizeDelta = new Vector2(1280f, 720f);

            float timer = 0f;
            while (timer < 0.5f)
            {
                if (coreGameManager == null)
                {
                    yield break;
                }
                Background.color = new Color(1f, 1f, 1f, timer * 2f);
                timer += Time.unscaledDeltaTime;
                yield return null;
            }
            Background.color = new Color(1f, 1f, 1f, 1f);

            GameObject Student_Obj = new GameObject("Student");
            Student_Obj.transform.SetParent(RankCanvas.transform, false);
            Image Student = Student_Obj.AddComponent<Image>();
            Student.rectTransform.anchoredPosition3D = Vector3.zero;
            Student.rectTransform.localScale = Vector3.one;
            Student.rectTransform.sizeDelta = new Vector2(1280f, 720f);
            Student.color = new Color(1f, 1f, 1f, 0f);
            Student.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_RankAnime_Student_0");

            GameObject Rank_Obj = new GameObject("Rank");
            Rank_Obj.transform.SetParent(RankCanvas.transform, false);
            Image Rank = Rank_Obj.AddComponent<Image>();
            Rank.rectTransform.anchoredPosition3D = Vector3.zero;
            Rank.rectTransform.localScale = Vector3.one;
            Rank.rectTransform.sizeDelta = new Vector2(1280f, 720f);
            Rank.color = new Color(1f, 1f, 1f, 1f);
            Rank.sprite = BasePlugin.AssetMan.Get<Sprite>($"BT_RankAnime_Rank_{BaldiTimeManager.Instance.rank}");
            if (Rank.sprite == null)
            {
                BasePlugin.LogStatic($"No \"BT_RankAnime_Rank_{BaldiTimeManager.Instance.rank}\" ?", 1);
            }
            Student.transform.SetAsLastSibling();
            Rank_Obj.SetActive(false);

            GameObject Flash_Obj = new GameObject("Flash");
            Flash_Obj.transform.SetParent(RankCanvas.transform, false);
            RawImage Flash = Flash_Obj.AddComponent<RawImage>();
            Flash.color = new Color(0f, 0f, 0f, 0f);
            Flash.rectTransform.anchoredPosition3D = Vector3.zero;
            Flash.rectTransform.anchorMin = new Vector2(0f, 0f);
            Flash.rectTransform.anchorMax = new Vector2(1f, 1f);
            Flash_Obj.SetActive(false);

            musicMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>($"BT_Rank_{BaldiTimeManager.Instance.rank}"));

            if (BaldiTimeManager.Instance.pizzaTimer <= 0f && BaldiTimeManager.Instance.itsBaldiTime)
            {
                GameObject BaldiFace_Obj = new GameObject("BaldiFace");
                BaldiFace_Obj.transform.SetParent(RankCanvas.transform, false);
                Image BaldiFace = BaldiFace_Obj.AddComponent<Image>();
                BaldiFace.rectTransform.anchoredPosition3D = Vector3.zero;
                BaldiFace.rectTransform.localScale = Vector3.one;
                BaldiFace.rectTransform.sizeDelta = new Vector2(16f, 16f);
                BaldiFace.rectTransform.anchorMax = new Vector2(1f, 1f);
                BaldiFace.rectTransform.anchorMin = new Vector2(0f, 0f);
                BaldiFace.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_RankAnime_BaldiFace");

                IEnumerator enumerator(Image image)
                {
                    audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_Explosion"));
                    float t = 0f;
                    while (t < 1f)
                    {
                        float edit = (1f - t) * 10f;
                        image.rectTransform.anchoredPosition = new Vector2(Random.Range(-edit, edit), Random.Range(-edit, edit));
                        t += Time.unscaledDeltaTime;
                        yield return null;
                    }
                    image.rectTransform.anchoredPosition = Vector2.one;

                    yield return new WaitForSecondsRealtime(0.5f);

                    t = 0f;
                    while (t < 1f)
                    {
                        image.rectTransform.anchorMax = new Vector2(1f, 1f);
                        image.rectTransform.anchorMin = new Vector2(0f, 0f);
                        image.rectTransform.anchorMax += new Vector2(0f, -1f) * t;
                        image.rectTransform.anchorMin += new Vector2(0f, -1f) * t;
                        t += Time.unscaledDeltaTime;
                        yield return null;
                    }
                    Object.Destroy(image.gameObject);

                    yield break;
                }

                BaldiFace.StartCoroutine(enumerator(BaldiFace));
            }


            timer = 0f;
            while (timer < 0.5f)
            {
                if (coreGameManager == null)
                {
                    yield break;
                }
                Student.color = new Color(1f, 1f, 1f, timer * 2f);
                timer += Time.unscaledDeltaTime;
                yield return null;
            }
            Student.color = new Color(1f, 1f, 1f, 1f);

            List<string> noGoodRanks = new List<string>()
            {
                "D", "C", "B", "A", "S"
            };

            yield return new WaitForSecondsRealtime(2f);
            if (noGoodRanks.Contains(BaldiTimeManager.Instance.rank))
            {
                yield return new WaitForSecondsRealtime(1f);
            }

            if (noGoodRanks.Contains(BaldiTimeManager.Instance.rank))
            {
                timer = 0f;
                while (timer < 0.25f)
                {
                    if (coreGameManager == null)
                    {
                        yield break;
                    }
                    for (int i = 4; i >= 0; i--)
                    {
                        if (timer > 0.05f * i)
                        {
                            Student.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_RankAnime_Student_" + (i + 1).ToString());
                            break;
                        }
                    }
                    timer += Time.unscaledDeltaTime;
                    yield return null;
                }

                Student.sprite = BasePlugin.AssetMan.Get<Sprite>($"BT_RankAnime_Student_{BaldiTimeManager.Instance.rank}");
                Rank_Obj.SetActive(true);

                yield return new WaitForSecondsRealtime(5.5f);
            }
            else
            {
                Flash.transform.SetAsFirstSibling();
                Flash.color = Color.white;
                Flash_Obj.SetActive(true);
                Rank.transform.SetAsFirstSibling();
                Rank_Obj.SetActive(true);
                Background_Obj.transform.SetAsFirstSibling();

                timer = 0f;
                while (timer < 0.5f)
                {
                    if (coreGameManager == null)
                    {
                        yield break;
                    }
                    Student.rectTransform.anchoredPosition3D = new Vector3(0f + timer * 960f * 2f, 0f, 0f);
                    timer += Time.unscaledDeltaTime;
                    yield return null;
                }

                Student.sprite = BasePlugin.AssetMan.Get<Sprite>($"BT_RankAnime_Student_{BaldiTimeManager.Instance.rank}_0") ?? BasePlugin.AssetMan.Get<Sprite>("BT_RankAnime_Student_P_0");

                timer = 0f;
                while (timer < 1f)
                {
                    if (coreGameManager == null)
                    {
                        yield break;
                    }
                    Student.rectTransform.anchoredPosition3D = new Vector3(960f - timer * 960f * 2f, 0f, 0f);
                    timer += Time.unscaledDeltaTime;
                    yield return null;
                }

                Student.sprite = BasePlugin.AssetMan.Get<Sprite>($"BT_RankAnime_Student_{BaldiTimeManager.Instance.rank}_1") ?? BasePlugin.AssetMan.Get<Sprite>("BT_RankAnime_Student_P_1");

                timer = 0f;
                while (timer < 0.5f)
                {
                    if (coreGameManager == null)
                    {
                        yield break;
                    }
                    Student.rectTransform.anchoredPosition3D = new Vector3(-960f + timer * 960f * 2f, 0f, 0f);
                    timer += Time.unscaledDeltaTime;
                    yield return null;
                }
                Student.rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);

                Rank.sprite = BasePlugin.AssetMan.Get<Sprite>($"BT_RankAnime_Rank_{BaldiTimeManager.Instance.rank}");
                timer = 0f;
                while (timer < 0.5f)
                {
                    if (coreGameManager == null)
                    {
                        yield break;
                    }
                    Flash.color = new Color(1f, 1f, 1f, 1f - timer * 2f);
                    timer += Time.unscaledDeltaTime;
                    yield return null;
                }
                Flash_Obj.SetActive(false);

                yield return new WaitForSecondsRealtime(4.25f);
            }

            Rank.sprite = BasePlugin.AssetMan.Get<Sprite>($"BT_RankAnime_Rank_{BaldiTimeManager.Instance.rank}_Brown");
            Student.sprite = BasePlugin.AssetMan.Get<Sprite>($"BT_RankAnime_Student_{BaldiTimeManager.Instance.rank}_Brown");

            yield return new WaitForSecondsRealtime(4f);

            float totalPoints = BaldiTimeManager.Instance.points + BaldiTimeManager.Instance.comboPoints;

            var ResultText = new GameObject("ResultText").AddComponent<TextMeshProUGUI>();
            ResultText.transform.SetParent(RankCanvas.transform);
            ResultText.transform.localScale = Vector2.one;
            ResultText.rectTransform.anchoredPosition3D = Vector3.zero;
            ResultText.rectTransform.sizeDelta = new Vector2(1040f, 640f);
            ResultText.color = Color.white;
            ResultText.alignment = TextAlignmentOptions.TopLeft;
            ResultText.fontSize = 48f;
            ResultText.font = BaldiFonts.ComicSans24.FontAsset();
            ResultText.text = "";

            var PressAnyKeyToContinueText = new GameObject("PressAnyKeyToContinueText").AddComponent<TextMeshProUGUI>();
            PressAnyKeyToContinueText.transform.SetParent(RankCanvas.transform);
            PressAnyKeyToContinueText.transform.localScale = Vector2.one;
            PressAnyKeyToContinueText.rectTransform.anchoredPosition3D = Vector3.zero;
            PressAnyKeyToContinueText.rectTransform.sizeDelta = new Vector2(1040f, 640f);
            PressAnyKeyToContinueText.color = Color.white;
            PressAnyKeyToContinueText.alignment = TextAlignmentOptions.BottomRight;
            PressAnyKeyToContinueText.fontSize = 48f;
            PressAnyKeyToContinueText.font = BaldiFonts.ComicSans24.FontAsset();
            PressAnyKeyToContinueText.text = "Press Any Key To Continue.";

            TextOutline.CreateOutline(ResultText, Color.black, Color.white);
            TextOutline.CreateOutline(PressAnyKeyToContinueText, Color.black, Color.white);

            PressAnyKeyToContinueText.gameObject.SetActive(false);

            IEnumerator ShowMore(string text)
            {
                ResultText.text += text;
                Singleton<MusicManager>.Instance.PlaySoundEffect(BasePlugin.AssetMan.Get<SoundObject>("BT_sfx_killingblow"));
                var timer = 0.5f;
                while (timer > 0f)
                {
                    var random = new float[2] {Random.Range(-4f, 4f), Random.Range(-4f, 4f)};
                    var pos = new Vector3(random[0] * timer * 2f, random[1] * timer * 2f, 0f);
                    Rank.rectTransform.anchoredPosition3D = pos;
                    Student.rectTransform.anchoredPosition3D = pos;
                    ResultText.rectTransform.anchoredPosition3D = pos;
                    timer -= Time.unscaledDeltaTime;
                    yield return null;
                }
                Rank.rectTransform.anchoredPosition3D = Vector3.zero;
                Student.rectTransform.anchoredPosition3D = Vector3.zero;
                ResultText.rectTransform.anchoredPosition3D = Vector3.zero;
                yield return new WaitForSecondsRealtime(0.5f);
                yield break;
            }

            yield return ShowMore($"HIGHSCORE: {totalPoints}");
            yield return ShowMore($"\nFOUND NOTEBOOKS: {baseGameManager.FoundNotebooks}");
            yield return ShowMore($"\nRANK: {BaldiTimeManager.Instance.rank}");
            yield return ShowMore($"\nLAP: {BaldiTimeManager.Instance.lap}");
            string m = Mathf.Floor(realTime / 60f).ToString();
            string n = (realTime % 60f).ToString("00");
            string getText = $"{m}:{n}";
            yield return ShowMore($"\nTIME: {getText}");
            float highestCombo = BaldiTimeManager.Instance.highestCombo;
            if (highestCombo == 0 && BaldiTimeManager.Instance.comboKeep)
            {
                highestCombo = BaldiTimeManager.Instance.combo;
            }
            yield return ShowMore($"\nHIGHEST COMBO: {highestCombo}");

            timer = 0f;
            PressAnyKeyToContinueText.gameObject.SetActive(true);
            while (timer < 1f)
            {
                PressAnyKeyToContinueText.rectTransform.anchoredPosition3D = new Vector3(0f, -720f + 720f * Mathf.Sin(timer / 2f * Mathf.PI));
                timer += Time.unscaledDeltaTime;
                yield return null;
            }
            PressAnyKeyToContinueText.rectTransform.anchoredPosition3D = Vector3.zero;

            yield return new WaitUntil(() => !Other.AnykeyDown());
            yield return new WaitUntil(() => Other.AnykeyDown());

            Flash.transform.SetAsLastSibling();
            timer = 0f;
            while (timer < 1f)
            {
                if (coreGameManager == null)
                {
                    yield break;
                }
                Flash.color = new Color(0f, 0f, 0f, timer);
                Flash_Obj.SetActive(true);
                timer += Time.unscaledDeltaTime;
                yield return null;
            }
            Flash.color = new Color(0f, 0f, 0f, 1f);

            Object.Destroy(Student_Obj);
            Object.Destroy(Background_Obj);
            Object.Destroy(Rank_Obj);
            Object.Destroy(ResultText.gameObject);
            Object.Destroy(PressAnyKeyToContinueText.gameObject);

            baseGameManager.LoadNextLevel();

            timer = 0f;
            while (timer < 1f)
            {
                Flash.color = new Color(0f, 0f, 0f, 1f - timer);
                timer += Time.unscaledDeltaTime;
                yield return null;
            }
            Flash.color = new Color(0f, 0f, 0f, 0f);

            Object.Destroy(RankCanvas.gameObject);

            yield break;
        }
    }
}
