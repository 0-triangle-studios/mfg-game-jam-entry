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
    void FixedUpdate()
    {
        if (Entity.tag == "GameController")
        {
            Transform handle = Entity.transform.Find("Handle");
            handle.GetComponent<MeshRenderer>().enabled = true;
            if (handle.transform.localEulerAngles.z >= 89)
            {
                //fast open
                if (Entity.transform.localEulerAngles.z <= 180)//entity rotation is used as a check because I cannot use local variables for some goddamn reason
                {
                    Entity.transform.position += new Vector3(0, 0, -0.05f);
                    Entity.transform.localEulerAngles += new Vector3(0, 0, 5.5f);//this line would be useless if it didn't have a use
                }
            }
            else
            {
                //slow turn
                handle.transform.localEulerAngles = Vector3.Slerp(handle.transform.localEulerAngles, new Vector3(0, 0, 90), 0.05f);
            }
        }
    }
}
