using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class BallMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    public int speedBall = 4;
    private Transform t;
    float[] directions = { 3f, -3f };
    float[] directionsY = { 2f, -2f };

    // Start is called before the first frame update
    void Start()
    {
        t = GetComponent<Transform>();
        rb = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {

        if (transform.position == Vector3.zero)
        {
            rb.velocity = new Vector2(directions[Random.Range(0, directions.Length)], directionsY[Random.Range(0, directionsY.Length)]);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("triggerLeft") || collision.gameObject.CompareTag("triggerRight"))
        {
            transform.position = new Vector3 (0, 0, 0);
            
        }
    }
}
