using UnityEngine;

public abstract class GLShape
{
    public Vector3 position = Vector3.zero;

    // NEW — full 3-axis rotation support
    public Vector3 rotationEuler = Vector3.zero;
    protected Quaternion Rotation => Quaternion.Euler(rotationEuler);

    public abstract void Draw(Material mat);

    protected void Begin(Material mat)
    {
        mat.SetPass(0);
        GL.Begin(GL.LINES);
    }

    protected void End()
    {
        GL.End();
    }

    // Apply rotation + position to any vertex
    protected Vector3 TransformPoint(Vector3 v)
    {
        return Rotation * v + position;
    }
}
