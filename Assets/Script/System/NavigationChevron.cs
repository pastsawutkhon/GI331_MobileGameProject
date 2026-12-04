using UnityEngine;
using UnityEngine.UI;

namespace Solution
{
    public sealed class NavigationChevron : MaskableGraphic
    {
        [SerializeField] private bool pointsRight;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect = GetPixelAdjustedRect();
            float size = Mathf.Min(rect.width, rect.height) * 0.25f;
            float x = pointsRight ? size : -size;
            Vector2 c = rect.center;
            mesh.AddVert(c + new Vector2(-0.60f * x, size), color, Vector2.zero);
            mesh.AddVert(c + new Vector2(0.67f * x, 0), color, Vector2.zero);
            mesh.AddVert(c + new Vector2(-0.60f * x, -size), color, Vector2.zero);
            mesh.AddVert(c + new Vector2(-0.84f * x, -0.70f * size), color, Vector2.zero);
            mesh.AddVert(c + new Vector2(0.04f * x, 0), color, Vector2.zero);
            mesh.AddVert(c + new Vector2(-0.84f * x, 0.70f * size), color, Vector2.zero);
            mesh.AddTriangle(0, 1, 4);
            mesh.AddTriangle(0, 4, 5);
            mesh.AddTriangle(1, 2, 3);
            mesh.AddTriangle(1, 3, 4);
        }
    }
}
