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

    void Update()
    {
        float rotSpeed = 30f;

        // --- Pyramid ---
        pyramid.rotationEuler.x += rotSpeed * Time.deltaTime;
        pyramid.rotationEuler.y += rotSpeed * Time.deltaTime;
        pyramid.rotationEuler.z += rotSpeed * Time.deltaTime;   // keep your Z rotation

        // --- Cylinder ---
        cylinder.rotationEuler.x += rotSpeed * Time.deltaTime;
        cylinder.rotationEuler.y += rotSpeed * Time.deltaTime;
        cylinder.rotationEuler.z += rotSpeed * Time.deltaTime;

        // --- Box / Rectangular Column ---
        boxColumn.rotationEuler.x += rotSpeed * Time.deltaTime;
        boxColumn.rotationEuler.y += rotSpeed * Time.deltaTime;
        boxColumn.rotationEuler.z += rotSpeed * Time.deltaTime;

        // --- Sphere ---
        sphere.rotationEuler.x += rotSpeed * Time.deltaTime;
        sphere.rotationEuler.y += rotSpeed * Time.deltaTime;
        sphere.rotationEuler.z += rotSpeed * Time.deltaTime;

        // --- Capsule ---
        capsule.rotationEuler.x += rotSpeed * Time.deltaTime;
        capsule.rotationEuler.y += rotSpeed * Time.deltaTime;
        capsule.rotationEuler.z += rotSpeed * Time.deltaTime;
    }


}
