using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace ItsBaldiTimeReworked.OtherStuff
{
    public class Flash : MonoBehaviour
    {
        public static void Create(Color color, float timerMax = 1f)
        {
            if (Singleton<CoreGameManager>.Instance == null)
            {
                return;
            }
            var rawImage = new GameObject("Flash").AddComponent<RawImage>();
            rawImage.transform.SetParent(Singleton<CoreGameManager>.Instance.GetHud(0).transform);
            rawImage.transform.SetAsFirstSibling();
            rawImage.transform.localScale = Vector3.one * 17f;
            rawImage.rectTransform.anchorMax = Vector2.one;
            rawImage.rectTransform.anchoredPosition3D = Vector3.zero;
            rawImage.rectTransform.anchorMin = Vector2.zero;
            rawImage.color = color;
            var me = rawImage.gameObject.AddComponent<Flash>();
            me.image = rawImage;
            me.timerMax = timerMax;
        }

        public RawImage? image;
        public float timerMax = 1f;

        public void Start()
        {
            StartCoroutine(Enumerator());
        }

        public IEnumerator Enumerator()
        {
            float timer = 0f;
            while (timer < timerMax && image != null)
            {
                image.color = new Color(image.color.r, image.color.g, image.color.b, 1f - timer / timerMax);
                timer += Time.deltaTime;
                yield return null;
            }
            Destroy(gameObject);
            yield break;
        }
    }
}
