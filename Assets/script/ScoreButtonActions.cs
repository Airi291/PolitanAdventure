using UnityEngine;

public class ScoreButtonActions : MonoBehaviour
{
    public void AddScoreUp()
    {
        ScoreManager.Instance.AddScore(+10);
    }

    public void AddScoreDown()
    {
        ScoreManager.Instance.AddScore(-10);
    }
}
