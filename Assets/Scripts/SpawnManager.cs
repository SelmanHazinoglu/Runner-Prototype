using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] obstaclePrafabs;
    private Vector3 spawnPos = new Vector3(34, 0, 0);
    private float startDelay = 2;
    private float repeatRate = 2;
    private PlayerControl playerControllerScripts;
    private int randomObstacle;
    void Start()
    {
        playerControllerScripts = GameObject.Find("Player").GetComponent<PlayerControl>();
        InvokeRepeating("SpawnObstacle", startDelay, repeatRate);
    }

    
    void Update()
    {
        
    }
    void SpawnObstacle()
    {
        if(playerControllerScripts.gameOver == false)
        {
            randomObstacle = Random.Range(0, obstaclePrafabs.Length);
            Instantiate(obstaclePrafabs[randomObstacle], spawnPos, obstaclePrafabs[randomObstacle].transform.rotation);
        }
        
    }
}
