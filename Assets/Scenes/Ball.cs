using System;
using UnityEngine;
using System.Collections;

public class Ball : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] GameManager gameManager;
    private Rigidbody2D rb;
    private Vector2 StartPosition;
    private bool resetting = false;
    private string ultimoRebote = "";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        Vector2 direction = new Vector2(1f, 0.5f).normalized;

        StartPosition = transform.position;

        Launchball(1);
    }

    void Launchball(int directionX)
    {
        float randomY = UnityEngine.Random.Range(-1f, 1f);
        if (Mathf.Abs(randomY) <4f)
        {
            randomY = UnityEngine.Random.Range(0, 2) == 0 ? -0.4f : 0.4f;
        }
        Vector2 direction = new Vector2(directionX, randomY).normalized;

        rb.linearVelocity = direction * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (resetting)
            return;

        if (other.gameObject.name == "Goal1")
        {
            gameManager.AddPlayerPoint();
            StartCoroutine(ResetBall(1));
        }
        else if (other.gameObject.name == "Goal2")
        {
            gameManager.AddBotPoint();
            StartCoroutine(ResetBall(-1));
        }
    }

    IEnumerator ResetBall(int directionX)
    {
        resetting = true;
        rb.linearVelocity = Vector2.zero;
        transform.position = StartPosition;
        yield return new WaitForSeconds(1f);
        Launchball(directionX);
        resetting = false;
    }

    public void ResetBall()
    {
        StopAllCoroutines();
        resetting = true;
        rb.linearVelocity = Vector2.zero;
        rb.position = StartPosition;
        StartCoroutine(ResetBall(1));
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Sonido cuando golpea una pared
        if (collision.gameObject.name == "TopWall" ||
            collision.gameObject.name == "BottomWall")
        {
            gameManager.SonidoPared();

            Vector2 normal = collision.GetContact(0).normal;
            Vector2 direction = rb.linearVelocity.normalized;

            if (Mathf.Abs(direction.y) < 0.4f)
            {
                direction.y = Mathf.Sign(normal.y) * 0.4f;
                direction.Normalize();
                rb.linearVelocity = direction * speed;
            }
        }
        // Sonido cuando golpea una paleta
        else
        {
            gameManager.SonidoPaddle();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
