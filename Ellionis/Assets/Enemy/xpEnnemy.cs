using System.Collections;
using System.Collections.Generic;
using Character;
using UnityEngine;

public class xpEnnemy : MonoBehaviour
{
    public float xpAmount = 10f;

    private void OnDestroy()
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        
        foreach (GameObject player in players)
        {
            if (player != null)
                player.GetComponent<CharacterCore>().AddExperience(xpAmount);
        }
    }
}
    

