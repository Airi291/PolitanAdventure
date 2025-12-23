using UnityEngine;

public class GetTanniButton : MonoBehaviour
{
    public ScoreManager scoreManager; // Inspectorに残っていてもOK（使わない）

    public void OnClick()
    {
        ScoreManager sm = ScoreManager.Instance;
        if (sm == null) return;

        // 成績が足りなければ何もしない
        if (!sm.CanGetTanni()) return;

        // 単位を増やす
        GameManager.Instance.AddTanni();

        // score を消費
        sm.ConsumeScoreForTanni();

        Debug.Log("単位取得成功");
    }
}
