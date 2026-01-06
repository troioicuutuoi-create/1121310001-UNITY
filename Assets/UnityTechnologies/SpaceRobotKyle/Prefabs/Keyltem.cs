using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Keyltem : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameData.keyCount = Mathf.Min(GameData.keyCount + 1, GameData.keyMax);
            Destroy(gameObject);
        }
    }
}