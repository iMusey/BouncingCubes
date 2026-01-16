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
        for (int i = 0; i < cubes.Length; i++)
        {
            txt[i].text = "     " + cubes[i].hp.ToString();
        }
    }

    public void CreateCards()
    {
        txt = new Text[cubes.Length];
        for(int i = 0; i < cubes.Length; i++)
        {
            GameObject go = Instantiate(SO.card);
            txt[i] = go.GetComponentInChildren<Text>();
            go.transform.SetParent(gameObject.transform);

            Color txtcolor = (4 * SO.colors[i] + 2 * Color.black) / 6;
            Color bgcolor = (3 * SO.colors[i] + 3 * Color.white) / 6;
            bgcolor.a = bgcolor.a * 0.25f;
            txt[i].color = txtcolor;
            go.GetComponent<Image>().color = bgcolor;
        }
    }
}