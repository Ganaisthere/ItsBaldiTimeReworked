using ItsBaldiTimeReworked.Effects;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace ItsBaldiTimeReworked.NpcsItemsRoomsAndMore
{
    public class CrazyBaby : NPC
    {
        public PropagatedAudioManager AudioMan => GetComponent<PropagatedAudioManager>();

        public override void Initialize()
        {
            base.Initialize();
            spriteRenderer[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_CrazyBaby_Idle_Sheet_0");
            spriteRenderer[0].gameObject.layer = LayerMask.NameToLayer("Overlay");
            behaviorStateMachine.ChangeState(new CrazyBaby_WaitPre(this, false));
        }
    }

    public class CrazyBaby_StateBase : NpcState
    {
        public CrazyBaby crazyBaby;
        public bool afterImage = true;
        public float afterImageTimer = 0f;
        public float spriteTimer = 0f;

        public CrazyBaby_StateBase(CrazyBaby crazyBaby, bool isAfterImage = true) : base(crazyBaby)
        {
            this.crazyBaby = crazyBaby;
            afterImage = isAfterImage;
        }

        public override void Enter()
        {
            base.Enter();
            afterImageTimer = 0f;
            spriteTimer = 0f;
        }

        /*
        public override void OnStateTriggerStay(Entity otherEntity, Collider other, bool validCollision)
        {
            base.OnStateTriggerStay(otherEntity, other, validCollision);
            if (!validCollision || !other.CompareTag("Player") || !isLethal)
            {
                return;
            }
            PlayerManager component = other.GetComponent<PlayerManager>();
            if (!component.invincible)
            {
                afterImage = false;
                Other.NpcKillPlayer(npc);
            }
        }*/

        public override void Update()
        {
            base.Update();
            TryAddArrow();
            CreateAfterImage();
            ChangeSprite();
        }

        public virtual void TryAddArrow()
        {
            if (Singleton<CoreGameManager>.Instance != null)
            {
                if (!Singleton<CoreGameManager>.Instance.GetPlayer(0).ec.map.arrowTargets.Contains(npc.Entity))
                {
                    Singleton<CoreGameManager>.Instance.GetPlayer(0).ec.map.AddArrow(npc.Entity, new Color(1f, 1f, 0f, 1f));
                }
            }
        }

        public virtual void CreateAfterImage()
        {
            if (afterImage && BasePlugin.Instance.ConfigBaldiFaceAfterImage.Value)
            {
                if (afterImageTimer < 0.05f)
                {
                    afterImageTimer += Time.unscaledDeltaTime;
                }
                else
                {
                    afterImageTimer = 0f;
                    AfterImage.CreateAfterImage(npc, true, true);
                }
            }
            else
            {
                afterImageTimer = 0f;
            }
        }

        public virtual void ChangeSprite()
        {
            spriteTimer += Time.deltaTime * npc.TimeScale;
            if (spriteTimer > 1.2f)
            {
                spriteTimer %= 1.2f;
            }
            int i = (int)(spriteTimer * 10f);
            if (i > 12)
            {
                i = 11;
            }
            npc.spriteRenderer[0].sprite = BasePlugin.AssetMan.Get<Sprite>($"BT_CrazyBaby_Idle_Sheet_{i}");
        }
    }

    public class CrazyBaby_Attack : CrazyBaby_StateBase
    {
        public CrazyBaby_Attack(CrazyBaby me) : base(me)
        {
            crazyBaby = me;
        }

        public override void OnStateTriggerStay(Entity otherEntity, Collider other, bool validCollision)
        {

        }

        public override void Update()
        {

        }
    }

    public class CrazyBaby_WaitPre : CrazyBaby_StateBase
    {
        public bool sound = true;

        public CrazyBaby_WaitPre(CrazyBaby crazyBaby, bool isAfterImage = false, bool sound = true) : base(crazyBaby, isAfterImage)
        {
            this.crazyBaby = crazyBaby;
            afterImage = isAfterImage;
            this.sound = sound;
        }

        public override void Enter()
        {
            base.Enter();
            npc.behaviorStateMachine.ChangeState(new CrazyBaby_Wait(crazyBaby));
        }
    }

    public class CrazyBaby_Wait : CrazyBaby_StateBase
    {
        public bool sound = true;
        public bool entering = false;
        public IEnumerator? enumerator = null;

        public CrazyBaby_Wait(CrazyBaby crazyBaby, bool isAfterImage = false, bool sound = true) : base(crazyBaby, isAfterImage)
        {
            this.crazyBaby = crazyBaby;
            afterImage = isAfterImage;
            this.sound = sound;
        }

        public override void Enter()
        {
            base.Enter();
            ChangeNavigationState(new NavigationState_Disabled(npc));
            npc.Entity.SetFrozen(true);
            enumerator = Wait();
            entering = true;
            npc.StartCoroutine(enumerator);
            if (sound)
            {
                Singleton<CoreGameManager>.Instance.audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_CrazyBabyLaugh"));
            }
        }

        public IEnumerator Wait()
        {
            if (Singleton<CoreGameManager>.Instance == null)
            {
                yield break;
            }

            npc.Entity.Teleport(Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position);

            float timer = 0f;
            while (timer < 3f)
            {
                if (Singleton<CoreGameManager>.Instance == null)
                {
                    yield break;
                }
                npc.spriteRenderer[0].color = new Color(1f, 0f + timer / 3f, 0f + timer / 3f, 0f + timer / 3f);
                timer += Time.deltaTime * npc.TimeScale;
                yield return null;
            }
            npc.spriteRenderer[0].color = Color.white;

            entering = false;

            npc.behaviorStateMachine.ChangeState(new CrazyBaby_Chase(crazyBaby));

            yield break;
        }

        public override void Exit()
        {
            if (enumerator != null && entering)
            {
                npc.StopCoroutine(enumerator);
            }
            base.Exit();
        }
    }

    public class CrazyBaby_Chase : CrazyBaby_StateBase
    {
        public float touchSodaTimer = 0f;
        public float speed = 16f;
        public float touchPlayerCoolDown = 0f;

        public CrazyBaby_Chase(CrazyBaby me, bool isAfterImage = true) : base(me, isAfterImage)
        {
            crazyBaby = me;
            afterImage = isAfterImage;
        }

        public override void Enter()
        {
            base.Enter();
            npc.Entity.SetFrozen(false);
            touchSodaTimer = 0f;
            ChangeNavigationState(new NavigationState_Disabled(npc));
        }

        public override void Update()
        {
            base.Update();
            if (Singleton<CoreGameManager>.Instance == null)
            {
                return;
            }
            else if (Singleton<CoreGameManager>.Instance.GetPlayer(0) == null)
            {
                return;
            }
            Transform playerTransform = Singleton<CoreGameManager>.Instance.GetPlayer(0).transform;
            float edit = Vector3.Distance(playerTransform.position, npc.transform.position);

            //BasePlugin.LogStatic(edit);

            npc.Entity.SetVisible(true);
            npc.Entity.SetHidden(false);

            npc.transform.LookAt(playerTransform);

            if (touchPlayerCoolDown <= 0f && edit < 3f && !npc.Entity.Squished && !Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.Entity.Frozen)
            {
                touchPlayerCoolDown = 1f;

                List<IntVector2> list = new List<IntVector2>();
                foreach (Elevator elevator in npc.ec.Elevators)
                {
                    list.Add(elevator.Door.position);
                }

                bool flag = false;
                List<Cell> path = new List<Cell>();
                IntVector2 position = list[Random.Range(0, list.Count)];
                int num = 0;
                if (list.Count > 0)
                {
                    while (!flag && num < 32)
                    {
                        npc.ec.FindPath(npc.ec.CellFromPosition(position), npc.ec.mainHall.TileAtIndex(Random.Range(0, npc.ec.mainHall.TileCount)), PathType.Nav, out path, out var success);
                        if (success && path.Count > 20)
                        {
                            flag = true;
                            path = new List<Cell>(path);
                        }

                        num++;
                    }
                }

                if (flag)
                {
                    npc.ec.GetBaldi()?.ClearSoundLocations(true, path[20].CenterWorldPosition);
                    if (npc.ec.GetBaldi() != null)
                    {
                        npc.ec.GetBaldi().transform.position = path[20].FloorWorldPosition + Vector3.up * 5f;
                    }

                    Singleton<CoreGameManager>.Instance.GetPlayer(0).Teleport(path[10].CenterWorldPosition);
                    npc.ec.MakeNoise(path[10].CenterWorldPosition, 114);
                }

                Singleton<CoreGameManager>.Instance.audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_sfx_johnghost"));

                npc.Entity.Teleport(npc.ec.RandomCell(false, true, false).TileTransform.position);
            }
            if (touchPlayerCoolDown > 0f)
            {
                touchPlayerCoolDown -= Time.deltaTime * npc.TimeScale;
            }

            var TouchedSODAs = new List<ITM_BSODA>();
            foreach (var i in Object.FindObjectsOfType<ITM_BSODA>())
            {
                if (i.gameObject.TryGetComponent(out Entity entity))
                {
                    if (Vector3.Distance(npc.transform.position, i.transform.position) < 5f && !entity.Squished)
                    {
                        TouchedSODAs.Add(i);
                    }
                }
            }

            if (TouchedSODAs.Count > 0)
            {
                touchSodaTimer += Time.deltaTime * npc.TimeScale;
                if (touchSodaTimer > 5f)
                {
                    while (TouchedSODAs.Count > 0)
                    {
                        var i = TouchedSODAs[0];
                        try
                        {
                            var activityMods = i.ReflectionGetVariableAs<List<ActivityModifier>>("activityMods");
                            foreach (ActivityModifier activityMod in activityMods)
                            {
                                activityMod.moveMods.Remove(i.ReflectionGetVariableAs<MovementModifier>("moveMod"));
                            }
                            Object.Destroy(i.gameObject);
                        }
                        catch (Exception ex)
                        {
                            Debug.LogError(ex);
                        }
                        TouchedSODAs.Remove(i);
                    }
                    ExplosionEffect.CreateEffect(npc.transform.position, true);
                }
            }
            else
            {
                touchSodaTimer = 0f;
                if (edit < 30f)
                {
                    edit = 1f;
                }
                else
                {
                    edit = 1f + (edit - 30f) / 27f;
                }
                speed = edit * 16f;
                npc.transform.position += npc.transform.forward * Time.deltaTime * (Other.CLC("Nil.NullscapeinBB") ? speed : speed * 1.2f) * npc.TimeScale;
            }
        }

        public override void ChangeSprite()
        {
            spriteTimer += Time.deltaTime * npc.TimeScale;
            if (spriteTimer > 1.2f)
            {
                spriteTimer %= 1.2f;
            }
            int i = (int)(spriteTimer * 10f);
            if (i > 12)
            {
                i = 11;
            }
            if (touchSodaTimer > 0f)
            {
                npc.spriteRenderer[0].sprite = BasePlugin.AssetMan.Get<Sprite>($"BT_CrazyBaby_Scared_Sheet_{i}");
            }
            else
            {
                npc.spriteRenderer[0].sprite = BasePlugin.AssetMan.Get<Sprite>($"BT_CrazyBaby_Idle_Sheet_{i}");
            }
        }
    }
}
