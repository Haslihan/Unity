using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;

public class Player : MonoBehaviour
{
    public bool IsCollected;
    public float speed;
    private Rigidbody _rb;
    private Vector3 direction;
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            gameObject.SetActive(false);
        }
        if (other.CompareTag("Collectable"))
        {
            other.gameObject.SetActive(false);
            IsCollected = true;
        }
        if (IsCollected && other.CompareTag("CheckPoint"))
        {
            other.gameObject.SetActive(false);
            IsCollected = false;
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (GameObject enemy in enemies)
            {
                Destroy(enemy);
            }
        }
    }

    void Update()
    {
        direction = Vector3.zero;
        if (Input.GetKey(KeyCode.LeftShift))
        {
            speed = 50;
        }
        else
        {
            speed = 20;
        }
        if (Input.GetKey(KeyCode.W))
        {
            direction += Vector3.forward;
        }
        if (Input.GetKey(KeyCode.S))
        {
            direction += Vector3.back;
        }
        if (Input.GetKey(KeyCode.A))
        {
            direction += Vector3.left;
        }
        if (Input.GetKey(KeyCode.D))
        {
            direction += Vector3.right;
        }
        /*if (Input.GetKey(KeyCode.Space))
        {
            direction += Vector3.up;
        }
        else
        {
            while (transform.position.y <= 2.5)
            {
                _rb.linearVelocity = Vector3.down.normalized * speed;
            }
        }*/
            _rb.linearVelocity = direction.normalized * speed;
    }
}