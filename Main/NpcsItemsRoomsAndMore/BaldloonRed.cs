using MTM101BaldAPI.AssetTools;
using System.Collections.Generic;
using UnityEngine;

namespace ItsBaldiTimeReworked.NpcsItemsRoomsAndMore
{
    public class BaldloonRed : NPC
    {
        public static PlayerManager Player => Singleton<CoreGameManager>.Instance.GetPlayer(0);
        public List<Vector3> Positions = new List<Vector3>();
        public float timer = 0.1f;

        public override void Initialize()
        {
            base.Initialize();
            spriteRenderer[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_BaldloonRed");
            behaviorStateMachine.ChangeState(new BaldloonRed_Waiting(this));
            timer = 0.1f;
        }

        protected override void VirtualUpdate()
        {
            base.VirtualUpdate();
            if (timer > 0f)
            {
                timer -= Time.deltaTime * TimeScale;
            }
            else if (Player != null)
            {
                while (timer < 0f)
                {
                    timer += 0.1f;
                }
                Positions.Add(new Vector3(Player.transform.position.x, Player.transform.position.y, Player.transform.position.z));
                if (Positions.Count > 20)
                {
                    Positions.RemoveAt(0);
                }
            }
        }
    }

    public class BaldloonRed_StateBase : NpcState
    {
        public BaldloonRed baldloonRed;
        public BaldloonRed_StateBase(BaldloonRed me) : base(me)
        {
            baldloonRed = me;
        }

        public override void Enter()
        {
            base.Enter();
            baldloonRed.Positions.Clear();
        }

        public override void OnStateTriggerEnter(Entity otherEntity, Collider other, bool validCollision)
        {
            base.OnStateTriggerEnter(otherEntity, other, validCollision);
            if (!validCollision || Time.timeScale <= 0f || BaldloonRed.Player == null)
            {
                return;
            }
            if (otherEntity.TryGetComponent(out NPC _) || otherEntity.TryGetComponent(out PlayerManager _))
            {
                npc.GetComponent<AudioManager>().PlaySingle(AssetFinder.FindOfTypeWithName<SoundObject>("Bang", true));
                otherEntity.AddForce(new Force((otherEntity.transform.position - npc.transform.position).normalized, BaldloonRed.Player.plm.runSpeed * 2f, -BaldloonRed.Player.plm.runSpeed * 2f));
                if (otherEntity.TryGetComponent(out PlayerManager _))
                {
                    npc.ec.MakeNoise(npc.transform.position, 114);
                }
            }
        }

        public override void WindowHit(Window window)
        {
            base.WindowHit(window);
            window.Break(false);
        }

        public override void DoorHit(StandardDoor door)
        {
            base.DoorHit(door);
            door.Unlock();
        }

        public override void Update()
        {
            base.Update();
            TryAddArrow();
            npc.Entity.SetVisible(true);
            npc.Entity.SetHidden(false);
        }

        public virtual void TryAddArrow()
        {
            if (Singleton<CoreGameManager>.Instance != null)
            {
                if (!Singleton<CoreGameManager>.Instance.GetPlayer(0).ec.map.arrowTargets.Contains(npc.Entity))
                {
                    Singleton<CoreGameManager>.Instance.GetPlayer(0).ec.map.AddArrow(npc.Entity, new Color(0.5f, 0f, 0f, 1f));
                }
            }
        }
    }

    public class BaldloonRed_Waiting : BaldloonRed_StateBase
    {
        public float timer = 1f;
        public BaldloonRed_Waiting(BaldloonRed me) : base(me)
        {
            baldloonRed = me;
            timer = 1f;
        }

        public override void Enter()
        {
            base.Enter();
            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(AssetFinder.FindOfTypeWithName<SoundObject>("BAL_Break", true));
            npc.Entity.Teleport(Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position);
            ChangeNavigationState(new NavigationState_DoNothing(npc, 63, false));
        }

        public override void Update()
        {
            base.Update();
            float edit = 1f - timer;
            baldloonRed.spriteRenderer[0].color = new Color(edit, edit, edit, edit);
            if (timer > 0f)
            {
                timer -= Time.deltaTime * npc.TimeScale;
            }
            else
            {
                baldloonRed.spriteRenderer[0].color = Color.white;
                npc.behaviorStateMachine.ChangeState(new BaldloonRed_Chase(baldloonRed));
            }
        }

        public override void OnStateTriggerEnter(Entity otherEntity, Collider other, bool validCollision)
        {

        }
    }

    public class BaldloonRed_Chase : BaldloonRed_StateBase
    {
        public BaldloonRed_Chase(BaldloonRed me) : base(me)
        {
            baldloonRed = me;
        }

        public override void Enter()
        {
            base.Enter();
        }

        public override void Update()
        {
            base.Update();
            if (BaldloonRed.Player == null)
            {
                return;
            }
            npc.Navigator.SetSpeed(BaldloonRed.Player.plm.runSpeed);
            if (baldloonRed.Positions.Count > 0)
            {
                ChangeNavigationState(new NavigationState_TargetPosition(npc, 63, baldloonRed.Positions[0]));
            }
        }

        public override void DestinationEmpty()
        {
            base.DestinationEmpty();
            ChangeNavigationState(new NavigationState_DoNothing(npc, 63, false));
        }
    }
}
