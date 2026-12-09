using UnityEngine;
using UnityEngine.InputSystem;

public class Paddle : MonoBehaviour
{
    [SerializeField] private float speed = 7f;

    // Update is called once per frame
    void Update()
    {
        float movement = 0f;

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

        transform.position += new Vector3(
            0,
            movement * speed * Time.deltaTime,
            0);
    }
}
