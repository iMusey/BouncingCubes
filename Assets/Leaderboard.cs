using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Leaderboard : MonoBehaviour
{
    public CubeScript[] cubes;
    public Text[] txt;

    public storage SO;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CreateCards()
    {
        txt = new Text[cubes.Length];
        for(int i = 0; i < cubes.Length; i++)
        {
            txt[i] = Instantiate(SO.card).GetComponent<Text>();
            txt[i].transform.parent = this.transform;
        }
    }
}