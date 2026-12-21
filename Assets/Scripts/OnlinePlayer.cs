using UnityEngine;
using Unity.Netcode;

public class OnlinePlayer : NetworkBehaviour
{
    [SerializeField] public OnlineRecursiveBacktracker mazeGenerator;
    [SerializeField] float moveSpeed = 5f;

    public Transform goalTransform;
    public Transform enemyTransform;
    Vector2Int moveDir = Vector2Int.zero;
    Vector2Int position = new Vector2Int();

    bool isGameEnd = false;
    [SerializeField]bool isSeeker = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if(mazeGenerator == null)
        {
            mazeGenerator = FindAnyObjectByType<OnlineRecursiveBacktracker>();
            return;
        }

        if(!mazeGenerator.isGameStarted)
        {
            return;
        }

        if(IsServer && !isSeeker)
        {
        OriginalCollsion();    
        }

        if(IsOwner)
        {
        Move();
        }
    }

    void GetKeyInput()
    {
        // キーボードを離しても進み続けないようにする
        moveDir = Vector2Int.zero;

        // キーボード入力
        if (Input.GetKey(KeyCode.W))
        {
            moveDir = new Vector2Int(0,1);
        }
        else if(Input.GetKey(KeyCode.S))
        {
            moveDir = new Vector2Int(0, -1);
        }
        else if(Input.GetKey(KeyCode.A))
        {
            moveDir = new Vector2Int(-1, 0);
        }
        else if(Input.GetKey(KeyCode.D))
        {
            moveDir = new Vector2Int(1, 0);
        }
    }

    void ContactWall()
    {
        // 壁がなかったら移動する
        if(!mazeGenerator.IsWall(position.x + moveDir.x,position.y + moveDir.y))
        {
            position += moveDir;
        }
    }

    void Move()
    {
        // Z軸以外を指定した位置を作成
        Vector3 targetPos = new Vector3(position.x, position.y, transform.position.z);
        if (Vector3.Distance(transform.position, targetPos) < 0.01f)
        {
            GetKeyInput();
            ContactWall();
        }
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        // ターゲットのポジションから自身の位置を減らすことによって向きを決める
        Vector3 dir = targetPos - transform.position;
        const float NEARLY_ZERO = 0.001f; // ほぼゼロとみなすための変数
        if (dir.sqrMagnitude > NEARLY_ZERO)
        {
            // オブジェクトの上方向をターゲットに向ける
            transform.up = dir.normalized;
        }
    }

    void OriginalCollsion()
    {
        /// 中心同士の距離
        const float DISTANCE_BETWEEN_THE_CENTERS = 0.4f;
        // 敵との判定
        if (enemyTransform != null && Vector3.Distance(transform.position, enemyTransform.position) < DISTANCE_BETWEEN_THE_CENTERS && !isGameEnd)
        {
            Debug.Log("Game Over");
            isGameEnd = true;
            NetworkManager.Singleton.SceneManager.LoadScene("GameOver", UnityEngine.SceneManagement.LoadSceneMode.Single);
        }

        // ゴールとの判定
        if (goalTransform != null && Vector3.Distance(transform.position, goalTransform.position) < DISTANCE_BETWEEN_THE_CENTERS && !isGameEnd)
        {
            Debug.Log("Game Clear");
            isGameEnd = true;
            NetworkManager.Singleton.SceneManager.LoadScene("GameClear", UnityEngine.SceneManagement.LoadSceneMode.Single);
        }

    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        position = new Vector2Int(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));
    }
}
