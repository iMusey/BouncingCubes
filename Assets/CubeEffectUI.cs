using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeEffectUI : MonoBehaviour
{
    public GameObject[] markers;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        MarkerPositions();
    }

    public void MarkerPositions()
    {
        for (int i = 0; i < markers.Length; i++)
        {
            markers[i].transform.position = Camera.main.WorldToScreenPoint(GameManager.instance.cubes[i].transform.position);
        }
    }
}
