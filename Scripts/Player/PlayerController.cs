using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
            input = Vector2.zero;

            if (Keyboard.current.wKey.isPressed)
                input.y += 1f;

            if (Keyboard.current.sKey.isPressed)
                input.y -= 1f;

            if (Keyboard.current.dKey.isPressed)
                input.x += 1f;

            if (Keyboard.current.aKey.isPressed)
                input.x -= 1f;
        }

        Vector3 direction = new Vector3(
            input.x,
            0f,
            input.y
        );

        if (direction.sqrMagnitude > 1f)
        {
            direction.Normalize();
        }

        transform.Translate(
            direction * moveSpeed * Time.deltaTime,
            Space.World
        );
    }
}