using UnityEngine;

public class GLPyramid : GLShape
{
    public float size = 1f;

    public override void Draw(Material mat)
    {
        float s = size;

        // Geometry points
        Vector3 top = new Vector3(0, s, 0);

        Vector3 a = new Vector3(-s, 0, -s);
        Vector3 b = new Vector3(s, 0, -s);
        Vector3 c = new Vector3(s, 0, s);
        Vector3 d = new Vector3(-s, 0, s);

        Begin(mat);

        // --- Base square ---
        GL.Vertex(TransformPoint(a)); GL.Vertex(TransformPoint(b));
        GL.Vertex(TransformPoint(b)); GL.Vertex(TransformPoint(c));
        GL.Vertex(TransformPoint(c)); GL.Vertex(TransformPoint(d));
        GL.Vertex(TransformPoint(d)); GL.Vertex(TransformPoint(a));

        // --- Sides ---
        GL.Vertex(TransformPoint(a)); GL.Vertex(TransformPoint(top));
        GL.Vertex(TransformPoint(b)); GL.Vertex(TransformPoint(top));
        GL.Vertex(TransformPoint(c)); GL.Vertex(TransformPoint(top));
        GL.Vertex(TransformPoint(d)); GL.Vertex(TransformPoint(top));

        End();
    }
}
