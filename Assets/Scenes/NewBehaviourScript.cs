using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NewBehaviourScript : MonoBehaviour
{
    // Start is called before the first frame update
    Rigidbody rigd;
    public float jumpower;
    bool isjump;
    public gamemaneger maneger;
    AudioSource Audio;
    public int score;
    void Awake()
    {
        isjump = false;
        rigd = GetComponent<Rigidbody>();
        Audio = GetComponent<AudioSource>();
        
    }
    void Update()
    {
        if(Input.GetButtonDown("Jump")&& !isjump)
        {
            isjump = true;
            rigd.AddForce(new Vector3(0, jumpower, 0), ForceMode.Impulse);
        }
    }
    void FixedUpdate()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        rigd.AddForce(new Vector3(h,0,v), ForceMode.Impulse);
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Plane")
            isjump = false;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "item")
        {
            score++;
            Audio.Play();
            other.gameObject.SetActive(false);
            maneger.GetItem(score);

        }
        else if (other.tag == "cation")
        {
            SceneManager.LoadScene(maneger.stage);
        }
        else if (other.tag == "race")
        {

            if (score == maneger.Totalsocre)
            {

                if (maneger.stage == 0)
                    SceneManager.LoadScene("ex1");

                else
                    SceneManager.LoadScene("ex0");

            }

            if (score == maneger.Totalsocre)
            {

                if (maneger.stage == 1)
                    SceneManager.LoadScene(2);
                else
                    SceneManager.LoadScene(maneger.stage + 1);

            }
            else if (score == maneger.Totalsocre)
            {

                if (maneger.stage == 2)
                    SceneManager.LoadScene("ex3");
                else
                    SceneManager.LoadScene("ex2");

            }
            else if(score==maneger.Totalsocre)
            {
                if (maneger.stage == 3)
                    SceneManager.LoadScene(0);
                else
                    SceneManager.LoadScene(maneger.stage + 1);

            }
            else if(score==maneger.Totalsocre)
            {
                if (maneger.stage == 4)
                  SceneManager.LoadScene("ex0");
            }

            else
            {
                SceneManager.LoadScene(maneger.stage);
            }


        }
    }
    }
    

