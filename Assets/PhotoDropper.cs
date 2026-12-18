using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class PhotoDropper : MonoBehaviour
{
    [Header("落とす写真のプレハブ")]
    public GameObject[] photoPrefabs; 
    
    [Header("UIの割り当て")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI turnText;     // ★追加：ターン表示用
    public TextMeshProUGUI gameOverText; // ★追加：ゲームオーバー表示用
    
    private GameObject currentPhoto;
    private int score = 0;
    private bool isDragging = false;
    
    private int currentPlayer = 1;       // ★追加：現在のプレイヤー（1 or 2）
    private bool isGameOver = false;     // ★追加：ゲームオーバー判定

    void Start()
    {
        Time.timeScale = 1f;
        
        // 最初はゲームオーバーの文字を隠す
        if (gameOverText != null) gameOverText.gameObject.SetActive(false);
        
        UpdateScoreDisplay();
        UpdateTurnDisplay();
        SpawnNextPhoto();
    }

    void Update()
    {
        if (isGameOver) return; // ゲームオーバー時は操作できないようにする

        // ★落下判定：すべての写真の位置をチェック
        GameObject[] allPhotos = GameObject.FindGameObjectsWithTag("Photo");
        foreach (GameObject photo in allPhotos)
        {
            // まだ落としていない（指で操作中の）写真は除外
            if (photo == currentPhoto) continue;

            // 写真が画面の下の方（Y座標が -7 より下）に落ちたらゲームオーバー
            // ※土台の位置によって -7 を -10 などに調整してください
            if (photo.transform.position.y < -7f)
            {
                GameOver();
                return;
            }
        }

        if (currentPhoto != null)
        {
            float spawnY = Camera.main.transform.position.y + Camera.main.orthographicSize - 1.5f;

            bool isOverUI = false;
            if (EventSystem.current.IsPointerOverGameObject()) isOverUI = true;
            if (Input.touchCount > 0 && EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId)) isOverUI = true;

            if (Input.GetMouseButtonDown(0))
            {
                if (!isOverUI) isDragging = true;
            }

            if (isDragging && Input.GetMouseButton(0))
            {
                Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                currentPhoto.transform.position = new Vector3(mousePos.x, spawnY, 0);
            }
            else if (!isDragging)
            {
                currentPhoto.transform.position = new Vector3(0, spawnY, 0);
            }

            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Space))
            {
                RotatePhoto();
            }

            if (Input.GetMouseButtonUp(0))
            {
                if (isDragging)
                {
                    currentPhoto.GetComponent<Rigidbody2D>().gravityScale = 0.5f; 
                    currentPhoto = null;
                    isDragging = false; 
                    
                    score++; 
                    UpdateScoreDisplay(); 

                    Invoke("SpawnNextPhoto", 1.5f);
                }
            }
        }
    }

    public void RotatePhoto()
    {
        if (currentPhoto != null && !isGameOver)
        {
            currentPhoto.transform.Rotate(0, 0, 45f);
        }
    }

    void SpawnNextPhoto()
    {
        if (isGameOver) return; 

        // ★ここでプレイヤーのターンを切り替える（1.5秒経過後）
        if (score > 0) 
        {
            currentPlayer = (currentPlayer == 1) ? 2 : 1;
            UpdateTurnDisplay();
        }

        int randomIndex = Random.Range(0, photoPrefabs.Length);
        GameObject selectedPrefab = photoPrefabs[randomIndex];
        float spawnY = Camera.main.transform.position.y + Camera.main.orthographicSize - 1.5f;
        currentPhoto = Instantiate(selectedPrefab, new Vector3(0, spawnY, 0), Quaternion.identity);
        currentPhoto.GetComponent<Rigidbody2D>().gravityScale = 0f;
    }

    void UpdateScoreDisplay()
    {
        if (scoreText != null) scoreText.text = "score: " + score;
    }

    // ★ターン表示の更新
    void UpdateTurnDisplay()
    {
        if (turnText != null)
        {
            if (currentPlayer == 1)
            {
                turnText.text = "player 1";
                turnText.color = Color.red; // 1Pは赤
            }
            else
            {
                turnText.text = "player 2";
                turnText.color = Color.blue; // 2Pは青
            }
        }
    }

    // ★ゲームオーバー処理
    // ★「public」を追加して GameOverZone から呼べるようにする
    public void GameOver()
    {
        isGameOver = true;
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
            
            // 落とした人(currentPlayer)の相手を勝者にする
            int winner = (currentPlayer == 1) ? 2 : 1;
            gameOverText.text = "player" + winner + " WIN";
            gameOverText.color = (winner == 1) ? Color.red : Color.blue;
        }
    }
}