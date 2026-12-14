using System;
using UnityEngine;
using System.Collections;

public class Bot : MonoBehaviour
{
    [SerializeField] private Transform ball;
    [SerializeField] private Rigidbody2D RBball;
    [SerializeField] private  float limitY = 3.5f;
    private float speed;
    private float Delay;
    private float Error;
    private float rTime;
    private float targetY;


    public void SetDifficulty(int round)
    {
        switch (round)
        {
            case 1:
                speed = 2.5f;
                Delay = 0.8f;
                Error = 1.5f;
                break;

            case 2:
                speed = 3.5f;
                Delay = 0.5f;
                Error = 0.8f;
                break;

            case 3:
                speed = 4.5f;
                Delay = 0.3f;
                Error = 0.5f;
                break;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetDifficulty(1);
        targetY = transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        if (ball == null || RBball == null)
            return;
        rTime -= Time.deltaTime;
        if (rTime <= 0)
        {
            targetY = ball.position.y + UnityEngine.Random.Range(-Error, Error);
            rTime = Delay;
        }

        Vector3 position = transform.position;
        position.y = Mathf.MoveTowards(position.y, targetY, speed * Time.deltaTime);
        position.y = Mathf.Clamp(position.y, -limitY,  limitY);
        transform.position = position;

        
    }
}
