using UnityEngine;

public class GLSphere : GLShape
{
    public float radius = 1f;
    public int segments = 24;

    public override void Draw(Material mat)
    {
        Begin(mat);

        // XY circle
        for (int i = 0; i < segments; i++)
        {
            float t1 = i * Mathf.PI * 2f / segments;
            float t2 = (i + 1) * Mathf.PI * 2f / segments;

            GL.Vertex(new Vector3(Mathf.Cos(t1) * radius, Mathf.Sin(t1) * radius, 0));
            GL.Vertex(new Vector3(Mathf.Cos(t2) * radius, Mathf.Sin(t2) * radius, 0));
        }

        // XZ circle
        for (int i = 0; i < segments; i++)
        {
            float t1 = i * Mathf.PI * 2f / segments;
            float t2 = (i + 1) * Mathf.PI * 2f / segments;

            GL.Vertex(new Vector3(Mathf.Cos(t1) * radius, 0, Mathf.Sin(t1) * radius));
            GL.Vertex(new Vector3(Mathf.Cos(t2) * radius, 0, Mathf.Sin(t2) * radius));
        }

        // YZ circle
        for (int i = 0; i < segments; i++)
        {
            float t1 = i * Mathf.PI * 2f / segments;
            float t2 = (i + 1) * Mathf.PI * 2f / segments;

            GL.Vertex(new Vector3(0, Mathf.Cos(t1) * radius, Mathf.Sin(t1) * radius));
            GL.Vertex(new Vector3(0, Mathf.Cos(t2) * radius, Mathf.Sin(t2) * radius));
        }

        End();
    }
}
