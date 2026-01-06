using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIGameOverCtrl : MonoBehaviour
{
    public GameObject gameOverImage;

    void Start()
    {
        gameOverImage.SetActive(false);
    }

    void Update()
    {
        if (GameData.IsDead)
        {
            gameOverImage.SetActive(true);
        }
    }
}
