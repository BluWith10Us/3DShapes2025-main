using UnityEngine;

public class GLCube : MonoBehaviour
{
    public Material mat;
    public float size = 1f;
    public Color color = Color.white;

    private void OnRenderObject()
    {
        if (!mat) return;

        mat.color = color;   
        mat.SetPass(0);

        GL.PushMatrix();
        GL.MultMatrix(transform.localToWorldMatrix);

        GL.Begin(GL.LINES);

        float s = size;
        Vector3[] v = new Vector3[]
        {
            new Vector3(-s,-s,-s),
            new Vector3( s,-s,-s),
            new Vector3( s, s,-s),
            new Vector3(-s, s,-s),
            new Vector3(-s,-s, s),
            new Vector3( s,-s, s),
            new Vector3( s, s, s),
            new Vector3(-s, s, s)
        };

        DrawEdge(v[0], v[1]); DrawEdge(v[1], v[2]);
        DrawEdge(v[2], v[3]); DrawEdge(v[3], v[0]);
        DrawEdge(v[4], v[5]); DrawEdge(v[5], v[6]);
        DrawEdge(v[6], v[7]); DrawEdge(v[7], v[4]);
        DrawEdge(v[0], v[4]); DrawEdge(v[1], v[5]);
        DrawEdge(v[2], v[6]); DrawEdge(v[3], v[7]);

        GL.End();
        GL.PopMatrix();
    }

    void DrawEdge(Vector3 a, Vector3 b)
    {
        GL.Vertex(a);
        GL.Vertex(b);
    }
}
