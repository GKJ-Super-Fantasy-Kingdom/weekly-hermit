using UnityEngine;
using UnityEngine.UI;

namespace WeeklyHermit
{
    internal sealed class RecruitCardOutline : MaskableGraphic
    {
        // Perimeter of the native card2 frame, in source pixels. Its normal,
        // highlighted and selected sprites share this nine-sliced silhouette.
        private static readonly Vector2[] Corner =
        {
            new Vector2(0, 5), new Vector2(1, 5), new Vector2(1, 3),
            new Vector2(2, 3), new Vector2(2, 2), new Vector2(3, 2),
            new Vector2(3, 1), new Vector2(5, 1), new Vector2(5, 0)
        };
        private static readonly Color32 DarkEdge = new Color32(6, 6, 8, 255);
        private readonly Vector2[] perimeter = new Vector2[4 * Corner.Length];
        [SerializeField] private Image frame;

        internal static bool Supports(Image image)
        {
            if (!image || image.type != Image.Type.Sliced) return false;
            string name = image.sprite?.name;
            return name == "card2" || name == "card2highlight" || name == "card2selected";
        }

        internal static RecruitCardOutline Create(Image frame)
        {
            var gameObject = new GameObject("Recruit Outline", typeof(RectTransform));
            var rect = (RectTransform)gameObject.transform;
            rect.SetParent(frame.transform, false);
            rect.SetAsFirstSibling();
            rect.pivot = frame.rectTransform.pivot;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var outline = gameObject.AddComponent<RecruitCardOutline>();
            outline.frame = frame;
            outline.raycastTarget = false;
            outline.enabled = false;
            return outline;
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (!Supports(frame)) return;
            float pixel = 1f / (frame.pixelsPerUnit * frame.pixelsPerUnitMultiplier);
            Rect rect = GetPixelAdjustedRect();
            // Transparent margins of the original sprite before slicing.
            float left = rect.xMin + 4 * pixel;
            float right = rect.xMax - 3 * pixel;
            float bottom = rect.yMin + 2 * pixel;
            float top = rect.yMax;
            if (right - left <= 10 * pixel || top - bottom <= 10 * pixel) return;

            AddCorner(0, left, top, pixel, -pixel);
            AddCorner(1, right, top, -pixel, -pixel);
            AddCorner(2, right, bottom, -pixel, pixel);
            AddCorner(3, left, bottom, pixel, pixel);

            // The native selected sprite turns its outermost dark pixels white.
            // Retain a pixel of dark trim under the new white stroke in all states.
            for (int i = 0; i < perimeter.Length; i++)
            {
                int previous = (i + perimeter.Length - 1) % perimeter.Length;
                int next = (i + 1) % perimeter.Length;
                int following = (i + 2) % perimeter.Length;
                Vector2 a = perimeter[i], b = perimeter[next];
                Vector2 outward = OuterNormal(a, b);
                Vector2 stepA = pixel * (OuterNormal(perimeter[previous], a) + outward);
                Vector2 stepB = pixel * (outward + OuterNormal(b, perimeter[following]));
                AddQuad(mesh, a, b, b + stepB, a + stepA, Color.white);
                AddQuad(mesh, b, a, a - stepA, b - stepB, DarkEdge);
            }
        }

        private static void AddQuad(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color32 color)
        {
            int start = mesh.currentVertCount;
            mesh.AddVert(a, color, Vector2.zero);
            mesh.AddVert(b, color, Vector2.zero);
            mesh.AddVert(c, color, Vector2.zero);
            mesh.AddVert(d, color, Vector2.zero);
            mesh.AddTriangle(start, start + 1, start + 2);
            mesh.AddTriangle(start, start + 2, start + 3);
        }

        private void AddCorner(int index, float x, float y, float scaleX, float scaleY)
        {
            for (int i = 0; i < Corner.Length; i++)
            {
                Vector2 point = Corner[index % 2 == 0 ? i : Corner.Length - 1 - i];
                perimeter[index * Corner.Length + i] = new Vector2(x + scaleX * point.x, y + scaleY * point.y);
            }
        }

        private static Vector2 OuterNormal(Vector2 a, Vector2 b)
        {
            Vector2 edge = (b - a).normalized;
            return new Vector2(-edge.y, edge.x);
        }
    }
}
