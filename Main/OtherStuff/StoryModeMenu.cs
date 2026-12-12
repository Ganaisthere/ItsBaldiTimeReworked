using UnityEngine;

namespace ItsBaldiTimeReworked.OtherStuff
{
    public class StoryModeMenu : MonoBehaviour
    {
        public static StoryModeMenu? Instance { get; internal set; }

        internal void Awake()
        {
            Instance = this;
        }
    }
}
