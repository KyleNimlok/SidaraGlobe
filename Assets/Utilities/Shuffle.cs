using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Shuffler
{
    public static void Shuffle<GameObject>(this IList<GameObject> list)
    {
        System.Random rand = new System.Random();

        int n = list.Count;

        for(int i = list.Count - 1; i > 0; i--)
        {
            int k = rand.Next(i + 1);
            (list[i], list[k]) = (list[k], list[i]);
        }
    }
}
