using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerScript : MonoBehaviour
{
    public GameObject pfab;
    public float cdMax;
    public float cd;
    public float chance;
    public float range;
    public Vector3 target;

    // Start is called before the first frame update
    void Start()
    {
        target = new Vector3((Random.Range(-range, range)), (Random.Range(-range, range)), (Random.Range(-range, range)));
    }

    // Update is called once per frame
    void Update()
    {
        if (Random.value > chance)
        {
            cd -= Time.deltaTime * GameManager.instance.timeScaleFactor;
        }

        if (cd <= 0)
        {
            cd = cdMax;

            GameObject obj = Instantiate(pfab);
            obj.transform.position = target;

            target = new Vector3((Random.Range(-range, range)), (Random.Range(-range, range)), (Random.Range(-range, range)));
        }
    }
}
