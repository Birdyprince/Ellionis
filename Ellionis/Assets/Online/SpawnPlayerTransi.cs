using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class SpawnPlayerTransi : MonoBehaviour
{
    public GameObject player;
    Vector3 spawnPosition;

    void Start()
    {
        var spawnPoint = GameObject.Find("SpawnPlayer");
        PhotonNetwork.Instantiate(player.name, spawnPosition, Quaternion.identity);
    }
    
}
