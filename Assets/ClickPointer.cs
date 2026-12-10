using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickPointer : MonoBehaviour
{
    public bool IsOriginal;
    Transform halo;
    Vector3 OrigHaloScale, OriginalScale;
    // Start is called before the first frame update
    void Start()
    {
        halo = transform.Find("Halo");
        OrigHaloScale = halo.localScale;
        OriginalScale = gameObject.transform.localScale;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //Do the scale thing and delete when done
        if (!IsOriginal) {
            if (halo.localScale == OrigHaloScale * 2
                && gameObject.transform.localScale == OriginalScale / 3
                && gameObject.GetComponent<MeshRenderer>().material.color.a == 0
            ) {
                GameObject.Destroy(gameObject);
            }
            //transparency effect
            Vector4 matc = gameObject.GetComponent<MeshRenderer>().material.color;
            matc.w = Mathf.MoveTowards(matc.w, 0, 0.1f);
            gameObject.GetComponent<MeshRenderer>().material.color = matc; 
            //scale effects
            gameObject.transform.localScale = Vector3.MoveTowards(gameObject.transform.localScale, OriginalScale / 3, 0.08f);
            halo.localScale = Vector3.MoveTowards(halo.localScale, OrigHaloScale * 2, 0.08f);
        }
    }

    public void SummonClickPointer(Vector3 inputpos, Vector3 inputfdir) {
        GameObject summoned = GameObject.Instantiate(gameObject, inputpos, Quaternion.LookRotation(inputfdir));
        summoned.GetComponent<ClickPointer>().IsOriginal = false;
    }
}
