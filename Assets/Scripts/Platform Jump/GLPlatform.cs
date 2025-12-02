using UnityEngine;

public class GLPlatform : MonoBehaviour
{
    public Material mat;
    public Vector3 halfSize = new Vector3(5f, 0.5f, 5f);

    private void OnRenderObject()
    {
        if (mat == null) return;
        mat.SetPass(0);
        GL.PushMatrix();
        GL.Begin(GL.LINES);
        GL.Color(Color.white);

        Vector3 p = transform.position;

        Vector3[] v = new Vector3[]
        {
            p + new Vector3(-halfSize.x, -halfSize.y, -halfSize.z),
            p + new Vector3( halfSize.x, -halfSize.y, -halfSize.z),
            p + new Vector3( halfSize.x,  halfSize.y, -halfSize.z),
            p + new Vector3(-halfSize.x,  halfSize.y, -halfSize.z),

            p + new Vector3(-halfSize.x, -halfSize.y,  halfSize.z),
            p + new Vector3( halfSize.x, -halfSize.y,  halfSize.z),
            p + new Vector3( halfSize.x,  halfSize.y,  halfSize.z),
            p + new Vector3(-halfSize.x,  halfSize.y,  halfSize.z)
        };

        void Edge(int a, int b) { GL.Vertex(v[a]); GL.Vertex(v[b]); }

        Edge(0, 1); Edge(1, 2); Edge(2, 3); Edge(3, 0);
        Edge(4, 5); Edge(5, 6); Edge(6, 7); Edge(7, 4);
        Edge(0, 4); Edge(1, 5); Edge(2, 6); Edge(3, 7);

        GL.End();
        GL.PopMatrix();
    }
}
