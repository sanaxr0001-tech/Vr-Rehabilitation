using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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

    private void Start()
    {
        StartLevel(0);
    }

    public void StartLevel(int levelIndex)
    {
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
        }
    }

    public void EndLevel(bool passedLevel)
    {
        levelActive = false;
        Debug.Log("Level finished. Level passed " +  passedLevel);

    }



}


