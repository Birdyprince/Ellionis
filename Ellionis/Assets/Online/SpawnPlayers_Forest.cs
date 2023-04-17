using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class SpawnPlayers_Forest : MonoBehaviour
{
    public GameObject player;
    Vector3 spawnPosition;

    void Start()
    {
        var spawnPoint = GameObject
            .Find("GeneratorForest").transform
            .Find("Rooms").transform
            .Find("SpawnRoom - Spawn(forest)").transform
            .Find("SpawnPoint");
        spawnPosition = spawnPoint.position;
        
        PhotonNetwork.Instantiate(player.name, spawnPosition, Quaternion.identity);
    }
}
