using BepInEx.Bootstrap;
using HarmonyLib;
using ItsBaldiTimeReworked.CompatsAndSupports;
using ItsBaldiTimeReworked.Patches;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.Reflection;
using NilLib;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

namespace ItsBaldiTimeReworked
{
    public static class Other
    {
        public static List<WeightedSoundObject> DefaultDeathSoundsWeighted = new List<WeightedSoundObject>();
        public static List<SoundObject> DefaultDeathSounds = new List<SoundObject>();
        public static Sprite MenuArrowLeft => AssetFinder.FindOfTypeWithName<Sprite>("MenuArrowSheet_2", true);
        public static Sprite MenuArrowLeftHighlight => AssetFinder.FindOfTypeWithName<Sprite>("MenuArrowSheet_0", true);
        public static Sprite MenuArrowRight => AssetFinder.FindOfTypeWithName<Sprite>("MenuArrowSheet_3", true);
        public static Sprite MenuArrowRightHighlight => AssetFinder.FindOfTypeWithName<Sprite>("MenuArrowSheet_1", true);

        public static AudioClip GetClipFromAssetManWithPacksCompats(string name)
        {
            SoundObject soundObject = BasePlugin.AssetMan.Get<SoundObject>(name);
            AudioClip audioClip = soundObject.soundClip;
            if (CLC("mtm101.rulerp.baldiplus.texturepacks"))
            {
                audioClip = TexturePacksCompats.GetSoundReplacementsAudioClip(soundObject);
            }
            return audioClip;
        }

        public static T ReflectionGetVariableAs<T>(this object obj, string name)
        {
            return (T)AccessTools.Field(obj.GetType(), name).GetValue(obj);
        }

        public static T ReflectionGetVariableAs<T>(this object obj, Type type, string name)
        {
            return (T)AccessTools.Field(type, name).GetValue(obj);
        }

        public static void ReflectionSetVariable(this object obj, Type type, string name, object value)
        {
            AccessTools.Field(type, name).SetValue(obj, value);
        }

        public static bool TryFind(this Transform transform0, string n, out Transform transform1)
        {
            bool success = false;
            transform1 = transform0.Find(n);
            if (transform1 != null)
            {
                success = true;
            }
            return success;
        }

        public static TextMeshProUGUI CopyAndCreate(this TextMeshProUGUI orginalText)
        {
            TextMeshProUGUI copyed = new GameObject(orginalText.name + "Copy").AddComponent<TextMeshProUGUI>();

            copyed.transform.localScale = orginalText.transform.localScale;
            copyed.transform.localPosition = orginalText.transform.localPosition;
            copyed.transform.localRotation = orginalText.transform.localRotation;

            copyed.rectTransform.sizeDelta = orginalText.rectTransform.sizeDelta;
            copyed.rectTransform.anchoredPosition3D = orginalText.rectTransform.anchoredPosition3D;
            copyed.rectTransform.anchorMax = orginalText.rectTransform.anchorMax;
            copyed.rectTransform.anchorMin = orginalText.rectTransform.anchorMin;
            copyed.rectTransform.pivot = orginalText.rectTransform.pivot;

            copyed.alignment = orginalText.alignment;
            copyed.alpha = orginalText.alpha;
            copyed.autoSizeTextContainer = orginalText.autoSizeTextContainer;
            copyed.characterSpacing = orginalText.characterSpacing;
            copyed.characterWidthAdjustment = orginalText.characterWidthAdjustment;
            copyed.color = orginalText.color;
            copyed.colorGradient = orginalText.colorGradient;
            copyed.colorGradientPreset = orginalText.colorGradientPreset;
            copyed.enableAutoSizing = orginalText.enableAutoSizing;
            copyed.enableCulling = orginalText.enableCulling;
            copyed.enableKerning = orginalText.enableKerning;
            copyed.enableVertexGradient = orginalText.enableVertexGradient;
            copyed.enableWordWrapping = orginalText.enableWordWrapping;
            copyed.extraPadding = orginalText.extraPadding;
            copyed.font = orginalText.font;
            copyed.fontSize = orginalText.fontSize;
            copyed.fontSizeMax = orginalText.fontSizeMax;
            copyed.fontSizeMin = orginalText.fontSizeMin;
            copyed.fontStyle = orginalText.fontStyle;
            copyed.fontWeight = orginalText.fontWeight;
            copyed.horizontalAlignment = orginalText.horizontalAlignment;
            copyed.horizontalMapping = orginalText.horizontalMapping;
            copyed.ignoreVisibility = orginalText.ignoreVisibility;
            copyed.text = orginalText.text;

            return copyed;
        }

        public static TextMeshProUGUI Copy(TextMeshProUGUI orginalText, TextMeshProUGUI toCopy)
        {
            toCopy.transform.localScale = orginalText.transform.localScale;
            toCopy.transform.localPosition = orginalText.transform.localPosition;
            toCopy.transform.localRotation = orginalText.transform.localRotation;

            toCopy.rectTransform.sizeDelta = orginalText.rectTransform.sizeDelta;
            toCopy.rectTransform.anchoredPosition3D = orginalText.rectTransform.anchoredPosition3D;
            toCopy.rectTransform.anchorMax = orginalText.rectTransform.anchorMax;
            toCopy.rectTransform.anchorMin = orginalText.rectTransform.anchorMin;
            toCopy.rectTransform.pivot = orginalText.rectTransform.pivot;

            toCopy.alignment = orginalText.alignment;
            toCopy.alpha = orginalText.alpha;
            toCopy.autoSizeTextContainer = orginalText.autoSizeTextContainer;
            toCopy.characterSpacing = orginalText.characterSpacing;
            toCopy.characterWidthAdjustment = orginalText.characterWidthAdjustment;
            toCopy.color = orginalText.color;
            toCopy.colorGradient = orginalText.colorGradient;
            toCopy.colorGradientPreset = orginalText.colorGradientPreset;
            toCopy.enableAutoSizing = orginalText.enableAutoSizing;
            toCopy.enableCulling = orginalText.enableCulling;
            toCopy.enableKerning = orginalText.enableKerning;
            toCopy.enableVertexGradient = orginalText.enableVertexGradient;
            toCopy.enableWordWrapping = orginalText.enableWordWrapping;
            toCopy.extraPadding = orginalText.extraPadding;
            toCopy.font = orginalText.font;
            toCopy.fontMaterial = orginalText.fontMaterial;
            toCopy.fontSize = orginalText.fontSize;
            toCopy.fontSizeMax = orginalText.fontSizeMax;
            toCopy.fontSizeMin = orginalText.fontSizeMin;
            toCopy.fontStyle = orginalText.fontStyle;
            toCopy.fontWeight = orginalText.fontWeight;
            toCopy.horizontalAlignment = orginalText.horizontalAlignment;
            toCopy.horizontalMapping = orginalText.horizontalMapping;
            toCopy.ignoreVisibility = orginalText.ignoreVisibility;
            toCopy.text = orginalText.text;

            return toCopy;
        }

        public static void ResetSodaMachine(this SodaMachine sodaMachine)
        {
            sodaMachine.ReflectionSetVariable("usesLeft", 1);
            if (SodaMachinePatches.SavedMaterials.ContainsKey(sodaMachine.name))
            {
                Material[] materials = new Material[2]
                {
                    sodaMachine.GetComponent<MeshRenderer>().materials[0],
                    SodaMachinePatches.SavedMaterials[sodaMachine.name]
                };

                MeshRenderer? meshRenderer = sodaMachine.ReflectionGetVariable("meshRenderer") as MeshRenderer;
                if (meshRenderer != null)
                {
                    meshRenderer.sharedMaterials = materials;
                    sodaMachine.GetComponent<MeshRenderer>().sharedMaterials = materials;
                    sodaMachine.GetComponent<MeshRenderer>().materials = materials;
                }
            }
        }

        public static bool TryGetNPC<T>(this EnvironmentController ec, out T? c) where T : NPC
        {
            c = null;
            foreach (NPC npc in ec.Npcs)
            {
                if (npc.TryGetComponent(out T component))
                {
                    c = component;
                    return true;
                }
            }
            return false;
        }

        public static T[] GetNPCs<T>(this EnvironmentController ec) where T : NPC
        {
            var get = new List<T>();
            foreach (var i in ec.Npcs)
            {
                if (i.TryGetComponent(out T component))
                {
                    get.Add(component);
                }
            }
            return get.ToArray();
        }

        public static bool AnykeyDown()
        {
            return Input.anyKeyDown || Singleton<InputManager>.Instance.GetDigitalInput("MouseSubmit", onDown: true) || Singleton<InputManager>.Instance.GetDigitalInput("Pause", onDown: true) || Singleton<InputManager>.Instance.AnyButton(onDown: true);
        }

        public static SoundObject GetRandomDeathSound()
        {
            if (DefaultDeathSounds.Count <= 0)
            {
                SoundObject soundObject = AssetFinder.FindOfTypeWithName<SoundObject>("Lose_Buzz", true);
                DefaultDeathSounds.Add(soundObject);
                soundObject = AssetFinder.FindOfTypeWithName<SoundObject>("Lose_Corruption", true);
                DefaultDeathSounds.Add(soundObject);
                soundObject = AssetFinder.FindOfTypeWithName<SoundObject>("Lose_Corruption2", true);
                DefaultDeathSounds.Add(soundObject);
                soundObject = AssetFinder.FindOfTypeWithName<SoundObject>("Lose_Creepy", true);
                DefaultDeathSounds.Add(soundObject);
                soundObject = AssetFinder.FindOfTypeWithName<SoundObject>("Lose_GlassBoom", true);
                DefaultDeathSounds.Add(soundObject);
                soundObject = AssetFinder.FindOfTypeWithName<SoundObject>("Lose_NO", true);
                DefaultDeathSounds.Add(soundObject);
                soundObject = AssetFinder.FindOfTypeWithName<SoundObject>("Lose_What", true);
                DefaultDeathSounds.Add(soundObject);
            }
            int i = Random.Range(0, DefaultDeathSounds.Count - 1);
            return DefaultDeathSounds[i];
        }

        public static void NpcKillPlayer(NPC npc)
        {
            if (DefaultDeathSoundsWeighted.Count <= 0)
            {
                SoundObject soundObject = AssetFinder.FindOfTypeWithName<SoundObject>("Lose_Buzz", true);
                DefaultDeathSoundsWeighted.Add(new WeightedSoundObject { selection = soundObject, weight = 100 });

                soundObject = AssetFinder.FindOfTypeWithName<SoundObject>("Lose_Corruption", true);
                DefaultDeathSoundsWeighted.Add(new WeightedSoundObject { selection = soundObject, weight = 100 });

                soundObject = AssetFinder.FindOfTypeWithName<SoundObject>("Lose_Corruption2", true);
                DefaultDeathSoundsWeighted.Add(new WeightedSoundObject { selection = soundObject, weight = 100 });

                soundObject = AssetFinder.FindOfTypeWithName<SoundObject>("Lose_Creepy", true);
                DefaultDeathSoundsWeighted.Add(new WeightedSoundObject { selection = soundObject, weight = 100 });

                soundObject = AssetFinder.FindOfTypeWithName<SoundObject>("Lose_GlassBoom", true);
                DefaultDeathSoundsWeighted.Add(new WeightedSoundObject { selection = soundObject, weight = 100 });

                soundObject = AssetFinder.FindOfTypeWithName<SoundObject>("Lose_NO", true);
                DefaultDeathSoundsWeighted.Add(new WeightedSoundObject { selection = soundObject, weight = 100 });

                soundObject = AssetFinder.FindOfTypeWithName<SoundObject>("Lose_What", true);
                DefaultDeathSoundsWeighted.Add(new WeightedSoundObject { selection = soundObject, weight = 100 });
            }

            UsefulHelpers.KillPlayer(npc, DefaultDeathSoundsWeighted.ToArray());
        }

        public static string GLT(string key)
        {
            return Singleton<LocalizationManager>.Instance.GetLocalizedText(key);
        }

        public static bool IsReady()
        {
            string ver = Application.version;
            if (ver.StartsWith("0.14.") && int.TryParse(ver[5..], out int i))
            {
                if (i >= 4)
                {
                    return IsReady0145();
                }
            }
            return true;
        }
        private static bool IsReady0145()
        {
            return Singleton<BaseGameManager>.Instance.GameReady;
        }

        public static bool TryGet<T>(this AssetManager assetMan, string key, out T item)
        {
            item = assetMan.Get<T>(key);
            if (item == null)
            {
                return false;
            }
            return true;
        }

        public static StandardMenuButton CreateBlankButton(Transform parent, string name)
        {
            StandardMenuButton standardMenuButton = new GameObject(name) { tag = "Button", layer = LayerMask.NameToLayer("UI") }.AddComponent<StandardMenuButton>();
            standardMenuButton.transform.SetParent(parent);
            standardMenuButton.transform.localScale = Vector3.one;
            standardMenuButton.OnRelease = new UnityEvent();
            standardMenuButton.OnHighlight = new UnityEvent();
            standardMenuButton.OffHighlight = new UnityEvent();
            standardMenuButton.OnPress = new UnityEvent();
            return standardMenuButton;
        }

        public static IEnumerator StartRandomEvent(RandomEvent randomEvent)
        {
            if (randomEvent == null || Singleton<BaseGameManager>.Instance == null || Singleton<CoreGameManager>.Instance == null)
            {
                yield break;
            }
            Singleton<CoreGameManager>.Instance.GetHud(0).BaldiTv.AnnounceEvent(randomEvent.EventIntro);
            if (randomEvent.EventJingleOverride != null)
            {
                Singleton<CoreGameManager>.Instance.audMan.PlaySingle(randomEvent.EventJingleOverride);
            }
            else if (randomEvent.GetType() == typeof(TimeOut))
            {
                Singleton<CoreGameManager>.Instance.audMan.PlaySingle(AssetFinder.FindOfTypeWithName<SoundObject>("TimeLimitBell", true));
            }
            else
            {
                SoundObject audEventNotification = Singleton<BaseGameManager>.Instance.Ec.ReflectionGetVariable("audEventNotification") as SoundObject;
                if (audEventNotification != null)
                {
                    Singleton<CoreGameManager>.Instance.audMan.PlaySingle(audEventNotification);
                }
            }
            float timer = 3f;
            while (timer > 0f)
            {
                timer -= Time.deltaTime * Singleton<BaseGameManager>.Instance.Ec.EnvironmentTimeScale;
                yield return null;
            }
            randomEvent.Begin();
            yield break;
        }

        public static bool CLC(string i)
        {
            return Chainloader.PluginInfos.ContainsKey(i);
        }

        //For BT GamePlay -----------------------------------------------------

        public static List<string> DenyBTNameKey = new List<string>()
        {
            "Mode_Pitstop",
            "Mode_Endless",
            "Mode_Tutorial",
            //"Mode_Challenge"
        };
        public static List<string> DenyBTName = new List<string>()
        {
            "NullPlusFinaleManager",
            "ClassesGameManager",
            "PitstopGameManager",
            "ZonePitStopManager"
        };
        public static bool ShouldBT(BaseGameManager manager, bool noPitStop = true)
        {
            foreach (string text in DenyBTName)
            {
                if (manager.name.Contains(text))
                {
                    return false;
                }
            }
            return (!manager.InPitstop() || !noPitStop) && !DenyBTNameKey.Contains(manager.managerNameKey) && Singleton<CoreGameManager>.Instance.sceneObject.levelTitle != "YAY";
        }

        public static List<string> DenyBTSpawnNpcsNameKey = new List<string>()
        {
            "Mode_Challenge"
        };
        public static List<string> DenyBTSpawnNpcsName = new List<string>()
        {
            "KaizoBaldiGameManager",
            "NullPlusManager",
            "ClassesGameManager"
        };
        public static bool ShouldBTSpawnNpcs(BaseGameManager manager)
        {
            foreach (string text in DenyBTSpawnNpcsName)
            {
                if (manager.name.Contains(text))
                {
                    return false;
                }
            }
            return !DenyBTSpawnNpcsNameKey.Contains(manager.managerNameKey);
        }

        public static List<string> DenyBTPlayMusUUID = new List<string>()
        {
            "?"
        };
        public static List<string> DenyBTPlayMusNameKey = new List<string>()
        {
            "?"
        };
        public static List<string> DenyBTPlayMusName = new List<string>()
        {
            "KaizoBaldiGameManager",
            "ClassesGameManager",
            "MainInfiniteGameManager"
        };
        public static bool ShouldBTPlayMus(BaseGameManager manager)
        {
            foreach (string text in DenyBTPlayMusUUID)
            {
                if (CLC(text))
                {
                    return false;
                }
            }
            foreach (string text in DenyBTPlayMusName)
            {
                if (manager.name.Contains(text))
                {
                    return false;
                }
            }
            return !DenyBTPlayMusNameKey.Contains(manager.managerNameKey);
        }

        public static List<string> DenyBTDespawnHappyBaldiUUID = new List<string>()
        {
            "confusedseagull.baldiplus.principalsday",
            "temp.bbp.baldisbadday"
        };
        public static List<string> DenyBTDespawnHappyBaldiNameKey = new List<string>()
        {
            "?"
        };
        public static List<string> DenyBTDespawnHappyBaldiName = new List<string>()
        {
            "ClassesGameManager"
        };
        public static bool ShouldBTDespawnHappyBaldi(BaseGameManager manager)
        {
            foreach (string text in DenyBTDespawnHappyBaldiUUID)
            {
                if (CLC(text))
                {
                    return false;
                }
            }
            foreach (string text in DenyBTDespawnHappyBaldiName)
            {
                if (manager.name.Contains(text))
                {
                    return false;
                }
            }
            return !DenyBTDespawnHappyBaldiNameKey.Contains(manager.managerNameKey);
        }

        public static List<string> DenyBTShowTitleCardUUID = new List<string>()
        {
            "?"
        };
        public static List<string> DenyBTShowTitleCardNameKey = new List<string>()
        {
            "?"
        };
        public static List<string> DenyBTShowTitleCardName = new List<string>()
        {
            "MainInfiniteGameManager"
        };
        public static bool ShouldBTShowTitleCard(BaseGameManager manager)
        {
            foreach (string text in DenyBTShowTitleCardUUID)
            {
                if (CLC(text))
                {
                    return false;
                }
            }
            foreach (string text in DenyBTShowTitleCardName)
            {
                if (manager.name.Contains(text))
                {
                    return false;
                }
            }
            return !DenyBTShowTitleCardNameKey.Contains(manager.managerNameKey);
        }
    }
}
