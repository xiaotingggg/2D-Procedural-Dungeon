using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingWall : MonoBehaviour
{

    public Vector3 moveDirection = Vector3.up; // Vector3.up for vertical Vector3.right for right left
    public float moveDistance = 5f;
    public float moveSpeed = 2f;
    public bool pingPong = true; // if true, goes back and forth

    private Vector3 startPos;
    private Vector3 endPos;
    
    void Start()
    {
        startPos = transform.position;
        endPos = startPos + moveDirection.normalized * moveDistance;
    }

    
    void Update()
    {
        if (pingPong)
        {
            float t = Mathf.PingPong(Time.time * moveSpeed, 1f);
            transform.position = Vector3.Lerp(startPos, endPos, t);
        }
        else
        {
            // One-way motion
            transform.position = Vector3.MoveTowards(transform.position, endPos, moveSpeed * Time.deltaTime);
        }
    }
}
