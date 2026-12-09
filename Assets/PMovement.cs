using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PMovement : MonoBehaviour
{
    public float Speed, inputspeed;
    public Transform facing;

    float horizontalInput;
    float verticalInput;

    Vector3 Direction;
    Rigidbody rb;

    // Start is called before the first frame update
    void Start()
    {
        verticalInput = 0;
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }
    // Update is called once per frame
    void NOUpdate()
    {
        bool input = false;
        if (Input.anyKeyDown != true && input == true)
        {
            //verticalInput = 0;
            Debug.Log("Nothing has happened");
            input = false;
        }
        if (Input.GetKeyDown(KeyCode.W) == true)
        {
            //verticalInput = 1;
            Debug.Log("X has happened");
            input = true;
        }
        if (Input.GetKeyDown(KeyCode.S) == true)
        {
            //verticalInput = -1;
            Debug.Log("Y has happened");
            input = true;
        }
        //Debug.Log(verticalInput);
    }
    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        //Debug.Log(horizontalInput.ToString() + "  " + verticalInput.ToString());
    }
    void FixedUpdate()
    {
        // calculating direction
        Direction = facing.forward * verticalInput + facing.right * horizontalInput;
        //moving
        rb.AddForce(Direction.normalized * (Speed * 10f), ForceMode.Force);
    }
    void OnCollisionEnter(Collision x)
    {
        if (x.gameObject.tag == "Enemy")
        {
            GameObject.Find("OutcomeBad").transform.localScale = new Vector3(1, 1, 1);
            GameObject.Find("OutcomeGood").transform.localScale = new Vector3(0, 0, 0);
            Debug.Log("yu ded");
        }
    }
}
