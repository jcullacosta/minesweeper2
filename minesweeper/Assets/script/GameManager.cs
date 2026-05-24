using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject tilePrefab; // 先ほど作ったプレハブをInspectorでセット
    public int width = 10;
    public int height = 10;
    public int mineCount = 10;

    private Tile[,] board; // 2次元配列で全マスを管理

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        GenerateBoard();
        // この後、地雷の配置(PlaceMines)や数字の計算(CalculateNumbers)を呼び出します
    }

    void GenerateBoard()
    {
        board = new Tile[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // プレハブを生成して並べる
                Vector2 position = new Vector2(x, y);
                GameObject newTile = Instantiate(tilePrefab, position, Quaternion.identity);

                board[x, y] = newTile.GetComponent();
                board[x, y].x = x;
                board[x, y].y = y;
            }
        }

        // カメラの位置を中心に合わせる（幅と高さの半分を指定）
        Camera.main.transform.position = new Vector3((width - 1) / 2f, (height - 1) / 2f, -10f);
    }

    // Tile.csから呼ばれる処理
    public void RevealTile(int x, int y)
    {
        Tile tile = board[x, y];
        tile.isRevealed = true;

        if (tile.isMine)
        {
            // ゲームオーバー処理
            Debug.Log("Game Over!");
        }
        else
        {
            // 周囲の地雷の数を数えて表示する処理
            // もし周囲に地雷がゼロ(0)なら、隣接するマスも自動で開く（再帰処理）
        }
    }
}