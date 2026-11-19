using BaldiTexturePacks;
using MTM101BaldAPI;
using UnityEngine;

namespace ItsBaldiTimeReworked.CompatsAndSupports
{
    [ConditionalPatchMod("mtm101.rulerp.baldiplus.texturepacks")]
    public class TexturePacksCompats
    {
        public static AudioClip GetSoundReplacementsAudioClip(SoundObject soundObject)
        {
            AudioClip audioClip = soundObject.soundClip;
            if (TexturePacksPlugin.currentSoundReplacements.ContainsKey(soundObject))
            {
                audioClip = TexturePacksPlugin.currentSoundReplacements[soundObject].GetClip();
            }
            return audioClip;
        }
    }
}
