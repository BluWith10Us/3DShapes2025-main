using UnityEngine;

public abstract class GLShape
{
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
}
