using ItsBaldiTimeReworked.Main;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace ItsBaldiTimeReworked.NpcsItemsRoomsAndMore
{
    public class LapPortal : NPC
    {
        public override void Initialize()
        {
            base.Initialize();
            spriteRenderer[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_LapPortal_0");
            behaviorStateMachine.ChangeState(new LapPortal_WaitForPlayerTouch(this));
        }
    }
    public class LapPortal_StateBase : NpcState
    {
        public LapPortal lapPortal;
        public LapPortal_StateBase(LapPortal me) : base(me)
        {
            lapPortal = me;
        }
    }

    public class LapPortal_WaitForPlayerTouch : LapPortal_StateBase
    {
        public float lapMax = 6;
        public LapPortal_WaitForPlayerTouch(LapPortal me) : base(me)
        {
            lapPortal = me;
        }
        public override void Enter()
        {
            base.Enter();
            ChangeNavigationState(new NavigationState_Disabled(npc));
        }
        public override void Update()
        {
            base.Update();
            if (BaldiTimeManager.Instance.lap > 0 && BaldiTimeManager.Instance.lap < lapMax && BaldiTimeManager.Instance.itsBaldiTime && Singleton<BaseGameManager>.Instance.FoundNotebooks >= Singleton<BaseGameManager>.Instance.Ec.notebookTotal)
            {
                lapPortal.spriteRenderer[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_LapPortal_1");
            }
            else
            {
                lapPortal.spriteRenderer[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_LapPortal_0");
            }
            if (BasePlugin.Instance.ConfigLapPortalPositions.Value)
            {
                Elevator? elevatorSelect = null;
                List<float> Dists = new List<float>();
                foreach (Elevator elevator in Singleton<BaseGameManager>.Instance.Ec.Elevators)
                {
                    float dist = Vector3.Distance(elevator.transform.position, Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position);
                    Dists.Add(dist);
                }
                foreach (Elevator elevator in Singleton<BaseGameManager>.Instance.Ec.Elevators)
                {
                    float dist = Vector3.Distance(elevator.transform.position, Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position);
                    if (dist == Dists.Min())
                    {
                        elevatorSelect = elevator;
                        break;
                    }
                }
                if (elevatorSelect != null)
                {
                    npc.Entity.Teleport(elevatorSelect.transform.position + elevatorSelect.transform.right * 10f);
                }
            }
            else if (!Singleton<CoreGameManager>.Instance.GetPlayer(0).ec.map.arrowTargets.Contains(lapPortal.Entity))
            {
                Singleton<CoreGameManager>.Instance.GetPlayer(0).ec.map.AddArrow(lapPortal.Entity, new Color(1f, 1f, 0f, 1f));
            }
        }
        public override void OnStateTriggerStay(Entity otherEntity, Collider other, bool validCollision)
        {
            base.OnStateTriggerStay(otherEntity, other, validCollision);
            if (!validCollision || !other.CompareTag("Player") || BaldiTimeManager.Instance.enterLapAnimationPlaying || !(BaldiTimeManager.Instance.lap > 0 && BaldiTimeManager.Instance.lap < lapMax && BaldiTimeManager.Instance.itsBaldiTime && Singleton<BaseGameManager>.Instance.FoundNotebooks >= Singleton<BaseGameManager>.Instance.Ec.notebookTotal))
            {
                return;
            }
            BaldiTimeManager.Instance.enterLapAnimationPlaying = true;
            BaldiTimeManager.Instance.AddCombo(1f);
            BaldiTimeManager.Instance.points += 3000f;
            lapPortal.StartCoroutine(LapEnteringAnimation(lapPortal));
        }
        public IEnumerator LapEnteringAnimation(LapPortal lapportal)
        {
            BaldiTimeManager.Instance.enterLapAnimationPlaying = true;

            Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.AddStamina(Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.StaminaMax, true);

            HudManager hudManager = Singleton<CoreGameManager>.Instance.GetHud(0);
            GameObject whiteFlash_Obj = new GameObject("WhiteFlash");
            whiteFlash_Obj.transform.SetParent(hudManager.Canvas().transform, false);
            RawImage whiteFlash = whiteFlash_Obj.AddComponent<RawImage>();
            whiteFlash.color = new Color(1f, 1f, 1f, 0f);
            whiteFlash.rectTransform.anchorMin = new Vector2(0f, 0f);
            whiteFlash.rectTransform.anchorMax = new Vector2(1f, 1f);

            Singleton<BaseGameManager>.Instance.Ec.PauseEnvironment(true);
            Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.Entity.SetFrozen(true);

            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_sfx_lapenter"));

            float timer = 0f;
            while (timer < 1f)
            {
                if (npc == null || lapportal == null)
                {
                    yield break;
                }
                whiteFlash.color = new Color(1f, 1f, 1f, timer);
                timer += Time.deltaTime;
                yield return null;
            }
            whiteFlash.color = new Color(1f, 1f, 1f, 1f);

            Elevator elevatorSelect = null;
            List<float> Dists = new List<float>();
            foreach (Elevator elevator in Singleton<BaseGameManager>.Instance.Ec.Elevators)
            {
                float dist = Vector3.Distance(elevator.transform.position, Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position);
                Dists.Add(dist);
            }
            foreach (Elevator elevator in Singleton<BaseGameManager>.Instance.Ec.Elevators)
            {
                float dist = Vector3.Distance(elevator.transform.position, Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position);
                if (dist == Dists.Max())
                {
                    elevatorSelect = elevator;
                    break;
                }
            }
            if (elevatorSelect != null)
            {
                Singleton<CoreGameManager>.Instance.GetPlayer(0).Teleport(elevatorSelect.transform.position + elevatorSelect.transform.forward * 10f);
            }

            yield return new WaitForSeconds(0.5f);
            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_sfx_lapexit"));

            timer = 0f;
            while (timer < 1f)
            {
                if (npc == null)
                {
                    yield break;
                }
                whiteFlash.color = new Color(1f, 1f, 1f, 1f - timer);
                timer += Time.deltaTime;
                yield return null;
            }
            Object.Destroy(whiteFlash_Obj);

            Singleton<BaseGameManager>.Instance.Ec.PauseEnvironment(false);
            Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.Entity.SetFrozen(false);

            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_Lapping"));
            BaldiTimeManager.Instance.Lapping();

            BaldiTimeManager.Instance.enterLapAnimationPlaying = false;

            yield break;
        }
    }
}
