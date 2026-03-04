using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public float speedFactor = 0.1f;

    public Transform anchorToMoveTo;

    


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        transform.position = Vector3.Lerp(transform.position, anchorToMoveTo.position, speedFactor);

        //transform.rotation = Quaternion.Lerp(transform.rotation, anchorToMoveTo.rotation, speedFactor);
        
    }

    public void SetAnchor(Transform newAnchor)
    {
        anchorToMoveTo = newAnchor;
    }



}
