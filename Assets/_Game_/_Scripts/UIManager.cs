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
        }
        else {
            authButtons.SetActive(true);
            profileContainer.SetActive(false);
            
        }
    }
}
