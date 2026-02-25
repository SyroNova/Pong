using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTwo : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 5f;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float move = Input.GetAxis("Vertical");
        if (Input.GetKey(KeyCode.W))
        {
            rb.velocity = new Vector2(0, speed * move);
        }
        if (Input.GetKey(KeyCode.S))
        {
            rb.velocity = new Vector2(0, speed * move);
        }
        if (move == 0)
        {
            rb.velocity = new Vector2(0, 0);
        }
    }
}
