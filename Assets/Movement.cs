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

    Vector3 ClickPointerInitSize;
    void Start()
    {// setting up
        //camera
        Yaxis = 180;
        Xaxis = 0;        
        camdist = 0;
        //cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = true;
        //player
        playrb = player.GetComponent<Rigidbody>();
        TimeSinceLastJump = 0;
        ClickPointerInitSize = ClickPointer.transform.localScale;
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
        orient.rotation = Quaternion.Euler(0, 0, Yaxis);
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
        //store output of Raycast in bool to avoid null reference error
        bool FacingObject = Physics.Raycast(
            player.transform.position, 
            gameObject.transform.forward, 
        out RaycastHit item, 3f);
        //input
        TimeSinceLastJump += Time.deltaTime;
        if (FacingObject 
            && (item.collider.gameObject.tag == "Untagged") 
            && TimeSinceLastJump >= 0f
        ) {
            CanJump = true;
            ClickPointer cptr = ClickPointer.GetComponent<ClickPointer>();
            //tmpdist should be constant, only isn't because Sqrt() is a Runtime function
            float tmpdist = 1f / Mathf.Sqrt(item.distance * 2);
            if (float.IsInfinity(tmpdist)) {tmpdist = 0f;}
            if (Input.GetKeyDown(KeyCode.Space)) {
                //move the player
                TimeSinceLastJump = -tmpdist/2;
                playrb.AddRelativeForce(-250 * tmpdist * transform.forward, ForceMode.Force);
                //create marker object
                cptr.SummonClickPointer(item.point, item.normal, tmpdist/2);
            } else {
                //move the original as a click guide
                ClickPointer.transform.position = item.point;
                ClickPointer.transform.rotation = Quaternion.LookRotation(item.normal);
                ClickPointer.transform.localScale = ClickPointerInitSize * tmpdist/2;
            }
        } else { 
            CanJump = false; 
            ClickPointer.transform.position = new Vector3(0,0,0);
        }
        CanInteract = (FacingObject && item.collider.gameObject.tag == "GameController");
        //items
        if (CanInteract && item.collider.gameObject.name == "Collectible")
        {
            Debug.Log("map");
            if (Input.GetKeyDown(KeyCode.E))
            {
                item.collider.gameObject.GetComponent<Objects>().UseAsItem(true, gameObject);
            }
            item.collider.gameObject.GetComponent<MeshRenderer>().material.color = new Vector4(0.3f,1f, 0.3f, 1f); 
        }
    }
    public void CamReset(int Amount)
    {
        camdist = Amount;
    }
    void OnTriggerEnter(Collider x) {
        if (x.gameObject.tag != "GameController" || x.gameObject.tag != "Player") {
            CamReset(0);
        }
    }
}
