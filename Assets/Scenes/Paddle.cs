using UnityEngine;
using UnityEngine.InputSystem;

public class Paddle : MonoBehaviour
{
    [SerializeField] private float speed = 7f;
    [SerializeField] private float limitY = 3.5f;

    private Rigidbody2D rb;
    private float movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        movement = 0f;

        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
        {
            movement = 1f;
        }

        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
        {
            movement = -1f;
        }

        
    }

    void FixedUpdate()
    {
        Vector2 newPosition = rb.position + Vector2.up * movement * speed * Time.fixedDeltaTime;
        newPosition.y = Mathf.Clamp(newPosition.y, -limitY, limitY);
        rb.MovePosition(newPosition);
    }
}
