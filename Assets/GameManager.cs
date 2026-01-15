using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public float time;
    public float timeScaling;
    public float timeScaleFactor;

    public static GameManager instance;


    public Leaderboard lb;

    public storage SO;

    public Vector3[] spawnLocations;

    public int numCubes;


    // Start is called before the first frame update
    void Start()
    {
        instance = this;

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

            // add to lb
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
    }
}
