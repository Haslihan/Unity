using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public bool leftturn;
    public bool rightturn = true;
    public Player player;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("RightStopPoint"))
        {
            leftturn = true;
            rightturn = false;
        }
        if (other.CompareTag("LeftStopPoint"))
        {
            rightturn = true;
            leftturn = false;
        }
    }
    private void Update()
    {
        if (player.IsCollected) 
        {
            var direction = (player.transform.position - transform.position).normalized;
            transform.position += direction * Time.deltaTime * 30;
        }
        else
        {
           if (rightturn)
           {
               transform.position += Vector3.right * Time.deltaTime * 20;
           }
           if (leftturn)
           {
               transform.position += Vector3.left * Time.deltaTime * 20;
           }
        }
    }
}