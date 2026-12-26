using ItsBaldiTimeReworked.OtherStuff;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ItsBaldiTimeReworked.NpcsItemsRoomsAndMore
{
    public class SecretEyes : MonoBehaviour, IEntityTrigger
    {
        public static SecretEyes? OldTeleported;
        public SecretEyes? LinkedSecretEyes;
        public SpriteRenderer? Renderer;
        public Sprite? open, closed;
        public bool canTeleport = true;
        public bool autoSpawnLinkedSecretEyes = false;

        public void TeleportPlayer(PlayerManager playerManager)
        {
            SecretEyes secretEyes;
            if (OldTeleported == null)
            {
                if (LinkedSecretEyes == null)
                {
                    (float, SecretEyes?) get = (114514f, null);
                    foreach (var i in FindObjectsOfType<SecretEyes>())
                    {
                        if (i == this || i == null)
                        {
                            continue;
                        }
                        if (!i.canTeleport)
                        {
                            continue;
                        }
                        float dis = Vector3.Distance(i.transform.position, transform.position);
                        if (get.Item1 > dis)
                        {
                            get.Item1 = dis;
                            get.Item2 = i;
                        }
                    }
                    if (get.Item2 == null)
                    {
                        return;
                    }
                    secretEyes = get.Item2;
                }
                else
                {
                    secretEyes = LinkedSecretEyes;
                }
                OldTeleported = this;
            }
            else
            {
                secretEyes = OldTeleported;
            }
            secretEyes.canTeleport = false;
            canTeleport = false;
            playerManager.Teleport(secretEyes.transform.position);
            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_sfx_secretexit"));
            secretEyes.Disappear();
            Flash.Create(Color.white);
            if (secretEyes == OldTeleported)
            {
                OldTeleported = null;
            }
        }

        public void Awake()
        {
            if (autoSpawnLinkedSecretEyes)
            {
                IntVector2 pos;
                List<RoomController> SpawnableRooms = new List<RoomController>();
                foreach (RoomController room in Singleton<BaseGameManager>.Instance.Ec.rooms)
                {
                    switch (room.category)
                    {
                        case RoomCategory.Class:
                        case RoomCategory.Faculty:
                        case RoomCategory.Office:
                        case RoomCategory.Buffer:
                            SpawnableRooms.Add(room);
                            break;
                    }
                }
                if (SpawnableRooms.Count > 0)
                {
                    int num = Random.Range(0, SpawnableRooms.Count - 1);
                    pos = SpawnableRooms[num].RandomEntitySafeCellNoGarbage().position;
                }
                else
                {
                    pos = Singleton<BaseGameManager>.Instance.Ec.RandomCell(false, false, true).position;
                }
                LinkedSecretEyes = Instantiate(BasePlugin.AssetMan.Get<GameObject>("SecretEyes"), Singleton<BaseGameManager>.Instance.Ec.transform).GetComponent<SecretEyes>();
                LinkedSecretEyes.transform.localPosition = new Vector3(pos.x * 10f + 5f, 0f, pos.z * 10f + 5f);
                LinkedSecretEyes.LinkedSecretEyes = this;
                int success = 0;
                int tryTimes = 0;
                while (success != 1 && tryTimes < 20)
                {
                    success = 0;
                    foreach (var i in FindObjectsOfType<SecretEyes>())
                    {
                        if (i != LinkedSecretEyes && i != null)
                        {
                            if (Vector3.Distance(i.transform.position, LinkedSecretEyes.transform.position) <= 5f)
                            {
                                if (SpawnableRooms.Count > 0 && tryTimes < 15)
                                {
                                    int num = Random.Range(0, SpawnableRooms.Count - 1);
                                    pos = SpawnableRooms[num].RandomEntitySafeCellNoGarbage().position;
                                }
                                else
                                {
                                    pos = Singleton<BaseGameManager>.Instance.Ec.RandomCell(false, false, true).position;
                                }
                                LinkedSecretEyes.transform.localPosition = new Vector3(pos.x * 10f + 5f, 0f, pos.z * 10f + 5f);
                                success = 2;
                                break;
                            }
                        }
                    }
                    if (success != 2)
                    {
                        success = 1;
                    }
                    tryTimes++;
                }
                if (tryTimes >= 20)
                {
                    BasePlugin.LogStatic("Why I'm Failed In Place Linked Secret Eyes?", 2);
                }
            }
        }

        public void Disappear(bool yesorno = true)
        {
            if (yesorno && closed != null)
            {
                Renderer.sprite = closed;
            }
            else if (open != null)
            {
                Renderer.sprite = open;
            }
            StartCoroutine(Small());
        }

        internal IEnumerator Small()
        {
            var i = 1f;
            while (Renderer.transform.localScale.x > 0f)
            {
                Renderer.transform.localScale = Vector3.one * i;
                i -= Time.deltaTime;
                yield return null;
            }
            Destroy(gameObject);
            yield break;
        }

        public void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out PlayerManager playerManager) && canTeleport)
            {
                EntityTriggerEnter(playerManager.plm.Entity, other, true);
            }
        }

        public void EntityTriggerEnter(Entity otherEntity, Collider other, bool validCollision)
        {
            if (otherEntity.TryGetComponent(out PlayerManager playerManager) && canTeleport)
            {
                TeleportPlayer(playerManager);
            }
        }

        public void EntityTriggerStay(Entity otherEntity, Collider other, bool validCollision)
        { }

        public void EntityTriggerExit(Entity otherEntity, Collider other, bool validCollision)
        { }

        /*
        public void Update()
        {
            if (!canTeleport)
            {
                return;
            }
            (float, PlayerManager?) get = (114514f, null);
            foreach (var i in FindObjectsOfType<PlayerManager>())
            {
                if (i == null)
                {
                    continue;
                }
                float dis = Vector3.Distance(i.transform.position, transform.position);
                if (get.Item1 > dis)
                {
                    get.Item1 = dis;
                    get.Item2 = i;
                }
            }
            if (get.Item2 == null)
            {
                return;
            }
            else if (get.Item1 <= 3f)
            {
                TeleportPlayer(get.Item2);
            }
        }*/
    }
}
