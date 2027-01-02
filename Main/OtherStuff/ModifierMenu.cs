using BepInEx.Configuration;
using ItsBaldiTimeReworked.Effects;
using ModdedModesAPI.ModesAPI;
using MTM101BaldAPI;
using MTM101BaldAPI.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ItsBaldiTimeReworked.OtherStuff
{
    public class ModifierMenu : MonoBehaviour
    {
        public static ModifierMenu? Instance { get; internal set; }

        public ModeObject? modeObject;
        public AudioSource? MusPlayer;
        public StandardMenuButton[] ModifierButtons = new StandardMenuButton[0];
        public TextMeshProUGUI? DescText;

        internal void Awake()
        {
            Instance = this;
        }

        internal void Initialize()
        {
            MusPlayer = gameObject.AddComponent<AudioSource>();
            MusPlayer.playOnAwake = false;
            MusPlayer.loop = true;

            var BG = transform.Find("BG").GetComponent<Image>();
            BG.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ModifierMenu_BG");

            ModifierButtons = new StandardMenuButton[10];

            for (int i = 0; i < 10; i++)
            {
                var image = new GameObject().AddComponent<Image>();
                image.transform.SetParent(transform);
                image.transform.localScale = Vector3.one;
                image.rectTransform.anchoredPosition3D = new Vector3(-176f + i % 5 * 88f, 106f + (i < 5 ? 0 : 1) * -88f, 0f);
                image.rectTransform.sizeDelta = Vector2.one * 64f;
                image.sprite = BasePlugin.AssetMan.Get<Sprite>("BT_ModifierButtons_Sheet_22");
                image.color = new Color(0.5f, 0.5f, 0.5f, 1f);
                var button = image.gameObject.ConvertToButton<StandardMenuButton>();
                button.transform.SetAsFirstSibling();
                ModifierButtons[i] = button;
            }

            void HA(StandardMenuButton button, int off, string desc, ConfigEntry<bool>? config)
            {
                button.eventOnHigh = true;
                button.OnHighlight.AddListener(delegate {
                    button.image.color = Color.white;
                    if (DescText != null)
                    {
                        DescText.text = Other.GLT(desc);
                    }
                });
                button.OffHighlight.AddListener(delegate {
                    button.image.color = new Color(0.5f, 0.5f, 0.5f, 1f);
                    if (DescText != null)
                    {
                        DescText.text = Other.GLT("Desc_BT_Modifiers_Nothing");
                    }
                });
                button.OnPress.AddListener(delegate {
                    if (config != null)
                    {
                        config.Value = !config.Value;
                        if (config.Value)
                        {
                            button.image.sprite = BasePlugin.AssetMan.Get<Sprite>($"BT_ModifierButtons_Sheet_{off + 1}");
                        }
                        else
                        {
                            button.image.sprite = BasePlugin.AssetMan.Get<Sprite>($"BT_ModifierButtons_Sheet_{off}");
                        }
                    }
                });
                if (config != null)
                {
                    if (config.Value)
                    {
                        button.image.sprite = BasePlugin.AssetMan.Get<Sprite>($"BT_ModifierButtons_Sheet_{off + 1}");
                    }
                    else
                    {
                        button.image.sprite = BasePlugin.AssetMan.Get<Sprite>($"BT_ModifierButtons_Sheet_{off}");
                    }
                }
            }

            HA(ModifierButtons[0], 0, "Desc_BT_Modifiers_AlwaysWarTimer", BasePlugin.Instance?.ConfigAlwaysWarTimer);
            HA(ModifierButtons[1], 2, "Desc_BT_Modifiers_BaldiFaceInLap3", BasePlugin.Instance?.ConfigBaldiFaceInLap3);

            DescText = new GameObject("DescText").AddComponent<TextMeshProUGUI>();
            DescText.transform.SetParent(transform);
            DescText.transform.SetAsFirstSibling();
            DescText.transform.localScale = Vector3.one;
            DescText.rectTransform.sizeDelta = new Vector2(480f, 360f);
            DescText.rectTransform.anchoredPosition3D = new Vector3(0f, -100f, 0f);
            DescText.alignment = TextAlignmentOptions.Center;
            DescText.color = Color.white;
            DescText.fontSize = 24;
            DescText.text = Other.GLT("Desc_BT_Modifiers_Nothing");
            TextOutline.CreateOutline(DescText, Color.black, Color.white);

            BG.transform.SetAsFirstSibling();
        }

        internal void Update()
        {
            if (MusPlayer == null)
            {
                MusPlayer = gameObject.GetOrAddComponent<AudioSource>();
                MusPlayer.playOnAwake = false;
                MusPlayer.loop = true;
            }
            if (!MusPlayer.isPlaying)
            {
                Singleton<MusicManager>.Instance.StopMidi();
                MusPlayer.clip = Other.GetClipFromAssetManWithPacksCompats("BT_MoveItBoy");
                MusPlayer.Play();
            }
        }
    }
}
