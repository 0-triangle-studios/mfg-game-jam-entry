using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Objects : MonoBehaviour
{
    private GameObject Entity;
    [SerializeField] bool Init;
    // Start is called before the first frame update
    void Start()
    {
        Entity = gameObject;
        Init = true;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Init && (Entity.name == "Collectible" || Entity.tag == "Finish"))
        {
            Entity.transform.localEulerAngles += new Vector3(0, 0.5f, 0);
        }
    }

    public void UseAsItem(bool pickup, GameObject parent) {
        if (pickup) { 
            gameObject.transform.SetParent(parent.transform, true);
            Init = false;
            gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezePosition;
        } else {
            gameObject.transform.SetParent(null);
            gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
        }
    }

    void OnCollisionEnter(Collision x) {
        if (x.gameObject.tag == "GameController") {
            x.gameObject.GetComponent<Entities>().enabled = true;
        } else if (x.gameObject.tag == "Untagged") {
            UseAsItem(false, null);
        }
    }

    void OnTriggerEnter(Collider x)
    {
        if (Entity.tag == "Finish")
        {
            if (x.gameObject.tag == "Player")
            {
                GameObject.Find("OutcomeGood").transform.localScale = new Vector3(1, 1, 1);
                GameObject.Find("OutcomeBad").transform.localScale = new Vector3(0, 0, 0);
                Cursor.lockState = CursorLockMode.None;
                GameObject.Find("Main Camera").GetComponent<Movement>().enabled = false;
            }
        }
    }
}
