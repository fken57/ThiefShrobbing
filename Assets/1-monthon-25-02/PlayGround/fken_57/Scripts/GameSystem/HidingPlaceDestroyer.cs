using UnityEngine;
using System.Collections.Generic;

public class HidingPlaceDestroyer : MonoBehaviour
{
    private GameObject[] hidingPlaces;
    private int maxHidingPlaces;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject[] hidingPlaces = GameObject.FindGameObjectsWithTag("HidingPlace");
        maxHidingPlaces = hidingPlaces.Length;
        var x= TitleDifficulty.Instance.GetTitleDifficulty();
        if(x==1)
        {
            return;
        }
        for (int i = 0; i < maxHidingPlaces / (4 - x); i++)
        {
            int randomIndex = Random.Range(0, hidingPlaces.Length);
            Destroy(hidingPlaces[randomIndex]);
            var tempList = new List<GameObject>(hidingPlaces);
            tempList.RemoveAt(randomIndex);
            hidingPlaces = tempList.ToArray();
        }
    }

    // Update is called once per frame
}
