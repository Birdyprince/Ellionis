using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class Transimap : InteractifBase
{
    public override void BeginInteract()
    {
        ShowText("Press E to exit");
    }
    public override void Interact()
    {
        if (Input.GetKey(KeyCode.E))
        {
            PhotonNetwork.LoadLevel("TransitionMap");
        }
    }
    public override void EndInteract()
    {
        HideText();
    }
}
