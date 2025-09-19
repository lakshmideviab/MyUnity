using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RESET : MonoBehaviour
{
    private bool _done;

    private void OnCollisionEnter(Collision collision)
    {
        if ((collision.collider.CompareTag("Ball") || collision.collider.CompareTag("pin")) && !_done)
        {
           
            float velocity = GetComponent<Rigidbody>().velocity.magnitude;

            
            if (velocity < 10)
            {
                var point = GameObject.FindGameObjectWithTag("Ball").GetComponent<Ball>().Point;
                point += 1;
                Debug.Log(point);
              //  GameObject.FindGameObjectWithTag("Poing").GetComponent<TextMeshProUGUI>().text = $"Number of fallen pins: {point}";
                GameObject.FindGameObjectWithTag("Ball").GetComponent<Ball>().Point = point;
                _done = true;
            }


        }
    }

}