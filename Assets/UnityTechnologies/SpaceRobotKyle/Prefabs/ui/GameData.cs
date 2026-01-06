using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameData
{
  
    public static int hp = 30;
    public static int hpMax = 100;
    

    public static float hpFillAmount
    {
        get
        {
            return (float)hp / (float)hpMax;
        }
        // Start is called before the first frame update

    }
    public static int keyCount = 0;
    public static int keyMax = 3;

    public static void AddKey()
   
    {
        keyCount += 1;
    }
    public static bool IsDead
    {
        get
        {
            return hp <= 0;
        }
    }

}
