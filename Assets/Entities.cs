using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entities : MonoBehaviour
{
    private GameObject Entity;
    // Start is called before the first frame update
    void Start()
    {
        Entity = gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        if (Entity.name == "Map")
        {
            Entity.transform.localEulerAngles += new Vector3(0, 0.5f, 0);
        }
        if (Entity.name == "Door")
        {
            if (Entity.transform.Find("Handle").transform.localEulerAngles.z >= 89)
            {
                if (Entity.transform.localEulerAngles.z <= 180)//entity rotation is used as a check because I cannot use local variables for some goddamn reason
                {
                    Entity.transform.position += new Vector3(0, 0, -0.025f);
                    Entity.transform.localEulerAngles += new Vector3(0, 0, 2.25f);//this line would be useless if it didn't have a use
                }
            }
            else
            {
                Entity.transform.Find("Handle").transform.localEulerAngles = Vector3.Slerp(Entity.transform.Find("Handle").transform.localEulerAngles, new Vector3(0, 0, 90), 0.025f);
            }
        }

        
    }

    void OnTriggerEnter(Collider x)
    {
        if (Entity.tag == "Finish")
        {
            if(x.gameObject.tag == "Player")
            {
                GameObject.Find("OutcomeGood").transform.localScale = new Vector3(1, 1, 1);
                GameObject.Find("OutcomeBad").transform.localScale = new Vector3(0, 0, 0);
                Cursor.lockState = CursorLockMode.None;
            }
        }
    }
}
