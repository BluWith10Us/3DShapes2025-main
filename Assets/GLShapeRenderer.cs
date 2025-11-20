using UnityEngine;

public class GLShapeRenderer : MonoBehaviour
{
    public Material lineMaterial;

    [Header("Shape Toggles")]
    public bool drawPyramid = true;
    public bool drawCylinder = true;
    public bool drawBox = true;
    public bool drawSphere = true;
    public bool drawCapsule = true;

    [Header("Shape Instances")]
    public GLPyramid pyramid = new GLPyramid();
    public GLCylinder cylinder = new GLCylinder();
    public GLBoxColumn boxColumn = new GLBoxColumn();
    public GLSphere sphere = new GLSphere();
    public GLCapsule capsule = new GLCapsule();

    void OnRenderObject()
    {
        if (lineMaterial == null) return;

        if (drawPyramid) pyramid.Draw(lineMaterial);
        if (drawCylinder) cylinder.Draw(lineMaterial);
        if (drawBox) boxColumn.Draw(lineMaterial);
        if (drawSphere) sphere.Draw(lineMaterial);
        if (drawCapsule) capsule.Draw(lineMaterial);
    }
}
