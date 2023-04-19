using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class Didactiel : InteractifBase
{
    public override void BeginInteract()
    {
        ShowText("Press E to start didactiel");
    }
    public override void Interact()
    {
        if (Input.GetKey(KeyCode.E))
        {
            PhotonNetwork.LoadLevel("Didactiel");
        }
    }
    public override void EndInteract()
    {
        HideText();
    }
}
