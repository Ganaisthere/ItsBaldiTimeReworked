using ItsBaldiTimeReworked.Effects;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.Reflection;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ItsBaldiTimeReworked.NpcsItemsRoomsAndMore
{
    public class BaldiWhenTimeOut : NPC
    {
        public PropagatedAudioManager? AudioMan;
        public bool touchSoda;

        public override void Initialize()
        {
            base.Initialize();
            spriteRenderer[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_BaldiWhenTimeOut_Idle");
            spriteRenderer[0].gameObject.layer = LayerMask.NameToLayer("Overlay");
            Navigator.SetSpeed(0f);

            AudioMan = gameObject.GetComponent<PropagatedAudioManager>();
            AudioMan.ReflectionSetVariable("blocksSelf", false);
            //AudioMan.ReflectionSetVariable("overrideSourcePosition", false);
            //AudioMan.ReflectionSetVariable("volumetric", false);
            AudioMan.positional = true;

            AudioMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_BaldiFaceLaugh"));

            Entity.ReflectionSetVariable("hiddenByLight", false);
            Entity.ReflectionSetVariable("overridden", false);

            ExplosionEffect.CreateEffect(transform.position, true);

            touchSoda = false;

            behaviorStateMachine.ChangeState(new BaldiWTO_Chase(this));
        }

        public void Slap()
        {
            if (slapAniPre != null)
            {
                StopCoroutine(slapAniPre);
            }
            slapAniPre = SlapAni();
            StartCoroutine(slapAniPre);
        }

        public void Praise(float time, bool rewardSticker)
        {
            AudioMan.FlushQueue(true);
            float num = 0f;
            if (rewardSticker)
            {
                num = 1.8f * Singleton<StickerManager>.Instance.StickerValue(Sticker.BaldiPraise);
            }
            behaviorStateMachine.ChangeState(new BaldiWTO_Praise(this, timer: (time + num)));
        }

        public IEnumerator? slapAniPre;
        public IEnumerator SlapAni()
        {
            CoreGameManager manager = Singleton<CoreGameManager>.Instance;
            if (manager == null)
            {
                yield break;
            }
            if (manager.GetPlayer(0) == null)
            {
                yield break;
            }
            transform.LookAt(manager.GetPlayer(0).transform);
            Vector3 forward = transform.forward;
            int[] i = new int[4] { 0, 1, 2, 3 };
            if (Random.Range(0, 1) == 0)
            {
                i = new int[4] { 3, 2, 1, 0 };
            }
            float timer = 1f;
            AudioMan.PlaySingle(AssetFinder.FindOfTypeWithName<SoundObject>("BAL_Slap", true));
            while (timer > 0f)
            {
                timer -= Time.deltaTime * TimeScale;

                if (timer > 0.95f)
                {
                    spriteRenderer[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_BaldiWhenTimeOut_Slap_" + i[0].ToString());
                }
                else if (timer > 0.9f)
                {
                    spriteRenderer[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_BaldiWhenTimeOut_Slap_" + i[1].ToString());
                }
                else if (timer > 0.85f)
                {
                    spriteRenderer[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_BaldiWhenTimeOut_Slap_" + i[2].ToString());
                }
                else
                {
                    spriteRenderer[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_BaldiWhenTimeOut_Slap_" + i[3].ToString());
                }
                if (!touchSoda)
                {
                    transform.position += forward * 28f * TimeScale * Time.deltaTime / 0.5f * timer;
                }
                yield return null;
            }
            spriteRenderer[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_BaldiWhenTimeOut_Idle");
            slapAniPre = null;
            yield break;
        }
    }

    public class BaldiWTO_StateBase : NpcState
    {
        public BaldiWhenTimeOut me;
        public bool isLethal = false;
        public bool afterImage = true;
        public float afterImageTimer = 0f;

        public BaldiWTO_StateBase(BaldiWhenTimeOut me, bool isLethal = true, bool afterImage = true) : base(me)
        {
            this.me = me;
            this.isLethal = isLethal;
            this.afterImage = afterImage;
            afterImageTimer = Time.unscaledTime % 0.05f;
        }

        public override void Enter()
        {
            base.Enter();
            ChangeNavigationState(new NavigationState_Disabled(me));
        }

        public override void Exit()
        {
            base.Exit();
            me.touchSoda = false;
        }

        public override void OnStateTriggerStay(Entity otherEntity, Collider other, bool validCollision)
        {
            base.OnStateTriggerStay(otherEntity, other, validCollision);
            if (!validCollision || !other.CompareTag("Player") || !isLethal)
            {
                return;
            }

            PlayerManager component = other.GetComponent<PlayerManager>();
            ItemManager itm = component.itm;
            if (!component.invincible)
            {
                if (itm.Has(Items.Apple))
                {
                    itm.Remove(Items.Apple);
                    me.AudioMan.FlushQueue(true);
                    me.behaviorStateMachine.ChangeState(new BaldiWTO_Apple(me));
                }
                else
                {
                    Other.NpcKillPlayer(me);
                }
            }
        }

        public override void Update()
        {
            base.Update();
            if (Singleton<CoreGameManager>.Instance != null)
            {
                if (!Singleton<CoreGameManager>.Instance.GetPlayer(0).ec.map.arrowTargets.Contains(npc.Entity))
                {
                    Singleton<CoreGameManager>.Instance.GetPlayer(0).ec.map.AddArrow(npc.Entity, new Color(0f, 1f, 0f, 1f));
                }
            }
            if (afterImage && BasePlugin.Instance.ConfigBaldiFaceAfterImage.Value)
            {
                if (afterImageTimer < 0.05f)
                {
                    afterImageTimer += Time.unscaledDeltaTime;
                }
                else
                {
                    afterImageTimer = Time.unscaledTime % 0.05f;
                    AfterImage.CreateAfterImage(me, true, true);
                }
            }
            else
            {
                afterImageTimer = 0f;
            }
            me.AudioMan.audioSourceManager.transform.position = me.transform.position;
            me.Entity.SetVisible(true);
            me.Entity.SetHidden(false);
        }
    }

    public class BaldiWTO_Attack : BaldiWTO_StateBase
    {
        public BaldiWTO_Attack(BaldiWhenTimeOut me) : base(me)
        {
            this.me = me;
        }

        public override void OnStateTriggerStay(Entity otherEntity, Collider other, bool validCollision)
        {

        }

        public override void Update()
        {

        }
    }

    public class BaldiWTO_Apple : BaldiWTO_StateBase
    {
        public float timer = 7f;

        public BaldiWTO_Apple(BaldiWhenTimeOut me, bool isLethal = true, bool afterImage = true) : base(me)
        {
            this.me = me;
            this.isLethal = isLethal;
            this.afterImage = afterImage;
            afterImageTimer = Time.unscaledTime % 0.05f;
            timer = 7f;
        }

        public override void OnStateTriggerStay(Entity otherEntity, Collider other, bool validCollision)
        {
            return;
        }

        public override void Enter()
        {
            base.Enter();
            if (me.slapAniPre != null)
            {
                me.StopCoroutine(me.slapAniPre);
                me.slapAniPre = null;
            }
            me.spriteRenderer[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_BaldiWhenTimeOut_Apple");
            me.AudioMan.FlushQueue(true);
            me.AudioMan.PlaySingle(AssetFinder.FindOfTypeWithName<SoundObject>("BAL_Apple", true));
        }

        public override void Exit() { base.Exit(); }

        public override void Update()
        {
            base.Update();
            timer -= Time.deltaTime * me.TimeScale;
            if (timer > 0f)
            {
                return;
            }
            me.behaviorStateMachine.ChangeState(new BaldiWTO_Chase(me, isLethal));
        }
    }

    public class BaldiWTO_Chase : BaldiWTO_StateBase
    {
        public float slapTimer = 0f;
        public float slapTimerMax = 1.4f;
        public float slapTimerSpeed = 0.5f;
        public float touchSodaTimer = 0f;

        public void UpdateSpeed()
        {
            slapTimerSpeed = 0.5f;
            if (Singleton<BaseGameManager>.Instance == null)
            {
                return;
            }
            slapTimerSpeed += 0.06f * Singleton<BaseGameManager>.Instance.FoundNotebooks;
            foreach (var i in Object.FindObjectsOfType<Notebook>())
            {
                slapTimerSpeed *= 0.999f;
            }
        }

        public BaldiWTO_Chase(BaldiWhenTimeOut me, bool isLethal = true, bool afterImage = true, float slapTimerMax = 1.4f) : base(me)
        {
            this.me = me;
            this.isLethal = isLethal;
            this.afterImage = afterImage;
            this.slapTimerMax = slapTimerMax;
            afterImageTimer = Time.unscaledTime % 0.05f;
            slapTimer = slapTimerMax;
            touchSodaTimer = 0f;
        }

        public override void Enter() { base.Enter(); }
        public override void Exit() { base.Exit(); }

        public override void Update()
        {
            base.Update();
            UpdateSpeed();
            if (slapTimer > 0f)
            {
                slapTimer -= Time.deltaTime * me.TimeScale * slapTimerSpeed;
            }
            else
            {
                slapTimer += slapTimerMax;
                me.Slap();
            }

            ITM_BSODA? soda = null;
            ITM_BSODA[] iTM_BSODAs = Object.FindObjectsOfType<ITM_BSODA>();
            if (iTM_BSODAs.Length <= 0)
            {
                touchSodaTimer = 0f;
            }
            else
            {
                bool touched = false;
                foreach (ITM_BSODA bSODA in iTM_BSODAs)
                {
                    float dist = Vector3.Distance(npc.transform.position, bSODA.transform.position);
                    if (dist < 10f)
                    {
                        touchSodaTimer += Time.deltaTime;
                        touched = true;
                        soda = bSODA;
                        break;
                    }
                }
                if (!touched)
                {
                    touchSodaTimer = 0f;
                }
            }
            if (touchSodaTimer > (soda == null ? 3f : (3f + ((float)soda.ReflectionGetVariable("time") - 3f) / 12f)))
            {
                touchSodaTimer = 0f;
                List<ITM_BSODA> bsodas = new List<ITM_BSODA>();
                foreach (ITM_BSODA bSODA in iTM_BSODAs)
                {
                    float dist = Vector3.Distance(npc.transform.position, bSODA.transform.position);
                    if (dist < 10f)
                    {
                        bsodas.Add(bSODA);
                    }
                }
                while (bsodas.Count > 0)
                {
                    bsodas[0].ReflectionSetVariable("time", 0f);
                    bsodas.RemoveAt(0);
                }
                ExplosionEffect.CreateEffect(npc.transform.position, true);
            }
            if (touchSodaTimer > 0f)
            {
                me.touchSoda = true;
            }
            else
            {
                me.touchSoda = false;
            }
        }
    }

    public class BaldiWTO_Praise : BaldiWTO_StateBase
    {
        public static List<WeightedSoundObject>? praiseSounds = null;
        public float timer = 3f;

        public BaldiWTO_Praise(BaldiWhenTimeOut me, bool isLethal = true, bool afterImage = true, float timer = 3f) : base(me)
        {
            this.me = me;
            this.isLethal = isLethal;
            this.afterImage = afterImage;
            this.timer = timer;
            afterImageTimer = Time.unscaledTime % 0.05f;
        }

        public override void OnStateTriggerStay(Entity otherEntity, Collider other, bool validCollision)
        {
            return;
        }

        public override void Enter()
        {
            base.Enter();
            if (me.slapAniPre != null)
            {
                me.StopCoroutine(me.slapAniPre);
                me.slapAniPre = null;
            }
            if (praiseSounds == null)
            {
                praiseSounds = new List<WeightedSoundObject>()
                {
                    new WeightedSoundObject { selection = AssetFinder.FindOfTypeWithName<SoundObject>("BAL_Praise1", true), weight = 1 },
                    new WeightedSoundObject { selection = AssetFinder.FindOfTypeWithName<SoundObject>("BAL_Praise2", true), weight = 1 },
                    new WeightedSoundObject { selection = AssetFinder.FindOfTypeWithName<SoundObject>("BAL_Praise3", true), weight = 1 },
                    new WeightedSoundObject { selection = AssetFinder.FindOfTypeWithName<SoundObject>("BAL_Praise4", true), weight = 1 },
                    new WeightedSoundObject { selection = AssetFinder.FindOfTypeWithName<SoundObject>("BAL_Praise5", true), weight = 1 },
                    new WeightedSoundObject { selection = AssetFinder.FindOfTypeWithName<SoundObject>("BAL_Praise6", true), weight = 1 }
                };
            }
            me.spriteRenderer[0].sprite = BasePlugin.AssetMan.Get<Sprite>("BT_BaldiWhenTimeOut_Praise");
            me.AudioMan.FlushQueue(true);
            me.AudioMan.PlaySingle(WeightedSelection<SoundObject>.RandomSelection(praiseSounds.ToArray()));
        }

        public override void Exit() { base.Exit(); }

        public override void Update()
        {
            base.Update();
            timer -= Time.deltaTime * me.TimeScale;
            if (timer > 0f)
            {
                return;
            }
            me.behaviorStateMachine.ChangeState(new BaldiWTO_Chase(me, isLethal));
        }
    }
}
