using System;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    GameObject authButtons;

    [SerializeField]
    GameObject profileContainer;

    // Update is called once per frame
    void Update()
    {
        if (PlayerPrefs.HasKey("token"))
        {
            authButtons.SetActive(false);
            profileContainer.SetActive(true);
            GetProfile();
        }
        else {
            authButtons.SetActive(true);
            profileContainer.SetActive(false);
            
        }
    }

    void GetProfile()
    {


        profileContainer.GetComponentsInChildren<Text>()[0].text =  PlayerPrefs.GetString("username");
        profileContainer.GetComponentsInChildren<Text>()[1].text = "Level 1-1";
    }
}
