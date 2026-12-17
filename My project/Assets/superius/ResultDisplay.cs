
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultDisplay : MonoBehaviour
{
    [Header("完成した看板画像")]
    [SerializeField] private Image signImage;

    [Header("看板の点数表示")]
    [SerializeField] private TMP_Text signText;

    private void Start()
    {
        // Managerが存在するか確認
        if (SignResultManager.Instance == null)
        {
            Debug.LogError("SignResultManagerがありません！");
            return;
        }

        // 画像を受け取る
        Sprite image = SignResultManager.Instance.SavedImage;

        // 画像が存在するか確認
        if (image == null)
        {
            Debug.LogError("受け取った看板画像が空です！");
            return;
        }

        if (signImage == null)
        {
            Debug.LogError("SignImageが登録されていません！");
            return;
        }

        // 画像を設定
        signImage.sprite = image;
        signImage.color = Color.white;
        signImage.enabled = true;
        signImage.preserveAspect = true;

        // 表示を更新
        signImage.SetAllDirty();
        Canvas.ForceUpdateCanvases();

        Debug.Log("画像設定成功！");
        Debug.Log("画像名：" + image.name);
        Debug.Log("Textureサイズ：" +
            image.texture.width + " × " +
            image.texture.height);

        // 点数を表示
        signText.text =
            "看板点数：" + SignResultManager.Instance.Score + "点";
    }
}