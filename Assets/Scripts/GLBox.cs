using UnityEngine;

public class GLBoxColumn : GLShape
{
    public Vector3 size = new Vector3(1, 1, 1);

    public override void Draw(Material mat)
    {
        Vector3 s = size * 0.5f;

        // Bottom vertices
        Vector3 a = new Vector3(-s.x, -s.y, -s.z);
        Vector3 b = new Vector3(s.x, -s.y, -s.z);
        Vector3 c = new Vector3(s.x, -s.y, s.z);
        Vector3 d = new Vector3(-s.x, -s.y, s.z);

        // Top vertices
        Vector3 e = a + Vector3.up * size.y;
        Vector3 f = b + Vector3.up * size.y;
        Vector3 g = c + Vector3.up * size.y;
        Vector3 h = d + Vector3.up * size.y;

        Begin(mat);

        // --- Bottom ---
        GL.Vertex(TransformPoint(a)); GL.Vertex(TransformPoint(b));
        GL.Vertex(TransformPoint(b)); GL.Vertex(TransformPoint(c));
        GL.Vertex(TransformPoint(c)); GL.Vertex(TransformPoint(d));
        GL.Vertex(TransformPoint(d)); GL.Vertex(TransformPoint(a));

        // --- Top ---
        GL.Vertex(TransformPoint(e)); GL.Vertex(TransformPoint(f));
        GL.Vertex(TransformPoint(f)); GL.Vertex(TransformPoint(g));
        GL.Vertex(TransformPoint(g)); GL.Vertex(TransformPoint(h));
        GL.Vertex(TransformPoint(h)); GL.Vertex(TransformPoint(e));

        // --- Sides ---
        GL.Vertex(TransformPoint(a)); GL.Vertex(TransformPoint(e));
        GL.Vertex(TransformPoint(b)); GL.Vertex(TransformPoint(f));
        GL.Vertex(TransformPoint(c)); GL.Vertex(TransformPoint(g));
        GL.Vertex(TransformPoint(d)); GL.Vertex(TransformPoint(h));

        End();
    }
}
