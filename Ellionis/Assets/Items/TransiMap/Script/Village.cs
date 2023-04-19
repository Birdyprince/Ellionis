using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class Village : InteractifBase
{
    public override void BeginInteract()
    {
        ShowText("Press E to go to the village");
    }
    public override void Interact()
    {
        if (Input.GetKey(KeyCode.E))
        {
            PhotonNetwork.LoadLevel("Village");
        }
    }
    public override void EndInteract()
    {
        HideText();
    }
}
