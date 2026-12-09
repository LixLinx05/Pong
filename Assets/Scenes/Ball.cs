using System;
using UnityEngine;
using System.Collections;

public class Ball : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    private Rigidbody2D rb;
    private Vector2 StartPosition;
    private bool resetting = false;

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
        Vector2 direction = new Vector2(directionX, UnityEngine.Random.Range(-0.5f, 0.5f)).normalized;

        rb.linearVelocity = direction * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (resetting)
            return;

        if (other.gameObject.name == "Goal1")
        {
            StartCoroutine(ResetBall(1));
        }
        else if (other.gameObject.name == "Goal2")
        {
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
    // Update is called once per frame
    void Update()
    {
        
    }
}
