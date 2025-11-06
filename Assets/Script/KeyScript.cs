using UnityEngine;
using System;
using System.IO;
using System.Text;


public class KeyScript : MonoBehaviour
{    
    public GameObject text;
    public float rotationSpeed = 45f; // degrees per second

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.Self);
    }

    void OnTriggerStay(Collider Other)
    {
        text.SetActive(true);
        if(Input.GetKey(KeyCode.E))
        {
            String tag = gameObject.tag;
            PlayerScript playerScript = Other.GetComponent<PlayerScript>();

            if (playerScript != null)
            {
                playerScript.AddItem(tag);
                text.SetActive(false);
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
