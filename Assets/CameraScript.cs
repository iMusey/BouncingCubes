using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CameraScript : MonoBehaviour
{
    public float progress = 0;
    public float speed;
    public float radius;
    public float height;
    public Vector3 center;

    // Start is called before the first frame update
    void Start()
    {
        Vector3 pos = center;
        pos.x += radius;

        //factor in height and angle
        pos.y += height;
        float angle = Mathf.Atan2(pos.y, pos.x);

        // apply starting position and angle
        transform.eulerAngles = new Vector3 (angle, 0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        // clock
        progress += speed * Time.deltaTime * GameManager.instance.timeScaleFactor;
        if (progress >= 1)
        {
            progress = 0;
        }

        // progress to relative radians
        float rads = progress * 2 * Mathf.PI;

        // calculate position and horizontal angle
        Vector3 pos = center;
        pos.x += radius * Mathf.Cos(rads);
        pos.z += radius * Mathf.Sin(rads);

        //factor in height and angle
        pos.y += height;
        float angle = Mathf.Rad2Deg * Mathf.Atan2(pos.y, radius);

        // apply starting position and angle
        transform.position = pos;
        transform.eulerAngles = new Vector3(angle, -(90 +progress*360), 0);

    }
}
