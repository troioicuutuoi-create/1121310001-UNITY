using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIHpBarCtrl : MonoBehaviour
{
    [Header("¦å±øUI¤¸¥ó")]
    public Image hpBarImg;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        hpBarImg.fillAmount = GameData.hpFillAmount;
    }
}
