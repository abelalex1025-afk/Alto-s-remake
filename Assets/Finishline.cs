using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Finishline : MonoBehaviour
{
    [SerializeField] float delay =2f;
     void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Debug.Log("You Finished");
            Invoke("ReloadScene", delay);
        }
        
    }
    void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }
}
