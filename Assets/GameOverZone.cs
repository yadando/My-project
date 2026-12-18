using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverZone : MonoBehaviour
{
    [Header("ここにリトライボタンを入れます")]
    public GameObject retryButton; 

    [Header("ここにGameManagerを入れます")]
    public PhotoDropper photoDropper; // ★追加

    void Start()
    {
        if (retryButton != null)
        {
            retryButton.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Rigidbody2D>() != null)
        {
            Debug.Log("ゲームオーバー！！");
            Time.timeScale = 0f;

            if (retryButton != null)
            {
                retryButton.SetActive(true);
            }

            // ★追加：PhotoDropper側のゲームオーバー処理（WIN表示）を呼ぶ
            if (photoDropper != null)
            {
                photoDropper.GameOver();
            }
        }
    }

    public void OnRetryButtonClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}