using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public ScoreManager scoreManager;
    public Text timeText;
    public Text yearText;
    public Text tanniText;
    public Text scoreText;
    public Slider scoreSlider;
    public Button getTanniButton;

    void Start()
    {
        RefreshUI();
    }

    void Update()
    {
        RefreshUI();
    }

    void RefreshUI()
    {
        GameManager gm = GameManager.Instance;
        ScoreManager sm = ScoreManager.Instance;
        if (gm == null || sm == null) return;

        int t = Mathf.CeilToInt(gm.timeLeft);
        timeText.text = (t / 60) + ":" + (t % 60).ToString("00");

        yearText.text = gm.year + "年生";

        int need = gm.NeedTanni(gm.year);
        tanniText.text = gm.tanni + "/" + need;

        scoreText.text = sm.score.ToString();
        scoreSlider.value = sm.score;

        getTanniButton.gameObject.SetActive(sm.CanGetTanni());
    }

}
