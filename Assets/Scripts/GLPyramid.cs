using UnityEngine;

public class GLPyramid : GLShape
{
    public float size = 1f;

    public override void Draw(Material mat)
    {
        float s = size;
        Vector3 top = new Vector3(0, s, 0);

        Vector3 a = new Vector3(-s, 0, -s);
        Vector3 b = new Vector3(s, 0, -s);
        Vector3 c = new Vector3(s, 0, s);
        Vector3 d = new Vector3(-s, 0, s);

        Begin(mat);

        // Base square
        GL.Vertex(a); GL.Vertex(b);
        GL.Vertex(b); GL.Vertex(c);
        GL.Vertex(c); GL.Vertex(d);
        GL.Vertex(d); GL.Vertex(a);

        // Sides
        GL.Vertex(a); GL.Vertex(top);
        GL.Vertex(b); GL.Vertex(top);
        GL.Vertex(c); GL.Vertex(top);
        GL.Vertex(d); GL.Vertex(top);

        End();
    }
}
