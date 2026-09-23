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

        SceneManager.LoadScene(sceneName);
    }

    /// <summary>按索引跳转，供代码调用。</summary>
    public void LoadScene(int sceneId) => LoadSceneById(sceneId);

    /// <summary>按名称或路径跳转，供代码调用。</summary>
    public void LoadScene(string sceneName) => LoadSceneByName(sceneName);
}
