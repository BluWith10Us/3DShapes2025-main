using UnityEngine;

public class GLBoxColumn : GLShape
{
    public Vector3 size = new Vector3(1, 1, 1);

    public override void Draw(Material mat)
    {
        Vector3 s = size * 0.5f;

        Vector3 a = new Vector3(-s.x, -s.y, -s.z);
        Vector3 b = new Vector3(s.x, -s.y, -s.z);
        Vector3 c = new Vector3(s.x, -s.y, s.z);
        Vector3 d = new Vector3(-s.x, -s.y, s.z);

        Vector3 e = a + Vector3.up * size.y;
        Vector3 f = b + Vector3.up * size.y;
        Vector3 g = c + Vector3.up * size.y;
        Vector3 h = d + Vector3.up * size.y;

        Begin(mat);

        // Bottom
        GL.Vertex(a); GL.Vertex(b);
        GL.Vertex(b); GL.Vertex(c);
        GL.Vertex(c); GL.Vertex(d);
        GL.Vertex(d); GL.Vertex(a);

        // Top
        GL.Vertex(e); GL.Vertex(f);
        GL.Vertex(f); GL.Vertex(g);
        GL.Vertex(g); GL.Vertex(h);
        GL.Vertex(h); GL.Vertex(e);

        // Sides
        GL.Vertex(a); GL.Vertex(e);
        GL.Vertex(b); GL.Vertex(f);
        GL.Vertex(c); GL.Vertex(g);
        GL.Vertex(d); GL.Vertex(h);

        End();
    }
}
