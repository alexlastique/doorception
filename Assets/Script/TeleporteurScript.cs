using UnityEngine;

public class TeleporteurScript : MonoBehaviour
{
    public float x;
    public float y;
    public float z;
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
            other.transform.position = new Vector3(x, y, z);
            doorToOpen.GetComponent<DoorScript.Door>().open = true;

        }
    }
}
