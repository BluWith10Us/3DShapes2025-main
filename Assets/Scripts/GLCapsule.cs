using UnityEngine;

public class GLCapsule : GLShape
{
    public float radius = 0.5f;
    public float height = 2f;     // full height including both hemispheres
    public int segments = 24;

    public override void Draw(Material mat)
    {
        float halfBody = (height * 0.5f) - radius;
        if (halfBody < 0) halfBody = 0;

        Begin(mat);

        // --- Cylinder body ---
        for (int i = 0; i < segments; i++)
        {
            float t1 = (float)i / segments * Mathf.PI * 2f;
            float t2 = (float)(i + 1) / segments * Mathf.PI * 2f;

            Vector3 p1 = new Vector3(Mathf.Cos(t1) * radius, -halfBody, Mathf.Sin(t1) * radius);
            Vector3 p2 = new Vector3(Mathf.Cos(t2) * radius, -halfBody, Mathf.Sin(t2) * radius);

            Vector3 p3 = new Vector3(Mathf.Cos(t1) * radius, halfBody, Mathf.Sin(t1) * radius);
            Vector3 p4 = new Vector3(Mathf.Cos(t2) * radius, halfBody, Mathf.Sin(t2) * radius);

            // bottom ring
            GL.Vertex(TransformPoint(p1)); GL.Vertex(TransformPoint(p2));
            GL.Vertex(TransformPoint(p1)); GL.Vertex(TransformPoint(p3));

            // top ring
            GL.Vertex(TransformPoint(p3)); GL.Vertex(TransformPoint(p4));

            // vertical
            GL.Vertex(TransformPoint(p1)); GL.Vertex(TransformPoint(p3));
        }

        // --- Top Hemisphere ---
        for (int lat = 0; lat < segments / 2; lat++)
        {
            float a1 = Mathf.PI * lat / segments;
            float a2 = Mathf.PI * (lat + 1) / segments;

            for (int lon = 0; lon < segments; lon++)
            {
                float t1 = lon * Mathf.PI * 2f / segments;
                float t2 = (lon + 1) * Mathf.PI * 2f / segments;

                Vector3 p1 = new Vector3(
                    Mathf.Cos(t1) * Mathf.Sin(a1),
                    halfBody + Mathf.Cos(a1),
                    Mathf.Sin(t1) * Mathf.Sin(a1)
                ) * radius;

                Vector3 p2 = new Vector3(
                    Mathf.Cos(t2) * Mathf.Sin(a1),
                    halfBody + Mathf.Cos(a1),
                    Mathf.Sin(t2) * Mathf.Sin(a1)
                ) * radius;

                Vector3 p3 = new Vector3(
                    Mathf.Cos(t1) * Mathf.Sin(a2),
                    halfBody + Mathf.Cos(a2),
                    Mathf.Sin(t1) * Mathf.Sin(a2)
                ) * radius;

                GL.Vertex(TransformPoint(p1)); GL.Vertex(TransformPoint(p2));
                GL.Vertex(TransformPoint(p1)); GL.Vertex(TransformPoint(p3));
            }
        }

        // --- Bottom Hemisphere ---
        for (int lat = 0; lat < segments / 2; lat++)
        {
            float a1 = Mathf.PI * lat / segments;
            float a2 = Mathf.PI * (lat + 1) / segments;

            for (int lon = 0; lon < segments; lon++)
            {
                float t1 = lon * Mathf.PI * 2f / segments;
                float t2 = (lon + 1) * Mathf.PI * 2f / segments;

                Vector3 p1 = new Vector3(
                    Mathf.Cos(t1) * Mathf.Sin(a1),
                    -halfBody - Mathf.Cos(a1),
                    Mathf.Sin(t1) * Mathf.Sin(a1)
                ) * radius;

                Vector3 p2 = new Vector3(
                    Mathf.Cos(t2) * Mathf.Sin(a1),
                    -halfBody - Mathf.Cos(a1),
                    Mathf.Sin(t2) * Mathf.Sin(a1)
                ) * radius;

                Vector3 p3 = new Vector3(
                    Mathf.Cos(t1) * Mathf.Sin(a2),
                    -halfBody - Mathf.Cos(a2),
                    Mathf.Sin(t1) * Mathf.Sin(a2)
                ) * radius;

                GL.Vertex(TransformPoint(p1)); GL.Vertex(TransformPoint(p2));
                GL.Vertex(TransformPoint(p1)); GL.Vertex(TransformPoint(p3));
            }
        }

        End();
    }
}
