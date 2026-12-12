using UnityEngine;

public class SignResultManager : MonoBehaviour
{
    public static SignResultManager Instance;

    // 完成した看板画像
    public Sprite SavedImage { get; private set; }

    // 点数
    public int Score { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // シーン移動後も残す
        DontDestroyOnLoad(gameObject);
    }

    // 結果を受け取る
    public void SetResult(Sprite image, int score)
    {
        SavedImage = image;
        Score = score;
    }
}