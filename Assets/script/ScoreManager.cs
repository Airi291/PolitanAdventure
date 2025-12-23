using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    public int score = 0; // 現在の成績
    public int maxScore = 100; // 成績の上限値

    void Awake()
    {
        // すでにインスタンスが存在する場合は自分を破棄シーン遷移時に複数生成されるのを防ぐ）
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddScore(int value)
    {
        score += value;
        ClampScore();
    }

    void ClampScore()
    {
        // 成績を 0〜maxScore の範囲に収める
        if (score > maxScore) score = maxScore;
        if (score < 0) score = 0;
    }
    public bool CanGetTanni()
    {
        // 単位を取得できるかどうか
        return score >= 60;
    }

    public void ConsumeScoreForTanni()
    {
        //  単位取得時に成績を消費
        score -= 60;
        ClampScore();
    }
}
