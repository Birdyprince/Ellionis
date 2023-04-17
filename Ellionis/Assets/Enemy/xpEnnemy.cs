using System.Collections;
using System.Collections.Generic;
using Character;
using UnityEngine;

public class xpEnnemy : MonoBehaviour
{
    public float xpAmount = 10f;

    private void OnDestroy()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.GetComponent<CharacterCore>().AddExperience(xpAmount);
        }
    }
}
    

