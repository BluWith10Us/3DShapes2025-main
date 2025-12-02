using UnityEngine;

public class GLSphere : GLShape
{
    public float radius = 1f;
    public int segments = 24;

    public override void Draw(Material mat)
    {
        Begin(mat);

        // --- XY circle ---
        for (int i = 0; i < segments; i++)
        {
            float t1 = i * Mathf.PI * 2f / segments;
            float t2 = (i + 1) * Mathf.PI * 2f / segments;

            Vector3 p1 = new Vector3(Mathf.Cos(t1) * radius, Mathf.Sin(t1) * radius, 0);
            Vector3 p2 = new Vector3(Mathf.Cos(t2) * radius, Mathf.Sin(t2) * radius, 0);

            GL.Vertex(TransformPoint(p1));
            GL.Vertex(TransformPoint(p2));
        }

        // --- XZ circle ---
        for (int i = 0; i < segments; i++)
        {
            float t1 = i * Mathf.PI * 2f / segments;
            float t2 = (i + 1) * Mathf.PI * 2f / segments;

            Vector3 p1 = new Vector3(Mathf.Cos(t1) * radius, 0, Mathf.Sin(t1) * radius);
            Vector3 p2 = new Vector3(Mathf.Cos(t2) * radius, 0, Mathf.Sin(t2) * radius);

            GL.Vertex(TransformPoint(p1));
            GL.Vertex(TransformPoint(p2));
        }

        // --- YZ circle ---
        for (int i = 0; i < segments; i++)
        {
            float t1 = i * Mathf.PI * 2f / segments;
            float t2 = (i + 1) * Mathf.PI * 2f / segments;

            Vector3 p1 = new Vector3(0, Mathf.Cos(t1) * radius, Mathf.Sin(t1) * radius);
            Vector3 p2 = new Vector3(0, Mathf.Cos(t2) * radius, Mathf.Sin(t2) * radius);

            GL.Vertex(TransformPoint(p1));
            GL.Vertex(TransformPoint(p2));
        }

        End();
    }
}
