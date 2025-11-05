using UnityEngine;
using System;
using System.IO;
using System.Text;


public class KeyScript : MonoBehaviour
{    
	public GameObject text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider Other)
    {
        Debug.Log(text);
        text.SetActive(true);
    }

    void OnTriggerStay(Collider Other)
    {
        if(Input.GetKey(KeyCode.E))
        {
            String tag = gameObject.tag;
            PlayerScript playerScript = Other.GetComponent<PlayerScript>();

            if (playerScript != null)
            {
                playerScript.AddItem(tag);
                
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("L'objet " + Other.gameObject.name + " n'est pas le joueur ou n'a pas le PlayerScript.");
            }
        }
    }

    void OnTriggerExit(Collider Other)
    {
        text.SetActive(false);
    }
}
