using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int year = 1; // 1〜5年生
    public int life = 2; // 留年で-1、-1で退学
    public int tanni = 0; // 現在の累積単位
    public int startYearTanni = 0; // 年度開始時点の単位（留年で戻す）

    public float limitTime = 120f; // 制限時間
    public float timeLeft; // 残り時間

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

    void Start()
    {
        StartMain();
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().name != "Main") return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            JudgeAndMoveScene();
        }
    }

    // 年度開始：時間リセット＋開始単位を記録
    public void StartMain()
    {
        // 年度開始時に成績をリセット
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.score = 0;
        }

        startYearTanni = tanni;   // 年度開始時の単位を保存
        timeLeft = limitTime;     // 時間リセット

        if (SceneManager.GetActiveScene().name != "Main")
        {
            SceneManager.LoadScene("Main");
        }
    }

    // 年度終了：判定してシーン移動
    void JudgeAndMoveScene()
    {
        int need = NeedTanni(year);

        // 単位不足 → 留年 or 退学
        if (tanni < need)
        {
            life--;
            tanni = startYearTanni; // 留年なら単位を戻す

            if (life < 0)
                SceneManager.LoadScene("GameOver");
            else
                SceneManager.LoadScene("Ryunen");

            return;
        }

        // 条件達成 & 5年生 → 卒業
        if (year >= 5)
        {
            SceneManager.LoadScene("Graduate");
            return;
        }

        // 条件達成 → 進級
        year++;
        SceneManager.LoadScene("Shinkyu");
    }

    // 単位+1
    public void AddTanni()
    {
        tanni += 1;
        Debug.Log("単位 +1（現在 " + tanni + "）");
    }

    // 学年ごとの累積必要単位
    public int NeedTanni(int y)
    {
        if (y == 1) return 31;
        if (y == 2) return 63;
        if (y == 3) return 100;
        if (y == 4) return 134;
        if (y == 5) return 167;
        return 167;
    }
}
