using UnityEngine;

public class TeleporteurScript : MonoBehaviour
{
    public float x;
    public float y;
    public float z;
    public float rotation = 0f;
    public GameObject doorToOpen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Get the main camera
            Camera mainCamera = Camera.main;

            // Teleport the player
            other.transform.position = new Vector3(x, y, z);
            Debug.Log(other.transform.rotation.eulerAngles.y);
            other.transform.rotation = Quaternion.Euler(0, other.transform.rotation.eulerAngles.y + rotation, 0);
            
            // If there's a camera, update its rotation to match
            if (mainCamera != null && mainCamera.transform.parent == other.transform)
            {
                // Reset local rotation to ensure proper alignment
                mainCamera.transform.localRotation = Quaternion.identity;
            }
            
            doorToOpen.GetComponent<DoorScript.Door>().open = true;
        }
    }
}
