using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerScript : MonoBehaviour
{
    public List<string> Item = new List<string>();


    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintMultiplier = 1.8f;

    [Header("Mouse Look")]
    public Transform playerCamera;
    public float mouseSensitivity = 2f;

    Rigidbody rb;
    float cameraPitch = 0f;

    public void AddItem(string itemTag)
    {
        Item.Add(itemTag);
        Debug.Log("Clé '" + itemTag + "' collectée ! Inventaire actuel : " + Item.Count + " objets.");
    }

    public void RemoveItem(string itemTag)
    {
        Item.Remove(itemTag);
    }

    public bool HasItem(string itemTag)
    {
        return Item.Contains(itemTag);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        if (playerCamera == null && Camera.main != null) playerCamera = Camera.main.transform;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        InputManager.LoadKeyBindings();
    }

    void Update()
    {
        HandleLook();
    }

    void FixedUpdate()
    {
        HandleMovement();
    }

    void HandleLook()
    {
        if (PauseMenu.isPaused) return;
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -89f, 89f);

        if (playerCamera != null)
            playerCamera.localEulerAngles = Vector3.right * cameraPitch;

        transform.Rotate(Vector3.up * mouseX);
    }

    void HandleMovement()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(InputManager.forward)) vertical += 1f;
        if (Input.GetKey(InputManager.backward)) vertical -= 1f;
        if (Input.GetKey(InputManager.right)) horizontal += 1f;
        if (Input.GetKey(InputManager.left)) horizontal -= 1f;

        Vector3 input = new Vector3(horizontal, 0f, vertical);
        Vector3 moveDir = (transform.forward * input.z + transform.right * input.x).normalized;

        float speed = walkSpeed * (Input.GetKey(InputManager.sprint) ? sprintMultiplier : 1f);
        Vector3 targetVel = moveDir * speed;

        Vector3 newVel;
        if (input.sqrMagnitude < 0.0001f)
            newVel = new Vector3(0f, rb.linearVelocity.y, 0f);
        else
            newVel = new Vector3(targetVel.x, rb.linearVelocity.y, targetVel.z);

        rb.linearVelocity = newVel;
    }
}