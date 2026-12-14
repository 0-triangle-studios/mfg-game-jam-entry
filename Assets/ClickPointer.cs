using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickPointer : MonoBehaviour
{
    public bool IsOriginal;
    public float HaloAlpha;
    Transform halo, ball;
    Vector3 OrigHaloScale, OrigBallScale;
    // Start is called before the first frame update
    void Start()
    {
        halo = transform.Find("Halo");
        ball = transform.Find("Ball");
        OrigHaloScale = halo.localScale;
        OrigBallScale = ball.localScale;

        Vector4 hmatc = halo.GetComponent<MeshRenderer>().material.color;
        hmatc.w = 0.5f;
        halo.GetComponent<MeshRenderer>().material.color = hmatc;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //Do the scale and fade thing and delete when done
        if (!IsOriginal) {
            ball.GetComponent<MeshRenderer>().enabled = true;
            if (halo.localScale == OrigHaloScale * 2
                && ball.localScale == OrigBallScale / 2
                && ball.GetComponent<MeshRenderer>().material.color.a == 0
            ) {
                GameObject.Destroy(gameObject);
            }
            //transparency effect
            Vector4 bmatc = ball.GetComponent<MeshRenderer>().material.color;
            bmatc.w = Mathf.MoveTowards(bmatc.w, 0, 0.1f);
            ball.GetComponent<MeshRenderer>().material.color = bmatc;
            
            //scale effects
            ball.localScale = Vector3.MoveTowards(ball.localScale, OrigBallScale / 2, 0.08f);
            halo.localScale = Vector3.MoveTowards(halo.localScale, OrigHaloScale * 2, 0.04f/HaloAlpha);
        }
    }

    public void SummonClickPointer(Vector3 pos, Vector3 fdir, float size) {
        //activate sound
        gameObject.GetComponent<AudioSource>().enabled = true;
        //setup click pointer object
        GameObject summoned = GameObject.Instantiate(gameObject, pos, Quaternion.LookRotation(fdir));
        summoned.transform.localScale *= size;
        summoned.GetComponent<ClickPointer>().HaloAlpha = size;
        //activate animation
        summoned.GetComponent<ClickPointer>().IsOriginal = false;
    }
}
