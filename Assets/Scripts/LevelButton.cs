using Oculus.Interaction;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelButton : MonoBehaviour
{
    public int level;
    private LevelManager levelManager;
    private void Awake()
    {
        levelManager = FindAnyObjectByType<LevelManager>();
    }
    public void OnPokeRemoved()
    {
        Debug.Log("On Poke");
        levelManager.StartLevel(level);
    }

}
