using UnityEngine;
using UnityEngine.UI;

public class LifeUI : MonoBehaviour
{
    [Header("UI Images")]
    public Image heart1;
    public Image heart2;

    void Update()
    {
        if (GameManager.Instance == null) return;
        int life = GameManager.Instance.life;
        heart1.enabled = (life >= 1);
        heart2.enabled = (life >= 2);
    }
}
