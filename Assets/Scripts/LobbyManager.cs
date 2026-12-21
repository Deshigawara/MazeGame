using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Unity.Netcode.Transports.UTP;
using System.Net.Sockets;
using System.Net;
using System.Net.NetworkInformation;

public class LobbyManager : NetworkBehaviour
{
    public GameObject hostButton;
    public GameObject clientButton;
    public GameObject gameStartButton;
    public GameObject shotDownButton;
    public GameObject stageSelect;
    [SerializeField] public Text isHostText;
    bool isHostTextActive = false;
    [SerializeField] public Text isClientText;
    bool isClientTextActive = false;

    public InputField IpInputField;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void OnClickHost()
    {
        if(isHostTextActive)
        {
            return;
        }
        // UnityTransportを取得する
        var hostIP = NetworkManager.Singleton.GetComponent<UnityTransport>();
        hostIP.SetConnectionData("127.0.0.1", 7); // 自分自身のIPアドレスとポート番号をセットする

        // ホストを開始する
        NetworkManager.Singleton.StartHost();
        hostButton.SetActive(false);
        clientButton.SetActive(false);
        gameStartButton.SetActive(true);
        shotDownButton.SetActive(true);
        stageSelect.SetActive(false);

        if (!isHostTextActive)
        {
            isHostText.text = "Host IP : " + GetLocalIPv4();
            isHostTextActive = true;
        }
    }

    public void OnClickClient()
    {
        if(isClientTextActive)
        {
            return;
        }

        var clientIP = NetworkManager.Singleton.GetComponent<UnityTransport>();
        clientIP.SetConnectionData(IpInputField.text.Trim(), 7);

        // クライアントを開始させる
        NetworkManager.Singleton.StartClient();
        hostButton.SetActive(false);
        clientButton.SetActive(false);
        shotDownButton.SetActive(true);
        stageSelect.SetActive(false);

        // クライアントのアドレスを取得する
        var client = NetworkManager.Singleton.GetComponent<UnityTransport>();
        // 接続先のIPアドレスを表示する
        if (!isClientTextActive)
        {
            isClientText.text = "Client IP : " + GetLocalIPv4();
            isHostText.text = "Host IP : " + IpInputField.text.Trim();
            isClientTextActive = true;
        }
    }

    public void OnClickStartGame()
    {
        // 2人揃わないとできないようにする
        if (NetworkManager.Singleton.ConnectedClients.Count < 2)
        {
            return;
        }

        // 自身がホストの場合
        if (NetworkManager.Singleton.IsServer)
        {
            NetworkManager.Singleton.SceneManager.LoadScene("OnlineMazeScene", LoadSceneMode.Single);
        }
    }

    public void OnClickShutdown()
    {
        // ネットワークを停止させる
        NetworkManager.Singleton.Shutdown();
        hostButton.SetActive(true);
        clientButton.SetActive(true);
        gameStartButton.SetActive(false);
        shotDownButton.SetActive(false);
        stageSelect.SetActive(true);
        if(isHostTextActive)
        {
            isHostText.text = "Host IP : ";
            isHostTextActive = false;
        }

        if(isClientTextActive)
        {
            isClientText.text = "Client IP : ";
            isClientTextActive = false;
        }
    }

    string GetLocalIPv4()
    {
        // ネットワークの一覧を取得する
        var address = NetworkInterface.GetAllNetworkInterfaces();
        // ネットワークを1つずつ調べる
        foreach (var networkInterface in address)
        {
            // オフラインだったら抜ける
            if(networkInterface.OperationalStatus != OperationalStatus.Up)
            {
                continue;
            }

            // ゲートウェイの有無を確認する
            if(networkInterface.GetIPProperties().GatewayAddresses.Count == 0)
            {
                continue;
            }

            // IPを取得する
            foreach (var ip in networkInterface.GetIPProperties().UnicastAddresses)
            {
                // IPの種類がIPv4だったとき、かつ自分じゃないとき
                if (ip.Address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ip.Address) && !ip.Address.ToString().StartsWith("169.254."))
                {
                    return ip.Address.ToString();
                }
            }
        }

        return "";
    }

    [Rpc(SendTo.Server)]
    void SendIpToServerRpc(string ip)
    {
        isClientText.text = "Client IP : " + ip;
        SendHostIpToEveryoneRpc(GetLocalIPv4());
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        if(!IsServer)
        {
            SendIpToServerRpc(GetLocalIPv4());
        }
    }

    [Rpc(SendTo.Everyone)]
    void SendHostIpToEveryoneRpc(string ip)
    {
        // 引数のIPを表示する
        isHostText.text = "Host IP : " + ip;
    }
}
