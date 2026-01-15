using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthCube : MonoBehaviour
{
    public float healing;
    public float size;
    public float growthSpeed;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        size += Time.deltaTime * growthSpeed * GameManager.instance.timeScaleFactor;

        transform.localScale = Vector3.one * size;
    }

    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<CubeScript>() != null)
        {
            CubeScript target = other.gameObject.GetComponent<CubeScript>();

            target.hp += healing;
            target.heal = 0.1f;

            Destroy(gameObject);
        }
    }
}
