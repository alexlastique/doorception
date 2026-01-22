using UnityEngine;
using System;
using System.IO;
using System.Text;


public class KeyScript : MonoBehaviour
{    
    public GameObject text;
    public float rotationSpeed = 45f; // degrees per second
    // song play when player take key
    public AudioSource audioSource;
    public AudioClip keyPickupSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource> ();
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
            // play the clip at the key position so it still plays after we Destroy the key object
            if (keyPickupSound != null)
            {
                AudioSource.PlayClipAtPoint(keyPickupSound, transform.position);
            }
            else
            {
                Debug.LogWarning("keyPickupSound not assigned on " + gameObject.name);
            }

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
