using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class Forest : InteractifBase
{
    public override void BeginInteract()
    {
        ShowText("Press E to start level1");
    }
    public override void Interact()
    {
        if (Input.GetKey(KeyCode.E))
        {
            PhotonNetwork.LoadLevel("Niveau 1");
        }
    }
    public override void EndInteract()
    {
        HideText();
    }
}
