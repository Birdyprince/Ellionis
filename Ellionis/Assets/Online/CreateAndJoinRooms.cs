using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using TMPro;

namespace Online
{
    public class CreateAndJoinRooms : MonoBehaviourPunCallbacks
    {
        public TMP_InputField input;

        public void CreateRoom()
        {
            if (input.text.Length >= 2)
            {
                PhotonNetwork.CreateRoom(input.text);
            }
        }

        public void JoinRoom()
        {
            if (input.text.Length >= 2)
            {
                PhotonNetwork.JoinRoom(input.text);
            }
        }

        public override void OnJoinedRoom()
        {
            PhotonNetwork.LoadLevel("TransitionMap");
        }
    }
}
