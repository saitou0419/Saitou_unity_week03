
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SignImageSaver : MonoBehaviour
{
    [Header("撮影用カメラ")]
    [SerializeField] private Camera saveCamera;

    [Header("画像サイズ")]
    [SerializeField] private int imageWidth = 1024;
    [SerializeField] private int imageHeight = 1024;

    [Header("点数")]
    [SerializeField] private int score = 100;


    // 完成した看板を保存する
    public void SaveSign()
    {
        StartCoroutine(CaptureSign());
    }

    private IEnumerator CaptureSign()
    {
        // 画面の更新を待つ
        yield return new WaitForEndOfFrame();

        // 撮影用の画像を用意
        RenderTexture renderTexture = new RenderTexture( imageWidth,imageHeight, 24, RenderTextureFormat.ARGB32 );

        RenderTexture previousTarget = saveCamera.targetTexture;
        RenderTexture previousActive = RenderTexture.active;

        // カメラで撮影
        saveCamera.targetTexture = renderTexture;
        saveCamera.Render();

        RenderTexture.active = renderTexture;

        // 撮影画像をTexture2Dに変換
        Texture2D image = new Texture2D( imageWidth, imageHeight, TextureFormat.RGBA32, false );

        image.ReadPixels( new Rect(0, 0, imageWidth, imageHeight), 0,  0  );

        image.Apply();

        // PNG形式で保存
        string path = Path.Combine( Application.persistentDataPath, "SavedSign.png" );

        byte[] bytes = image.EncodeToPNG();
        File.WriteAllBytes(path, bytes);

        Debug.Log("看板を保存しました！");
        Debug.Log("保存場所：" + path);

        Sprite savedSprite = Sprite.Create(image, new Rect(0, 0, imageWidth, imageHeight),new Vector2(0.5f, 0.5f));

        if (SignResultManager.Instance != null)
        {
            SignResultManager.Instance.SetResult(savedSprite, score);

            Debug.Log("画像を渡しました：" + savedSprite);
            Debug.Log("点数を渡しました：" + score);
        }
        else
        {
            Debug.LogError("SignResultManagerが見つかりません");
        }


            // カメラ設定を元に戻す
        saveCamera.targetTexture = previousTarget;
        RenderTexture.active = previousActive;
        renderTexture.Release();
        Destroy(renderTexture);
        Destroy(image);
      

        SceneManager.LoadScene("Result");

    }
}
