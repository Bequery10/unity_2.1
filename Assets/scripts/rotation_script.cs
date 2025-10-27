using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class rotation_script : MonoBehaviour
{

    public float rotation_speed = 10f;

    private Transform sun_transform;
    private Transform [] objects_to_rotate;
    // Start is called before the first frame update
    void Start()
    {
        objects_to_rotate = new Transform[transform.childCount];
        int index = 0;
        foreach (Transform child in transform)
        {
            Debug.Log("Child name: " + child.gameObject.name);
            if (child.gameObject.name == "Sun")
            {

                sun_transform = child.transform;
            }
            objects_to_rotate[index] = child.transform;
            index++;
            
        }
    }

    // Update is called once per frame
    void Update()
    {   
        foreach (Transform obj in objects_to_rotate)
        {
            float aos = (obj.lossyScale.x * obj.lossyScale.y * obj.lossyScale.z);
            obj.RotateAround(sun_transform.position, Vector3.up, rotation_speed * Time.deltaTime * (1 / aos));
            obj.Rotate(Vector3.up * rotation_speed * Time.deltaTime * (1 / aos));
        }
    }
}
