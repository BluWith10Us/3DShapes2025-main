using UnityEngine;

public class CubeController : MonoBehaviour
{
    public float gravity = -9.8f;
    public float velocity = 0f;
    public float jumpForce = 5f;
    public GLCube cubeVisual;

    public GLPlatform platform;

    private void Update()
    {
        // Jump
        if (Input.GetKeyDown(KeyCode.Space))
        {
            velocity = jumpForce;
        }

        // Apply gravity
        velocity += gravity * Time.deltaTime;

        // Move cube
        transform.position += new Vector3(0, velocity * Time.deltaTime, 0);

        // Collision check
        if (IsCollidingWithPlatform())
        {
            cubeVisual.color = Color.green;
            transform.position = new Vector3(
                transform.position.x,
                platform.transform.position.y + platform.halfSize.y + cubeVisual.size,
                transform.position.z
            );
            velocity = 0;
        }
        else
        {
            cubeVisual.color = Color.white;
        }
    }

    private bool IsCollidingWithPlatform()
    {
        float cubeBottom = transform.position.y - cubeVisual.size;
        float platTop = platform.transform.position.y + platform.halfSize.y;

        bool horizontal =
            Mathf.Abs(transform.position.x - platform.transform.position.x) < platform.halfSize.x &&
            Mathf.Abs(transform.position.z - platform.transform.position.z) < platform.halfSize.z;

        return cubeBottom <= platTop && horizontal;
    }
}
