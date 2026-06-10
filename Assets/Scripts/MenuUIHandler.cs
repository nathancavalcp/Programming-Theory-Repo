using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuUIHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void StartNew()
    {
        string animalTag = EventSystem.current.currentSelectedGameObject.tag; // Récupère le tag du bouton
        Debug.Log(animalTag);
        SceneManager.LoadScene(1);

        MainManager.Instance.chosenAnimal = animalTag;
    }
}
