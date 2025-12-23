using UnityEngine;

public class ShinkyuUI : MonoBehaviour
{
    public void OnClickNext()
    {
        GameManager.Instance.StartMain();
    }
}
