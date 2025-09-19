
using TMPro;
using UnityEngine;

public class Pin : MonoBehaviour
{
    public bool done;
  //  public Ball ball;
   // public TextMeshPro feedBack;
    public TextMeshPro Points;
    public Animator anim;
    public Animator PinSetter;
    //public GameObject pinSet;

    /*  bool isDelaying = false;
      float delayDuration = 5f; // Delay duration in seconds
      float startTime;*/


    public void OnCollisionEnter(Collision collision)
    {


        if ((collision.collider.CompareTag("Ball") || collision.collider.CompareTag("pin")) && !done)
        {

            float velocity = GetComponent<Rigidbody>().velocity.magnitude;

            if (velocity < 10)
            {


                Ball ball = FindObjectOfType<Ball>();

                    if (ball != null)
                    {
                        var point = ball.Point;
                        point += 1;
                        Debug.Log(point);
                        Points.text = $"FALLEN PINS : {point}";
                        ball.Point = point;
                        done = true;

                        if (point == 10)
                        {
                            anim.SetBool("Sliderr", true);
                            ball.RenewPins();
                        }
                    }
                    else
                    {
                        Debug.LogError("Ball component not found on object with the 'Ball' tag.");
                    }
                }
                else
                {
                    Debug.LogError("No game object with the tag 'Ball' found.");


                }
              
                
            
        }



    }

       

}