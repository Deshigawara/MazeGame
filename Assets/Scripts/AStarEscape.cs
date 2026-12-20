using System.Collections.Generic;
using UnityEngine;

public class AStarEscape : MonoBehaviour
{
    [SerializeField] public Transform goalTransform;
    [SerializeField] public RecursiveBacktracker mazeGenerator;
    [SerializeField] float timer;
    [SerializeField] float moveSpeed = 3.0f;
    [SerializeField] public Transform enemyTransform;
    bool isGameEnd = false;

    // リスト達
    List<Vector2Int> positionList = new List<Vector2Int>(); // 候補のグリッド座標を入れるリスト
    List<float> costList = new List<float>(); // 合計推定コストを入れるリスト
    List<float> gCostList = new List<float>(); // スタートからの移動コストを入れるリスト
    List<Vector2Int> parentList = new List<Vector2Int>(); // そのマスの親座標を入れるリスト
    List<Vector2Int> route = new List<Vector2Int>();
    List<Vector2Int> closedList = new List<Vector2Int>(); // 探索が終わった座標を入れるリスト
    List<Vector2Int> closedParentList = new List<Vector2Int>(); // 探索が終わった座標の親座標を入れるリスト

    void Start()
    {
    }

    void Update()
    {
        if (mazeGenerator == null || goalTransform == null)
        {
            return;
        }

        TimeofAstar();
        Move();
        OriginalCollsion();
    }

    void TimeofAstar()
    {
        const float INITAL_TIMER = 0.5f;
        const float TIMER_SPEED = 1.0f;
        if (timer > 0.0f)
        {
            timer -= Time.deltaTime * TIMER_SPEED;
        }
        else
        {
            Astar();
            timer = INITAL_TIMER;
        }

    }

    void Astar()
    {
        if (goalTransform == null || 
            mazeGenerator == null ||
            !mazeGenerator.isGameStarted ||
            isGameEnd)
        {
            return;
        }

        float gridSize = 1.0f; // グリッドの大きさ

        Vector2Int myGridPositionNode = new Vector2Int(Mathf.RoundToInt(transform.position.x / gridSize), Mathf.RoundToInt(transform.position.y / gridSize));
        Vector2Int goalofGridNode = new Vector2Int(Mathf.RoundToInt(goalTransform.position.x / gridSize), Mathf.RoundToInt(goalTransform.position.y / gridSize));
        // 経路探索のためのグリッド位置の配列（2D仕様のため、xとyのみ）
        Vector2Int serchofGridNode;
        Vector2Int[] node =
        {
            new Vector2Int(0,-1),
            new Vector2Int(0,1),
            new Vector2Int(-1,0),
            new Vector2Int(1,0)
        };

        Vector2Int enemyGridNode = Vector2Int.zero;
        if (enemyTransform != null)
        {
            enemyGridNode = new Vector2Int(Mathf.RoundToInt(enemyTransform.position.x / gridSize), Mathf.RoundToInt(enemyTransform.position.y / gridSize));

        }
        // プレイヤーのグリッド位置の配列（2D仕様のため、xとyのみ）
        float gCost = 0.0f, hCost = 0.0f, fCost = 0.0f; // gコスト、hコスト、fコストをそれぞれ保持しておくための変数（不定値であるのを防止するために初期化）
        const float BASE_MOVE_COST = 1.0f;
        const float INITIAL_G_COST = 0.0f;
        // xとyのそれぞれのマス目の距離を求める
        int diffX = Mathf.Abs(myGridPositionNode.x - goalofGridNode.x);
        int diffY = Mathf.Abs(myGridPositionNode.y - goalofGridNode.y);
        int diff = diffX + diffY;

        // リストの初期化
        positionList.Clear();
        costList.Clear();
        gCostList.Clear();
        closedList.Clear();
        closedParentList.Clear();
        route.Clear();
        parentList.Clear();

        // スタート地点（敵の現在地）をオープンリストへ登録する
        positionList.Add(myGridPositionNode);
        costList.Add(diff);
        parentList.Add(myGridPositionNode);
        gCostList.Add(INITIAL_G_COST);

        const int WHILE_COUNTER_LIMIT = 500;
        int whileCounter = 0;

            while (costList.Count > 0)
            {
                int minIndex = 0; // 最小インデックス
                float minCost = costList[0]; // コストリストの最小値を保っておく
                float parentGCost = gCostList[minIndex]; // 選ばれた親ノードのGコスト

                for (int i = 0; i < costList.Count; i++)
                {
                    if (minCost > costList[i])
                    {
                        minCost = costList[i];
                        minIndex = i;
                    }
                }

                serchofGridNode = positionList[minIndex];
                parentGCost = gCostList[minIndex];
                Vector2Int parentNodePos = parentList[minIndex];

                closedParentList.Add(parentNodePos);
                closedList.Add(serchofGridNode);

                positionList.RemoveAt(minIndex);
                costList.RemoveAt(minIndex);
                gCostList.RemoveAt(minIndex);
                parentList.RemoveAt(minIndex);

                if (serchofGridNode == goalofGridNode)
                {
                    // 逆戻り専用の変数
                    Vector2Int current = new Vector2Int(goalofGridNode.x, goalofGridNode.y);
                    route.Add(current); // 逆戻りを入れる

                    while (true)
                    {
                        // 現在の座標が自身の位置と一致していた時
                        if (current == myGridPositionNode)
                        {
                            break; // 処理をスキップする
                        }
                        // currentがmyGridPositionNodeに辿り着くまで繰り返す
                        // m_closedListがcurrentと同じ座標かを探す
                        for (int i = 0; i < closedList.Count; i++)
                        {
                            // m_closedListのインデックスがcurrentと同じ座標だった場合
                            if (closedList[i] == current)
                            {
                                // いける場所として格納する
                                route.Add(closedParentList[i]);
                                current = closedParentList[i];
                                break;
                            }
                        }
                    }

                    route.Reverse();

                    if (route.Count > 0 && route[0] == myGridPositionNode)
                    {
                        route.RemoveAt(0);
                    }
                    break;
                }

                // 4方向（上下左右）をループさせる
                for (int i = 0; i < 4; i++)
                {
                    Vector2Int nextPos = serchofGridNode + node[i];
                    if (mazeGenerator.IsWall(nextPos.x, nextPos.y))
                    {
                        continue;
                    }

                    if (closedList.Contains(nextPos))
                    {
                        continue;
                    }

                    Vector2Int prevDir = serchofGridNode - parentNodePos;
                    gCost = parentGCost + BASE_MOVE_COST;
                    const int DANGER_RANGE = 5;
                    if (prevDir != node[i])
                    {
                        gCost += 0.5f;
                    }

                    int distToEnemy = Mathf.Abs(nextPos.x - enemyGridNode.x) + Mathf.Abs(nextPos.y - enemyGridNode.y);
                    if(distToEnemy < DANGER_RANGE)
                    {
                        gCost += (DANGER_RANGE - distToEnemy) * 10.0f;
                    }

                    hCost = (Mathf.Abs(goalofGridNode.x - nextPos.x) + Mathf.Abs(goalofGridNode.y - nextPos.y));
                    fCost = gCost + hCost;

                    int foundIndex = positionList.IndexOf(nextPos);
                    if (foundIndex != -1)
                    {
                        if (gCost < gCostList[foundIndex])
                        {
                            gCostList[foundIndex] = gCost;
                            costList[foundIndex] = fCost;
                            parentList[foundIndex] = new Vector2Int(serchofGridNode[0], serchofGridNode[1]);
                        }
                    }
                    else
                    {
                        costList.Add(fCost);
                        positionList.Add(nextPos);
                        parentList.Add(serchofGridNode);
                        gCostList.Add(gCost);
                    }

                }
                whileCounter++;
                if (whileCounter >= WHILE_COUNTER_LIMIT)
                {
                    break;
                }
            }
        
    }

    void Move()
    {
        const float NEARLY_ZERO = 0.001f;
        if (route == null || route.Count == 0)
        {
            return;
        }

        if (transform.position.x == route[0].x && transform.position.y == route[0].y)
        {
            route.RemoveAt(0);
        }

        if (route.Count == 0)
        {
            return;
        }

        Vector3 targetPos = new Vector3(route[0].x, route[0].y, transform.position.z);
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < NEARLY_ZERO)
        {
            route.RemoveAt(0);
        }

        Vector3 dir = targetPos - transform.position;
        if (dir.sqrMagnitude > NEARLY_ZERO)
        {
            transform.up = dir.normalized;
        }
    }

    void OriginalCollsion()
    {
        /// 中心同士の距離
        const float DISTANCE_BETWEEN_THE_CENTERS = 0.8f;
        // 敵との判定
        if (enemyTransform != null && Vector3.Distance(transform.position, enemyTransform.position) < DISTANCE_BETWEEN_THE_CENTERS && !isGameEnd)
        {
            Debug.Log("Game Over");
            isGameEnd = true;
            mazeGenerator.ResetMaze();
        }

        // ゴールとの判定
        if (goalTransform != null && Vector3.Distance(transform.position, goalTransform.position) < DISTANCE_BETWEEN_THE_CENTERS && !isGameEnd)
        {
            Debug.Log("Game Clear");
            isGameEnd = true;
            mazeGenerator.ResetMaze();
        }
    }

}

