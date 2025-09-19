using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public AudioSource Rolling;

    public void Update()
    {
       
    }
    public void OnCollisionEnter(Collision collision)
    {
        if ((collision.collider.CompareTag("Ball") && collision.collider.CompareTag("Ground")))
        {
            Rolling.Play();

        }
        else
        {
            Rolling.Pause();
        }
    }
}
