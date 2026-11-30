// [recovered] Coffee.UIEffect v3.0 (MIT, mob-sakai) - from the original ISIL (EffectAreaExtensions.txt)
using UnityEngine;
using UnityEngine.UI;

namespace Coffee.UIExtensions
{
    public enum EffectArea
    {
        RectTransform,
        Fit,
        Character,
    }

    public static class EffectAreaExtensions
    {
        static readonly Rect rectForCharacter = new Rect(0, 0, 1, 1);
        static readonly Vector2[] splitedCharacterPosition = { Vector2.up, Vector2.one, Vector2.right, Vector2.zero };

        public static Rect GetEffectArea(this EffectArea area, VertexHelper vh, Rect rectangle, float aspectRatio = -1)
        {
            Rect rect = default(Rect);
            switch (area)
            {
                case EffectArea.RectTransform:
                    rect = rectangle;
                    break;
                case EffectArea.Character:
                    rect = rectForCharacter;
                    break;
                case EffectArea.Fit:
                {
                    UIVertex vertex = default(UIVertex);
                    float xMin = float.MaxValue, yMin = float.MaxValue;
                    float xMax = float.MinValue, yMax = float.MinValue;
                    for (int i = 0; i < vh.currentVertCount; i++)
                    {
                        vh.PopulateUIVertex(ref vertex, i);
                        float x = vertex.position.x, y = vertex.position.y;
                        xMin = Mathf.Min(xMin, x);
                        yMin = Mathf.Min(yMin, y);
                        xMax = Mathf.Max(xMax, x);
                        yMax = Mathf.Max(yMax, y);
                    }
                    rect.Set(xMin, yMin, xMax - xMin, yMax - yMin);
                    break;
                }
                default:
                    rect = rectangle;
                    break;
            }

            if (0 < aspectRatio)
            {
                if (rect.width < rect.height)
                    rect.width = rect.height * aspectRatio;
                else
                    rect.height = rect.width / aspectRatio;
            }
            return rect;
        }

        public static void GetNormalizedFactor(this EffectArea area, int index, Matrix2x3 matrix, Vector2 position, bool isText, out Vector2 nomalizedPos)
        {
            if (isText && area == EffectArea.Character)
                nomalizedPos = matrix * splitedCharacterPosition[(index + 3) % 4];
            else
                nomalizedPos = matrix * position;
        }
    }
}
