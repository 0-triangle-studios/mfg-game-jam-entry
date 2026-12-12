using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Objects : MonoBehaviour
{
    private GameObject Entity;
    public GameObject FinishUI;
    [SerializeField] bool Init;
    [SerializeField] float RotationSpeed;
    // Start is called before the first frame update
    void Start()
    {
        Entity = gameObject;
        Init = true;
        if(RotationSpeed == 0f) {RotationSpeed = 0.5f;}
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Init && (Entity.name == "Collectible" || Entity.tag == "Finish"))
        {
            Entity.transform.localEulerAngles += new Vector3(0, RotationSpeed, 0);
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
