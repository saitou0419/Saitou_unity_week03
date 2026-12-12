using UnityEngine;

public class Finish:MonoBehaviour
{
    [Header("確認画像")]
    [SerializeField] private GameObject finishPanel;

    private void Start()
    {
        // 最初は確認画面を非表示
        finishPanel.SetActive(false);
    }
    public void ShowConfirm()
    {
        finishPanel.SetActive(true);
    }
    public void CancelFinish()
    {
        finishPanel.SetActive(false);
    }
    
}
