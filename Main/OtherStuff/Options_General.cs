using MTM101BaldAPI.OptionsAPI;
using TMPro;
using UnityEngine;
using MTM101BaldAPI.UI;

namespace ItsBaldiTimeReworked.OtherStuff
{
    internal class Options_General : CustomOptionsCategory
    {
        public static Options_General? Instance { get; internal set; }
        public AdjustmentBars? MusicVolumeBar;
        public TextMeshProUGUI? MusicVolumeBarText;
        public StandardMenuButton? CameraStyle;
        public MenuToggle?
            ToggleBaldiFaceAfterImage,
            ToggleMoreBBIGStyleHud;

        public void Awake()
        {
            Instance = this;
        }

        public override void Build()
        {
            MusicVolumeBar = CreateBars(
                ChangeMusicVolume,
                "MusicVolumeBar",
                new Vector3(20f, 40f, 0f),
                10);
            AddTooltip(MusicVolumeBar, Other.GLT("Tip_MusicVolumeBar"));

            MusicVolumeBarText = CreateText(
                "MusicVolumeBarText",
                Other.GLT("Opt_MusicVolume"),
                new Vector3(-60f, 40f, 0f),
                BaldiFonts.ComicSans24,
                TextAlignmentOptions.Right,
                new Vector2(100f, 360f),
                Color.black);

            CameraStyle = CreateTextButton(
                ChangeCameraStyle,
                "CameraStyleBut",
                GetCameraStyle(),
                new Vector3(16f, 0f, 0f),
                BaldiFonts.ComicSans24,
                TextAlignmentOptions.Right,
                new Vector2(300f, 28f),
                Color.black);
            AddTooltip(CameraStyle, Other.GLT("Tip_CameraStyle"));

            ToggleBaldiFaceAfterImage = CreateToggle(
                "ToggleBaldiFaceAfterImage",
                Other.GLT("Opt_BaldiFaceEffects"),
                BasePlugin.Instance.ConfigBaldiFaceAfterImage.Value,
                new Vector3(130f, -40f, 0f),
                360f);
            AddTooltip(ToggleBaldiFaceAfterImage, Other.GLT("Tip_BaldiFaceEffects"));

            ToggleMoreBBIGStyleHud = CreateToggle(
                "ToggleBaldiFaceAfterImage",
                Other.GLT("Opt_MoreBBIGStyleHud"),
                BasePlugin.Instance.ConfigMoreBBIGStyleHud.Value,
                new Vector3(130f, -80f, 0f),
                360f);
            AddTooltip(ToggleMoreBBIGStyleHud, Other.GLT("Tip_MoreBBIGStyleHud"));

            Reflesh();
        }

        public void Update()
        {
            if (BasePlugin.Instance?.ConfigBaldiFaceAfterImage != null && ToggleBaldiFaceAfterImage != null)
            {
                BasePlugin.Instance.ConfigBaldiFaceAfterImage.Value = ToggleBaldiFaceAfterImage.Value;
            }
            if (BasePlugin.Instance?.ConfigMoreBBIGStyleHud != null && ToggleMoreBBIGStyleHud != null)
            {
                BasePlugin.Instance.ConfigMoreBBIGStyleHud.Value = ToggleMoreBBIGStyleHud.Value;
            }
        }

        public void ChangeMusicVolume()
        {
            BasePlugin.Instance.ConfigMusicVolume.Value = MusicVolumeBar.GetRaw();
        }

        public void ChangeCameraStyle()
        {
            if ((int)BasePlugin.Instance.ConfigCameraShakeStyle.Value < 3)
            {
                BasePlugin.Instance.ConfigCameraShakeStyle.Value = (CameraShakeStyle)((int)BasePlugin.Instance.ConfigCameraShakeStyle.Value + 1);
            }
            else
            {
                BasePlugin.Instance.ConfigCameraShakeStyle.Value = CameraShakeStyle.Disabled;
            }
            CameraStyle.text.text = GetCameraStyle();
        }

        public string GetCameraStyle()
        {
            string text = Other.GLT("But_CameraStyle_" + (int)BasePlugin.Instance.ConfigCameraShakeStyle.Value);
            return text;
        }

        public void Reflesh()
        {
            MusicVolumeBar.Adjust(BasePlugin.Instance.ConfigMusicVolume.Value);
        }
    }
}
