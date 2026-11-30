using ItsBaldiTimeReworked.Patches;
using UnityEngine;

namespace ItsBaldiTimeReworked.Main
{
    public class BaldiTimeBaseGameManager : BaseGameManager
    {
        protected override void AllNotebooks()
        {
            if (BaseGameManagerPatches.AllNotebooksPrefix(this))
            {
                base.AllNotebooks();
            }
        }

        public override void EndGame(Transform player, Baldi baldi)
        {
            base.EndGame(player, baldi);
        }

        public override void LoadNextLevel()
        {
            Singleton<CoreGameManager>.Instance.Quit();
            /*
            PrepareToLoad();
            elevatorScreen = Instantiate(elevatorScreenPre);
            elevatorScreen.OnLoadReady += base.LoadNextLevel;
            elevatorScreen.Initialize();
            */
        }

        public override void RestartLevel()
        {
            Singleton<CoreGameManager>.Instance.saveMapAvailable = true;
            PrepareToLoad();
            elevatorScreen = Instantiate(elevatorScreenPre);
            elevatorScreen.OnLoadReady += base.RestartLevel;
            elevatorScreen.Initialize();
            Singleton<CoreGameManager>.Instance.GetPoints(0);
        }
    }
}
