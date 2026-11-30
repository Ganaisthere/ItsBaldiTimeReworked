using TMPro;
using UnityEngine;

namespace ItsBaldiTimeReworked.Effects
{
    public class TextOutline : MonoBehaviour
    {
        public static TextMeshProUGUI CreateOutline(TextMeshProUGUI orginal, Color outlineC, Color orginalC)
        {
            GameObject me_Obj = new GameObject("OutlineStuff");
            me_Obj.transform.SetParent(orginal.transform);
            me_Obj.transform.localScale = Vector3.one;
            me_Obj.transform.localPosition = Vector3.zero;

            var rectTransform = me_Obj.AddComponent<RectTransform>();
            rectTransform.anchoredPosition3D = Vector3.zero;
            rectTransform.anchorMax = Vector2.one * 0.5f;
            rectTransform.anchorMin = Vector2.one * 0.5f;
            rectTransform.pivot = Vector2.one * 0.5f;

            var textOutline = me_Obj.AddComponent<TextOutline>();
            textOutline.orginal = orginal;
            textOutline.outlines = new TextMeshProUGUI[8];
            textOutline.outlineColor = outlineC;

            for (int i = 0; i < 8; i++)
            {
                var copy = orginal.CopyAndCreate();
                copy.gameObject.name = $"OutLine ({i})";
                copy.transform.SetParent(me_Obj.transform);
                copy.color = outlineC;

                textOutline.outlines[i] = copy;
            }

            textOutline.outlines[0].rectTransform.anchoredPosition3D = new Vector3(1f, 0f, 0f);
            textOutline.outlines[1].rectTransform.anchoredPosition3D = new Vector3(1f, -1f, 0f);
            textOutline.outlines[2].rectTransform.anchoredPosition3D = new Vector3(0f, -1f, 0f);
            textOutline.outlines[3].rectTransform.anchoredPosition3D = new Vector3(-1f, -1f, 0f);
            textOutline.outlines[4].rectTransform.anchoredPosition3D = new Vector3(-1f, 0f, 0f);
            textOutline.outlines[5].rectTransform.anchoredPosition3D = new Vector3(-1f, 1f, 0f);
            textOutline.outlines[6].rectTransform.anchoredPosition3D = new Vector3(0f, 1f, 0f);
            textOutline.outlines[7].rectTransform.anchoredPosition3D = new Vector3(1f, 1f, 0f);

            var copy2 = orginal.CopyAndCreate();
            copy2.gameObject.name = "Main";
            copy2.transform.SetParent(me_Obj.transform);
            copy2.transform.localScale = Vector3.one;
            copy2.transform.localPosition = Vector3.zero;
            copy2.rectTransform.anchoredPosition3D = Vector3.zero;
            copy2.color = orginalC;
            copy2.transform.SetAsLastSibling();
            textOutline.main = copy2;

            return orginal;
        }

        public float x = 0f, y = 0f;
        public TextMeshProUGUI? orginal;
        public TextMeshProUGUI[]? outlines;
        public TextMeshProUGUI? main;

        public Color outlineColor;

        public void Update()
        {
            if (orginal == null || outlines == null || main == null)
            {
                return;
            }
            foreach (var i in outlines)
            {
                if (i == null)
                {
                    return;
                }
            }

            foreach (var i in outlines)
            {
                Vector3 oldAP3D = i.rectTransform.anchoredPosition3D;
                Other.Copy(orginal, i);
                i.rectTransform.anchoredPosition3D = oldAP3D;
                i.color = outlineColor;
                i.transform.localRotation = Quaternion.Euler(Vector3.zero);
            }

            Color oldColor = main.color;
            Other.Copy(orginal, main);
            main.rectTransform.anchoredPosition3D = Vector3.zero;
            main.color = oldColor;
            main.transform.localRotation = Quaternion.Euler(Vector3.zero);
        }
    }
}
