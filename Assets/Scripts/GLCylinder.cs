using UnityEngine;

public class GLCylinder : GLShape
{
    public float radius = 1f;
    public float height = 2f;
    public int segments = 24;

    public override void Draw(Material mat)
    {
        float halfH = height * 0.5f;

        Begin(mat);

        for (int i = 0; i < segments; i++)
        {
            float t1 = (float)i / segments * Mathf.PI * 2f;
            float t2 = (float)(i + 1) / segments * Mathf.PI * 2f;

            Vector3 p1 = new Vector3(Mathf.Cos(t1) * radius, -halfH, Mathf.Sin(t1) * radius);
            Vector3 p2 = new Vector3(Mathf.Cos(t2) * radius, -halfH, Mathf.Sin(t2) * radius);

            Vector3 p3 = new Vector3(Mathf.Cos(t1) * radius, halfH, Mathf.Sin(t1) * radius);
            Vector3 p4 = new Vector3(Mathf.Cos(t2) * radius, halfH, Mathf.Sin(t2) * radius);

            // Bottom circle
            GL.Vertex(p1); GL.Vertex(p2);

            // Top circle
            GL.Vertex(p3); GL.Vertex(p4);

            // Vertical lines
            GL.Vertex(p1); GL.Vertex(p3);
        }

        End();
    }
}
