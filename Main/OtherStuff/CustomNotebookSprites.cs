using MTM101BaldAPI.AssetTools;
using UnityEngine;

namespace ItsBaldiTimeReworked.OtherStuff
{
    public class CustomNotebookSprites : MonoBehaviour
    {
        public SpriteRenderer? renderer;
        public string key = "BT_NotebookJohnAnim_Sheet_";
        public float timer = 0f;

        public void Awake()
        {
            gameObject.layer = LayerMask.NameToLayer("Billboard");
            transform.localScale = Vector3.one;
            transform.localPosition = Vector3.zero;

            if (!gameObject.TryGetComponent<SpriteRenderer>(out _))
            {
                gameObject.AddComponent<SpriteRenderer>();
            }
            renderer = gameObject.GetComponent<SpriteRenderer>();
            renderer.material = AssetFinder.FindOfTypeWithName<Material>("SpriteStandard_Billboard", true);

            key = "BT_NotebookJohnAnim_Sheet_";
            timer = 0f;

            gameObject.SetActive(false);
        }

        public void Update()
        {
            timer += Time.deltaTime;
            if (timer > 1f)
            {
                timer %= 1f;
            }
            int i = (int)(timer % 1f * 16f);
            if (i >= 16)
            {
                i = 15;
            }
            if (i >= 8)
            {
                i = 15 - i;
            }
            Sprite sprite = BasePlugin.AssetMan.Get<Sprite>(key + i.ToString());
            if (renderer != null && sprite != null)
            {
                renderer.sprite = sprite;
            }
        }

        public static void AllWarNotebookSprites()
        {
            foreach (var i in FindObjectsOfType<CustomNotebookSprites>(true))
            {
                i.key = "BT_NotebookBombAnim_Sheet_";
                i.gameObject.SetActive(false);
                if (i.transform.parent.Find("ItemSprite").gameObject.activeSelf)
                {
                    i.transform.parent.Find("ItemSprite").gameObject.SetActive(false);
                    i.gameObject.SetActive(true);
                }
            }
        }
    }
}
