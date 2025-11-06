using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CameraDoorScript
{
public class CameraOpenDoor : MonoBehaviour {
	public float DistanceOpen=3;
	public GameObject text;
    private bool cameraActivatedText = false;
	
	// Use this for initialization
	void Start () {
		text.SetActive (false);
	}
	
	// Update is called once per frame
	void Update () {
		RaycastHit hit;
		if (Physics.Raycast (transform.position, transform.forward, out hit, DistanceOpen)) {
			if (hit.transform.GetComponent<DoorScript.Door> ()) {
				text.SetActive (true);
				cameraActivatedText = true;

				var door = hit.transform.GetComponent<DoorScript.Door>();
				if (Input.GetKeyDown(KeyCode.E)) {
					if (door.locked) {
						GameObject playerObj = GameObject.FindWithTag("Player");
						if (playerObj != null) {
							var pscript = playerObj.GetComponent<PlayerScript>();
							if (pscript != null && !string.IsNullOrEmpty(door.requiredKeyTag) && pscript.HasItem(door.requiredKeyTag)) {
								door.Unlock(door.requiredKeyTag);
								pscript.RemoveItem(door.requiredKeyTag);
							} else {
								door.OpenDoor();
							}
						} else {
							door.OpenDoor();
						}
					} else {
						door.OpenDoor();
					}
				}
			}else{
				if (cameraActivatedText) {
					text.SetActive (false);
					cameraActivatedText = false;
				}
			}
		}else{
			if (cameraActivatedText) {
				text.SetActive (false);
				cameraActivatedText = false;
			}
		}
	}
}
}
