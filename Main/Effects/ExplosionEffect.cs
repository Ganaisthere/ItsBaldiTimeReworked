using MTM101BaldAPI.AssetTools;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ItsBaldiTimeReworked.Effects
{
    internal class ExplosionEffect : MonoBehaviour
    {
        public static readonly List<Sprite> ExplosionSprites = new List<Sprite>()
        {
            AssetFinder.FindOfTypeWithName<Sprite>("Explostion_Sheet_0", true),
            AssetFinder.FindOfTypeWithName<Sprite>("Explostion_Sheet_1", true),
            AssetFinder.FindOfTypeWithName<Sprite>("Explostion_Sheet_2", true),
            AssetFinder.FindOfTypeWithName<Sprite>("Explostion_Sheet_3", true),
            AssetFinder.FindOfTypeWithName<Sprite>("Explostion_Sheet_4", true),
            AssetFinder.FindOfTypeWithName<Sprite>("Explostion_Sheet_5", true),
            AssetFinder.FindOfTypeWithName<Sprite>("Explostion_Sheet_6", true),
            AssetFinder.FindOfTypeWithName<Sprite>("Explostion_Sheet_7", true),
            AssetFinder.FindOfTypeWithName<Sprite>("Explostion_Sheet_8", true),
            AssetFinder.FindOfTypeWithName<Sprite>("Explostion_Sheet_9", true),
            AssetFinder.FindOfTypeWithName<Sprite>("Explostion_Sheet_10", true),
            AssetFinder.FindOfTypeWithName<Sprite>("Explostion_Sheet_11", true)
        };

        public static void CreateEffect(Vector3 pos, bool isOverlay = false)
        {
            GameObject spriteRendererObj = new GameObject("ExplosionEffect");
            spriteRendererObj.transform.position = pos;
            spriteRendererObj.transform.localScale = Vector3.one;
            //spriteRendererObj.transform.SetAsFirstSibling();
            if (isOverlay)
            {
                spriteRendererObj.layer = LayerMask.NameToLayer("Overlay");
            }
            else
            {
                spriteRendererObj.layer = LayerMask.NameToLayer("Billboard");
            }
            SpriteRenderer spriteRenderer = spriteRendererObj.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = ExplosionSprites[0];
            spriteRenderer.drawMode = default;
            spriteRenderer.color = Color.white;

            spriteRendererObj.AddComponent<ExplosionEffect>();
        }

        internal void Start()
        {
            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(BasePlugin.AssetMan.Get<SoundObject>("BT_Explosion"));
            StartCoroutine(Animate(gameObject));
        }

        internal IEnumerator Animate(GameObject gameObject)
        {
            float timer = 0f;
            SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
            while (timer < 1.2f)
            {
                int i = 0;
                while (i < 12)
                {
                    spriteRenderer.transform.LookAt(Singleton<CoreGameManager>.Instance.GetPlayer(0).transform);
                    if ((timer * 10f) < (i + 1f))
                    {
                        spriteRenderer.sprite = ExplosionSprites[i];
                        break;
                    }
                    i += 1;
                }
                timer += Time.deltaTime;
                yield return null;
            }
            Destroy(gameObject);
            yield break;
        }
    }
}
