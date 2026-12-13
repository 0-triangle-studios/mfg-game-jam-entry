using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Objects : MonoBehaviour
{
    GameObject Entity;
    public GameObject FinishUI;
    Vector3 OrigPos;
    [SerializeField] bool Init;
    [SerializeField] float RotationSpeed;
    [SerializeField] Vector4 InitMtr;
    // Start is called before the first frame update
    void Start()
    {
        //now that I think about it, Entity variable may have no use
        Entity = gameObject;
        Init = true;
        if(RotationSpeed == 0f) {RotationSpeed = 0.5f;}
        InitMtr = Entity.GetComponent<MeshRenderer>().material.color;
        OrigPos = gameObject.transform.position;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Entity.name == "Collectible" || Entity.tag == "Finish")
        {
            if (Init) {
                Entity.transform.localEulerAngles += new Vector3(0, RotationSpeed, 0);
            } 
            if (!GameObject.Find("Main Camera").GetComponent<Movement>().CanInteract) {
                gameObject.GetComponent<MeshRenderer>().material.color = InitMtr;
            }
        }
        if ((OrigPos - gameObject.transform.position).magnitude > 100f) {
            gameObject.transform.position = OrigPos;
        }
    }

    public void UseAsItem(bool pickup, GameObject parent) {
        if (pickup) { 
            gameObject.transform.SetParent(parent.transform, true);
            Init = false;
            gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezePosition;
            gameObject.GetComponent<AudioSource>().enabled = true;
        } else {
            gameObject.transform.SetParent(null);
            gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
            gameObject.GetComponent<AudioSource>().enabled = false; 
        }
    }

    void OnCollisionEnter(Collision x) {
        if (x.gameObject.tag == "GameController") {
            x.gameObject.GetComponent<Entities>().enabled = true;
            GameObject.Destroy(gameObject);
        } else if (x.gameObject.tag == "Untagged" || x.gameObject.tag == "Respawn") {
            UseAsItem(false, null);
        }
    }

    void OnTriggerEnter(Collider x)
    {
        if (Entity.tag == "Finish")
        {
            if (x.gameObject.tag == "Player")
            {
                Debug.Log("Finished");
                FinishUI.GetComponent<StartUI>().ActivateFinish();
            }
        }
    }
}
