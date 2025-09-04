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
        levelManager.AddLevelButton(gameObject.transform.GetChild(1).gameObject);

    }
    public void OnPokeRemoved()
    {
        Debug.Log("On Poke");
        levelManager.StartLevel(level);
    }

}
