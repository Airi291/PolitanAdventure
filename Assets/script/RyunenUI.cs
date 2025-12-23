using UnityEngine;

public class RyunenUI : MonoBehaviour
{
    public void OnClickNext()
    {
        GameManager.Instance.StartMain();
    }
}
