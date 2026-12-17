using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class ResultDisplay : MonoBehaviour
{
    [Header("完成した看板画像")]
    [SerializeField] private UnityEngine.UI.Image signImage;

    [Header("看板の点数表示")]
    [SerializeField] private  TMP_Text  signText;

    //private void Start()
    //{
    //    if(SignResultManager.Instance == null)
    //    {
    //        Debug.LogError("SignResultManagerがありません");
    //        return;
    //    }
    //    Debug.Log("保存画像：" + SignResultManager.Instance.SavedImage);
    //    Debug.Log("点数：" + SignResultManager.Instance.Score);
    //    signImage.sprite = SignResultManager.Instance.SavedImage;
    //    signText.text = "看板点数:" + SignResultManager.Instance.Score + "点";
    //}
    private void Start()
    {
        if (SignResultManager.Instance == null)
        {
            Debug.LogError("SignResultManagerがありません！");
            return;
        }

        Sprite image = SignResultManager.Instance.SavedImage;

        Debug.Log("受け取った画像：" + image);

        if (image != null)
        {
            Debug.Log("画像サイズ：" +
                image.texture.width + " × " +
                image.texture.height);
        }

        signImage.sprite = image;
        signImage.color = Color.white;
        signImage.enabled = true;

        signText.text =
            "看板点数：" + SignResultManager.Instance.Score + "点";
    }
}