using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public float time;
    public float timeScaling;
    public float timeScaleFactor;

    public static GameManager instance;

    public CubeScript[] cubes;

    public CubeEffectUI CEUI;
    public Leaderboard lb;
    public Canvas canvas;

    public storage SO;

    public Vector3[] spawnLocations;

    public int numCubes;


    // Start is called before the first frame update
    void Start()
    {
        instance = this;

        cubes = new CubeScript[numCubes];

        CEUI.markers = new GameObject[numCubes];

        StartGame();

    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;

        timeScaleFactor = time * timeScaling + 1;
    }

    public void StartGame()
    {
        lb.cubes = new CubeScript[numCubes];

        Vector3[] spawns = spawnLocations;

        Material[] materials = SO.mats;

        for (int i = 0; i < numCubes; i++)
        {
            // initialize cube
            CubeScript cb = Instantiate(SO.cube).GetComponent<CubeScript>();

            // initialize marker
            GameObject m = Instantiate(SO.marker);
            m.transform.SetParent(canvas.transform);

            CEUI.markers[i] = m;

            // add to lb
            cubes[i] = cb;
            lb.cubes[i] = cb;

            // assign material
            cb.mat = SO.mats[i];

            // assign random spawn
            int r = Random.Range(0, spawns.Length);
            cb.transform.position = spawnLocations[r];


            // remove spawn from list
            Vector3[] newspawns = new Vector3[spawns.Length-1];
            for (int j = 0; j < spawns.Length; j++)
            {
                if (j < r)
                {
                    newspawns[j] = spawns[j];
                }
                else if (j > r)
                {
                    newspawns[j - 1] = spawns[j];
                }
            }
            spawns = newspawns;
        }

        lb.CreateCards();
    }
}
