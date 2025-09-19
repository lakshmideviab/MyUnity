using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Ball : MonoBehaviour
{

    public Rigidbody rb;
    private List<GameObject> pins = new();
    private readonly Dictionary<GameObject, Transform> pinsDefaultTransform = new();
    public int Point { get; set; }
    public TextMeshPro feedBack;
    public GameObject pinSet;


   private void Start()
    {
        rb = GetComponent<Rigidbody>();


        pins = GameObject.FindGameObjectsWithTag("pin").ToList();

        foreach (var pin in pins)
        {
            pinsDefaultTransform.Add(pin, pin.transform);
        }

       
    }


    public IEnumerator Shoot()
    {
       yield return new WaitForSecondsRealtime(2);

       

        yield return new WaitForSecondsRealtime(2);

    }


    public  void ResetGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GenerateFeedBack()
    {
        feedBack.text = "Congratulation!!";
            /*Point switch
        {
            0 => "Nothing!",
            > 0 and < 3 => "You are learning Now!",
            >= 3 and < 6 => "It was close!",
            >= 6 and < 10 => "It was nice!",
            _ => "Perfect! You are a master!"
        };

       // feedBack.GetComponent<Animator>().SetTrigger("Show");*/
    }
    public void RenewPins()
    {
        pins = GameObject.FindGameObjectsWithTag("Pins").ToList();

       /* foreach (GameObject pin in pins)
        {
            rb = GetComponent<Rigidbody>();
            rb.useGravity = false;
        }*/
        GameObject newPins = Instantiate(pinSet);
        newPins.transform.position += new Vector3(0, -2, 19);

    }
}