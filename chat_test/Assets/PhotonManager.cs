using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using System.Text.RegularExpressions; // https://docko.tistory.com/139

// https://hyokim.tistory.com/3

public class PhotonManager : MonoBehaviourPunCallbacks
{
    public TextMeshProUGUI connectionStatus;
    public TextMeshProUGUI idText;
    public Button loginBtn;
    public TMP_InputField inputField;
    public Canvas login_canvas;
    ChatManager cm;

    void Start()
    {
        cm = GetComponent<ChatManager>();
        PhotonNetwork.ConnectUsingSettings();
        loginBtn.interactable = false;
        connectionStatus.text = "Connecting to master server..";
        Debug.Log(connectionStatus.text);
    }

    public void Connect()
    {
            PhotonNetwork.LocalPlayer.NickName = idText.text;
            loginBtn.interactable = false;

            if (PhotonNetwork.IsConnected)
            {
                connectionStatus.text = "Entering room..";
                Debug.Log(connectionStatus.text);
                PhotonNetwork.JoinRandomRoom();
            }
            else
            {
                connectionStatus.text = "(offline) connecting failed..";
                Debug.Log(connectionStatus.text);
                PhotonNetwork.ConnectUsingSettings();
            }
    }

    public override void OnConnectedToMaster()
    {
        loginBtn.interactable = true;
        connectionStatus.text = "(online) Conneted to master servert";
        Debug.Log(connectionStatus.text);
    }
    public override void OnDisconnected(DisconnectCause cause)
    {
        loginBtn.interactable = false;
        connectionStatus.text = "(offline) connecting failed..";
        Debug.Log(connectionStatus.text);
        PhotonNetwork.ConnectUsingSettings();
    }
    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        connectionStatus.text = "Creating new room..";
        Debug.Log(connectionStatus.text);
        PhotonNetwork.CreateRoom(null, new RoomOptions { MaxPlayers = 8 });
        // MaxPlayers를 0으로 하면 제한없음
    }

    public override void OnJoinedRoom()
    {
        connectionStatus.text = "welcome!";
        Debug.Log(connectionStatus.text);
        login_canvas.enabled = false;
    }
}