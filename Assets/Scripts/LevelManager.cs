using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LevelManager : MonoBehaviour
{
    [Serializable]
    public class Level
    {
        public string name;
        public float targetDistance;
        public float timeLimit;
    }

    [SerializeField]
    public Level[] levels;


    public float currentTargetDistance;
    public float currentTimeLimit;
    private float currentTimeElapsed;

    public float distanceTravelled;

    private bool levelActive;

    public TextMeshProUGUI timeRemainingUI;
    public TextMeshProUGUI distanceRemainingUI;

    public TextMeshProUGUI outcomeUI;


    private void Start()
    {
        //StartLevel(0);
    }

    public void StartLevel(int levelIndex)
    {
        timeRemainingUI.enabled = true;
        distanceRemainingUI.enabled = true;

        outcomeUI.text = "";       

        currentTargetDistance = levels[levelIndex].timeLimit;
        currentTimeLimit = levels[levelIndex].timeLimit;
        currentTimeElapsed = 0f;
        levelActive = true;
        Debug.Log("Level Started");
    }

    private void Update()
    {
        if (levelActive)
        {
            if(distanceTravelled > currentTargetDistance)
            {
                EndLevel(true);
            }

            currentTimeElapsed += Time.deltaTime;

            if(currentTimeElapsed > currentTimeLimit)
            {
                EndLevel(false);
            }

            float timeRounded = currentTimeLimit - currentTimeElapsed;
            timeRounded = Mathf.Round(timeRounded * 10) /10f;

            timeRemainingUI.text = timeRounded.ToString();
            distanceRemainingUI.text = (currentTargetDistance - distanceTravelled).ToString();
        }
    }

    public void EndLevel(bool passedLevel)
    {
        timeRemainingUI.enabled = false;
        distanceRemainingUI.enabled = false;

        if (passedLevel)
        {
            outcomeUI.text = "Level Complete";
        }
        else
            outcomeUI.text = "Level Failed";

        levelActive = false;
        Debug.Log("Level finished. Level passed " +  passedLevel);

    }



}


