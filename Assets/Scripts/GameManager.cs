using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Transform startingPoint;
    public float lerpSpeed;
    public float score;
    private PlayerControl playerControlScript;
    void Start()
    {
        playerControlScript = GameObject.Find("Player").GetComponent<PlayerControl>();
        score = 0;

        playerControlScript.gameOver = true;
        StartCoroutine(PlayIntro());
    }


    void Update()
    {
        if (!playerControlScript.gameOver)
        {
            if (playerControlScript.doubleSpeed)
            {
                score += 2;
            }
            else
            {
                score++;
            }
            Debug.Log("Score:" + score);
        }
       
        
        
           

    }
    IEnumerator PlayIntro()
    {
        Vector3 startPos = playerControlScript.transform.position;
        Vector3 endPos = startingPoint.position;
        float journeyLength = Vector3.Distance(startPos, endPos);
        float startTime = Time.time;
        float distanceCovered = (Time.time - startTime) * lerpSpeed;
        float fractionOfJourney = distanceCovered / journeyLength;
        playerControlScript.GetComponent<Animator>().SetFloat("Speed_Multiplier",
        0.5f);
        while (fractionOfJourney < 1)
        {
            distanceCovered = (Time.time - startTime) * lerpSpeed;
            fractionOfJourney = distanceCovered / journeyLength;
            playerControlScript.transform.position = Vector3.Lerp(startPos, endPos,
            fractionOfJourney);
            yield return null;
        }
        playerControlScript.GetComponent<Animator>().SetFloat("Speed_Multiplier",
        1.0f);
        playerControlScript.gameOver = false;
    }
}
