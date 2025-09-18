using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject Target;

    void Start()
    {
    }

    void LateUpdate()
    {
        if (Target == null)
            return;

        //transform.position = new Vector3(Target.transform.position.x, (float)(Target.transform.position.y + 3.5), -10);
        transform.position = new Vector3(0, (float)(Target.transform.position.y + 7), -10);
    }
}
