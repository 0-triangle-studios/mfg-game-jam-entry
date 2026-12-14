using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entities : MonoBehaviour
{
    GameObject Entity;
    Vector3 initpos, initrot;
    public Vector3 pos, dir;
    int i = 0; 
    // Start is called before the first frame update
    void Start()
    {
        Entity = gameObject;
        initpos = Entity.transform.position;
        initrot = Entity.transform.localEulerAngles;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Entity.tag == "GameController")
        {
            Transform handle = Entity.transform.Find("Handle");
            Transform xhandle = Entity.transform.Find("XHandle");
            handle.GetComponent<MeshRenderer>().enabled = true;
            xhandle.GetComponent<MeshRenderer>().enabled = true;
            //entity rotation is used as a check because I cannot use local variables for some goddamn reason
            if (handle.transform.localEulerAngles.z >= 89)
            {
                //fast open
                if (++i <= 32) {
                    Entity.transform.localEulerAngles = initrot + (dir * i / 32f);
                } else {
                    gameObject.GetComponent<BoxCollider>().enabled = false;
                }        
                Entity.transform.position = Vector3.MoveTowards(Entity.transform.position, initpos + pos, 0.05f);
            }
            else
            {
                //slow turn
                handle.transform.localEulerAngles = Vector3.Slerp(handle.transform.localEulerAngles, new Vector3(0, 0, 90), 0.05f);
                xhandle.transform.localEulerAngles = Vector3.Slerp(xhandle.transform.localEulerAngles, new Vector3(90, 0, 0), 0.05f);
            }
        }
    }
}
