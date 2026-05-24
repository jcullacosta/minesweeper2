using UnityEngine;

public class Tile : MonoBehaviour
{
    public int x, y;
    public bool isMine = false;
    public bool isRevealed = false;
    public bool isFlagged = false;
    private SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent();        
    }
    void OnMouseOver()
    {
        if (isRevealed) return;

        // 左クリック（開く）
        if (Input.GetMouseButtonDown(0) && !isFlagged)
        {
            // GameManagerに「自分がクリックされた」と伝える処理を後で書きます
            GameManager.Instance.RevealTile(x, y);
        }
        // 右クリック（旗を立てる/外す）
        else if (Input.GetMouseButtonDown(1))
        {
            isFlagged = !isFlagged;
            // 旗の画像切り替え処理などをここに入れます
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
