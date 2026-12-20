using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class OnlineRecursiveBacktracker : NetworkBehaviour
{
    [SerializeField] int width = 21; // マップの横幅
    [SerializeField] int height = 21; // マップの縦幅
    [SerializeField] GameObject wallPrefab;
    [SerializeField] GameObject startPositionPrefab;
    [SerializeField] GameObject goalPositionPrefab;
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] GameObject playerPrefab;
    [SerializeField] Text countDownText;
    [SerializeField] NetworkVariable<int> mazeSeed = new NetworkVariable<int>(-1);

    List<GameObject> gameObjectParentsList = new List<GameObject>(); // 生成したものをまとめる親リスト


    const int WALL = 0; // 壁
    const int PATH = 1; // 通路

    public bool isGameStarted = false;
    float countDownTimer = 3.0f;


    // 4方向を
    Vector2Int[] directionList =
    {
        new Vector2Int(0,-1), // 上
        new Vector2Int(0, 1), // 下
        new Vector2Int(-1,0), // 左
        new Vector2Int(1, 0), // 右
    };

    // マップ生成に必要なマップ
    int[,] map;

    void Awake()
    {
    }

    void Start()
    {
    }

    void Update()
    {
        CountDown();
        CountDownUI();
    }

    void Dig(Vector2Int currentPos)
    {
        while (true)
        {
            // 掘れる方向を集めるリスト
            List<Vector2Int> validDirections = new List<Vector2Int>();
            foreach (var validDirection in directionList)
            {
                Vector2Int nextPos = currentPos + validDirection * 2;
                if ((nextPos.x >= 0 && nextPos.x < width) && (nextPos.y >= 0 && nextPos.y < height))
                {
                    if (map[nextPos.x, nextPos.y] == WALL)
                    {
                        validDirections.Add(validDirection);
                    }
                }
            }

            // 行き止まり判定
            if(validDirections.Count == 0)
            {
                break;
            }

            int validRandom = Random.Range(0, validDirections.Count);
            // 1マス先
            Vector2Int chosenDir = validDirections[validRandom];
            map[chosenDir.x + currentPos.x, chosenDir.y + currentPos.y] = PATH;

            // 2マス先
            Vector2Int nextStep = currentPos + chosenDir * 2;
            map[nextStep.x, nextStep.y] = PATH;

            Dig(nextStep);
        }
    }

    void CountDown()
    {
        if(!isGameStarted)
        {
            countDownTimer -= Time.deltaTime;
        }
        else
        {
            isGameStarted = true;
        }
    }

    void CountDownUI()
    {
        if(countDownText == null)
        {
            return;
        }

        if(countDownTimer > 0)
        {
            countDownText.text = Mathf.CeilToInt(countDownTimer).ToString();
        }
        else
        {
            countDownText.text = "Go!";
            countDownText.gameObject.SetActive(false);
            isGameStarted = true;
        }
    }

    public bool IsWall(int x,int y)
    {
        // 受け取った（x,y）が迷路の範囲外だったら壁と同じ扱いとする
        if(x < 0 || x >= width || y < 0 || y >= height)
        {
            return false;
        }

        if (map[x,y] == WALL)
        {
            return true;
        }

        return false;
    }

    void MazeGenerate(int seed)
    {
        Random.InitState(seed);
        CreateMap();
        // 通路座標リスト
        List<Vector2Int> pathList = new List<Vector2Int>();

        for (int x = 0; x <= width - 1; x++)
        {
            for (int y = 0; y <= height - 1; y++)
            {
                if (map[x, y] == WALL)
                {
                    GameObject wall = Instantiate<GameObject>(wallPrefab, new Vector3(x, y, 0), Quaternion.identity);
                    gameObjectParentsList.Add(wall);
                }
                else
                {
                    pathList.Add(new Vector2Int(x, y));
                }
            }
        }

        // スタート位置
        GameObject start = Instantiate<GameObject>(startPositionPrefab, new Vector3(1, 1, 0), Quaternion.identity);
        GameObject goal = Instantiate<GameObject>(goalPositionPrefab, new Vector3(width - 2, height - 2, 0), Quaternion.identity);
        if (IsServer)
        {
            GameObject player = null;
            GameObject enemy = null;
            foreach (ulong id in NetworkManager.Singleton.ConnectedClientsIds)
            {
                if (id == NetworkManager.Singleton.LocalClientId)
                {
                player = Instantiate<GameObject>(playerPrefab, new Vector3(1, 1, 0), Quaternion.identity);
                player.GetComponent<NetworkObject>().SpawnAsPlayerObject(id);
                }
                else
                {
                enemy = Instantiate<GameObject>(enemyPrefab, new Vector3(width - 2, height - 2, 0), Quaternion.identity);
                enemy.GetComponent<NetworkObject>().SpawnAsPlayerObject(id);
                }
            }

            if(player != null && enemy != null)
            {
                OnlinePlayer p = player.GetComponent<OnlinePlayer>();
                if (p != null)
                {
                    p.mazeGenerator = this;
                    p.goalTransform = goal.transform;
                    p.enemyTransform = enemy.transform;
                }
            }
        }
    }

    void CreateMap()
    {
        map = new int[width, height];

        if (width >= 3 && height >= 3)
        {
            int startX = Random.Range(0, width / 2);
            int startY = Random.Range(0, height / 2);

            int a = (startX * 2) + 1;
            int b = (startY * 2) + 1;

            map[a, b] = PATH;
            Dig(new Vector2Int(a, b));
        }

        for (int x = 1; x < width - 1; x++)
        {
            for (int y = 1; y < height - 1; y++)
            {
                if ((map[x - 1, y] == PATH && map[x + 1, y] == PATH && map[x, y - 1] == WALL && map[x, y + 1] == WALL) || (map[x, y - 1] == PATH && map[x, y + 1] == PATH && map[x - 1, y] == WALL && map[x + 1, y] == WALL))
                {
                    if (map[x, y] == WALL)
                    {
                        if (Random.Range(0, 10) == 0)
                        {
                            map[x, y] = PATH;
                        }
                    }
                }
            }
        }
    }

    void OnMazeSeedChanged(int oldValue, int newValue)
    {
        if(newValue != -1)
        {
            MazeGenerate(newValue);
        }
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        mazeSeed.OnValueChanged += OnMazeSeedChanged;

        if (IsServer)
        {
            mazeSeed.Value = Random.Range(1, 99999);
        }
        else if (mazeSeed.Value != -1)
        {
            MazeGenerate(mazeSeed.Value);
        }
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        mazeSeed.OnValueChanged -= OnMazeSeedChanged;
    }
}
