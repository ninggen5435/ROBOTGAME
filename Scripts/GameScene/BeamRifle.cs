using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeamRifle : MonoBehaviour
{
    public LineRenderer lineRenderer;
    private float movespeed;
    CapsuleCollider collider;
    public GameObject firepoint;
    private float bimemove;
    private float collidercenterz;
    private float moveDistance;
    // Start is called before the first frame update
    void Start()
    {
        collider = GetComponent<CapsuleCollider>();
        movespeed = 20f;
        collidercenterz = 0;
        bimemove = 0;
    }

    // Update is called once per frame
    void Update()
    {
       //float dir = 
    }

    void BeamShot(RaycastHit ray)
    {
        moveDistance = Time.deltaTime * movespeed;
        bimemove += moveDistance;
        lineRenderer.SetPosition(0, new Vector3(0, 0, 0));
        lineRenderer.SetPosition(1, ray.transform.position);
        if (-(bimemove) <= -5)
        {
            lineRenderer.SetPosition(1, new Vector3(0, 0, -5));
        }
        collidercenterz = -(Vector3.Distance(lineRenderer.GetPosition(0), lineRenderer.GetPosition(1)) / 2);
        collider.center = new Vector3(0, 0, collidercenterz);
        collider.height = (Vector3.Distance(lineRenderer.GetPosition(0), lineRenderer.GetPosition(1))) + 1;

        transform.Translate(Vector3.forward * moveDistance);
    }
}