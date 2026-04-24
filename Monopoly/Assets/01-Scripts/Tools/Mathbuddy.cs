using UnityEngine;
using UnityEngine.Rendering;

namespace Mathbuddy
{
    public static class FloatValues
    {
        public const float labda = 1e-5f;
    }
    
    public static class Meshing
    {
        public static Mesh GetRect(Vector2 size, bool centered, Color col)
        {
            Vector3[] vertices;
            Color[] colors = new[] {col, col, col, col};
            if (centered) {
                Vector2 hSize = size / 2f;
                vertices = new[] {
                    new Vector3(-hSize.x, 0f, -hSize.y), new Vector3(-hSize.x, 0f, hSize.y),
                    new Vector3(hSize.x, 0f, -hSize.y), new Vector3(hSize.x, 0f, hSize.y)
                };
            }
            else {
                vertices = new[] {
                    new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, size.y),
                    new Vector3(size.x, 0f, 0f), new Vector3(size.x, 0f, size.y)
                };
            }

            ushort[] indices = new ushort[] {0, 1, 2, 2, 1, 3};

            Mesh m = new Mesh();
            m.vertices = vertices;
            m.indexFormat = IndexFormat.UInt16;
            m.colors = colors;
            m.SetIndices(indices, MeshTopology.Triangles, 0);
            
            return m;
        }
    }
}
