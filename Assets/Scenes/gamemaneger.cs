using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class gamemaneger : MonoBehaviour
{
    public int Totalsocre;
    public int stage;
    public Text stagecount;
    public Text playercount;
    void Awake()
    {
        stagecount.text = "/ " + Totalsocre;
    }
    public void GetItem(int count)
    {
        playercount.text = count.ToString();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
            SceneManager.LoadScene(stage);
    }
}
