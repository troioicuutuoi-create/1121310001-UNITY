using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIKeyCountCtrl : MonoBehaviour
{

    public Image[] keys;
    public GameObject completeImage;
    void Start()
    {
        UpdateKeyUI();
    }

    void Update()
    {
        UpdateKeyUI(); // 撿到鑰匙後立刻更新（課堂最穩）
    }

    public void UpdateKeyUI()
    {
        int count = Mathf.Clamp(GameData.keyCount, 0, keys.Length);

        for (int i = 0; i < keys.Length; i++)
        {
            keys[i].gameObject.SetActive(i < count);
        }
        if (completeImage != null)
        {
            completeImage.SetActive(count >= GameData.keyMax);
        }
    }
}