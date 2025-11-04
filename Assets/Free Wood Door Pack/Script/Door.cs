using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace DoorScript
{
    [RequireComponent(typeof(AudioSource))]


public class Door : MonoBehaviour {
<<<<<<< Updated upstream
    public bool open;
    public float smooth = 1.0f;
    float DoorOpenAngle = -90.0f;
    float DoorCloseAngle = 0.0f;
    public AudioSource asource;
    public AudioClip openDoor,closeDoor;
    public bool locked = false;
    public string requiredKeyTag = "";
    public AudioClip lockedSound;
    // Use this for initialization
    void Start () {
        asource = GetComponent<AudioSource> ();
    }
    
    // Update is called once per frame
    void Update () {
        if (open)
        {
=======
	public bool open;
	private bool isLocked = false;
	public float smooth = 1.0f;
	float DoorOpenAngle = -90.0f;
    float DoorCloseAngle = 0.0f;
	public AudioSource asource;
	public AudioClip openDoor,closeDoor;

	public bool IsLocked => isLocked;

	private Animator animator;
	private Collider doorCollider;
	// Use this for initialization
	void Start () {
		asource = GetComponent<AudioSource> ();
	}
	
	// Update is called once per frame
	void Update () {
		if (open)
		{
>>>>>>> Stashed changes
            var target = Quaternion.Euler (0, DoorOpenAngle, 0);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, target, Time.deltaTime * 5 * smooth);
    
        }
        else
        {
            var target1= Quaternion.Euler (0, DoorCloseAngle, 0);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, target1, Time.deltaTime * 5 * smooth);
    
        }  
    }

<<<<<<< Updated upstream
    public void OpenDoor(){
        if (locked) {
            if (asource != null && lockedSound != null)
                asource.PlayOneShot(lockedSound);
            Debug.Log("Door is locked. Required key: " + requiredKeyTag);
            return;
        }
        open =!open;
        asource.clip = open?openDoor:closeDoor;
        asource.Play ();
    }
    public void Unlock(string keyTag){
        if (!locked) return;
        if (string.IsNullOrEmpty(requiredKeyTag) || requiredKeyTag != keyTag) return;
        locked = false;
        Debug.Log("Door unlocked with key: " + keyTag);
        OpenDoor();
    }
=======
	    public void Lock()
    {
        isLocked = true;
        UpdateDoorState();
    }

    public void Unlock()
    {
        isLocked = false;
        UpdateDoorState();
    }

    private void UpdateDoorState()
    {
        if (animator != null) animator.SetBool("isLocked", isLocked);
        // si tu veux empêcher physiquement l'ouverture, active le collider
        if (doorCollider != null) doorCollider.enabled = isLocked;
    }
	

	public void OpenDoor(){	
		open =!open;
		asource.clip = open?openDoor:closeDoor;
		asource.Play ();	
	}
>>>>>>> Stashed changes
}
}