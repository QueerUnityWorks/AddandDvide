using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    /// <summary>
    /// 按 Build Settings 中的场景索引跳转。
    /// 可直接绑定到 Button 的 OnClick(int)。
    /// </summary>
    public void LoadSceneById(int sceneId)
    {
        if (sceneId < 0 || sceneId >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError($"场景跳转失败：索引 {sceneId} 不在 Build Settings 中。", this);
            return;
        }

        NotifySceneChanged(SceneUtility.GetScenePathByBuildIndex(sceneId));
        SceneManager.LoadScene(sceneId);
    }

    /// <summary>
    /// 按场景名称或场景路径跳转。
    /// 目标场景必须已添加到 Build Settings。
    /// </summary>
    public void LoadSceneByName(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("场景跳转失败：场景名称不能为空。", this);
            return;
        }

        sceneName = sceneName.Trim();

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"场景跳转失败：场景 \"{sceneName}\" 不在 Build Settings 中。", this);
            return;
        }

        NotifySceneChanged(sceneName);
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>按索引跳转，供代码调用。</summary>
    public void LoadScene(int sceneId) => LoadSceneById(sceneId);

    /// <summary>按名称或路径跳转，供代码调用。</summary>
    public void LoadScene(string sceneName) => LoadSceneByName(sceneName);

    /// <summary>跳转前广播场景类型，供 AudioManager 等模块切换音乐。</summary>
    private static void NotifySceneChanged(string sceneNameOrPath)
    {
        EventBus.RaiseOnSceneChanged(SceneTypeFromName(sceneNameOrPath));
    }

    /// <summary>由场景名称或路径解析出场景类型。</summary>
    private static SceneType SceneTypeFromName(string sceneNameOrPath)
    {
        string name = Path.GetFileNameWithoutExtension(sceneNameOrPath);
        switch (name)
        {
            case "LevelChooseScene": return SceneType.LevelChoose;
            case "GameScene": return SceneType.Game;
            case "StartScene":
            default: return SceneType.MainMenu;
        }
    }
}
