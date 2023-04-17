using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class SpawnPlayer_Tuto : MonoBehaviour
{
    public GameObject player;
    Vector3 spawnPosition;

    void Start()
    {
        var spawnPoint = GameObject
            .Find("Generator").transform
            .Find("Rooms").transform
            .Find("SpawnRoom - SpawnNv1").transform
            .Find("SpawnPoint");
        spawnPosition = spawnPoint.position;
        
        PhotonNetwork.Instantiate(player.name, spawnPosition, Quaternion.identity);
    }
}
