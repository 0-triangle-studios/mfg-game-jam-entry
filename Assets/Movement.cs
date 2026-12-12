using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public float sen;

    public int camdist;

    public Transform orient, player;

    Rigidbody playrb;

    float Xaxis, Yaxis;

    public GameObject PauseMenu, canvas, ClickPointer;

    public bool CanJump, CanInteract;

    float TimeSinceLastJump;
    void Start()
    {// setting up
        Yaxis = 180;
        Xaxis = 0;
        Debug.Log(Yaxis.ToString() + "  " + Xaxis.ToString());
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = true;
        camdist = 0;
        playrb = player.GetComponent<Rigidbody>();
        TimeSinceLastJump = 0;
    }

    void Update()
    {
        //getting mouse input
        Yaxis += Input.GetAxisRaw("Mouse X") * Time.deltaTime * sen * canvas.transform.localScale.z;
        Xaxis -= Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sen * canvas.transform.localScale.z;
        if (camdist > 2)
        {
            Xaxis = Mathf.Clamp(Xaxis, 80f, 100f);
        }
        else
        {
            Xaxis = Mathf.Clamp(Xaxis, -90f, 90f);
        }

        //moving camera
        transform.rotation = Quaternion.Euler(Xaxis, Yaxis, 0);
        orient.rotation = Quaternion.Euler(0, Yaxis, 0);
        transform.position = player.position + new Vector3(0, camdist, 0);
        if (Input.GetKeyDown(KeyCode.G))
        {
            camdist += 2;
        }
        if (Input.GetKeyDown(KeyCode.H))
        {
            camdist -= 2;
        }
        camdist = Mathf.Clamp(camdist, 0, 4);

        //handling items and input
        Physics.Raycast(
            orient.transform.position, 
            gameObject.transform.forward, 
        out RaycastHit item, 3f);
        //input
        TimeSinceLastJump += Time.deltaTime;
        if (TimeSinceLastJump >= 0f && item.collider.gameObject.tag == "Untagged") {
            CanJump = true;
            if (Input.GetKeyDown(KeyCode.Space)) {
                //move the player
                //tmpdist should be constant, only isn't because Sqrt() is a Runtime function
                float tmpdist = 1f / Mathf.Sqrt(item.distance);
                if (float.IsInfinity(tmpdist)) {tmpdist = 0f;}
                TimeSinceLastJump = -tmpdist/2;
                playrb.AddRelativeForce(-200 * tmpdist * transform.forward, ForceMode.Force);
                //create marker object
                ClickPointer.GetComponent<ClickPointer>().SummonClickPointer(item.point, item.normal, tmpdist/2);
            }
        } else { 
            CanJump = false; 
        }
        CanInteract = (item.collider.gameObject.tag == "GameController");
        //items
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("map");
            if (CanInteract)
            {
                item.collider.gameObject.GetComponent<Objects>().UseAsItem(true, gameObject);
            }
        }
    }
    public void CamReset(int Amount)
    {
        camdist = Amount;
    }
}
