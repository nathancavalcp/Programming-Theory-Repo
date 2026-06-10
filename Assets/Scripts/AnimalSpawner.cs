using UnityEngine;

public class AnimalSpawner : MonoBehaviour
{
    public GameObject dogPrefab;
    public GameObject foxPrefab;
    public GameObject horsePrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        switch (MainManager.Instance.chosenAnimal)
        {
            case "DogButton":
                dogPrefab.SetActive(true);
                break;
            case "FoxButton":
                foxPrefab.SetActive(true);
                break;
            case "HorseButton":
                horsePrefab.SetActive(true);
                break;
            default:
                Debug.Log("Unknown tag error");
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
