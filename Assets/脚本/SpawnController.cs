using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 小球生成器：按时间间隔从待生产队列取出数字并生成小球。
/// 队列由 GameManager 持有，本控制器直接引用并消费。
/// </summary>
public class SpawnController : MonoBehaviour
{
    [Header("小球预制体")]
    public BallController ballPrefab;

    [Header("生成父物体（生成的小球挂载到其下）")]
    public Transform spawnParent;

    [Header("生成位置偏移量（相对挂载物体）")]
    public Vector2 offset = Vector2.zero;

    [Header("生成随机偏移（防止小球重叠）")]
    public Vector2 spawnJitter = new Vector2(2.5f, 0.5f);

    [Header("生成时间间隔")]
    public float spawnInterval = 1f;

    [Header("随机小球范围")]
    public int randomMin = 1;
    public int randomMax = 10;

    [Header("待生产小球（由 GameManager 初始化时同步赋值）")]
    public List<int> pendingSpawnQueue;

    #region 生命周期
    private void Start()
    {
        // 待生产队列由 GameManager 在初始化时同步赋值，这里直接开始生成循环
        StartCoroutine(SpawnLoop());
    }

    private void OnEnable()
    {
        EventBus.OnBallToSpawn += HandleBallToSpawn;
    }

    private void OnDisable()
    {
        EventBus.OnBallToSpawn -= HandleBallToSpawn;
    }
    #endregion

    #region 生成
    /// <summary>生成循环：每隔 spawnInterval 检查队列并生成一个小球。</summary>
    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            SpawnNext();
        }
    }

    private void SpawnNext()
    {
        if (pendingSpawnQueue == null || pendingSpawnQueue.Count == 0) return;

        int number = pendingSpawnQueue[0];
        pendingSpawnQueue.RemoveAt(0);
        SpawnBall(number);
    }

    private void SpawnBall(int number)
    {
        if (ballPrefab == null)
        {
            Debug.LogWarning("SpawnController：未设置小球预制体");
            return;
        }

        Vector3 jitter = new Vector3(
            Random.Range(-spawnJitter.x, spawnJitter.x),
            Random.Range(-spawnJitter.y, spawnJitter.y),
            0f);

        Vector3 spawnPos = transform.position + (Vector3)offset + jitter;
        BallController ball = Instantiate(ballPrefab, spawnPos, Quaternion.identity);
        if (spawnParent != null)
        {
            ball.transform.SetParent(spawnParent, true); // 保持世界坐标不变，挂到父物体下
        }
        ball.SetNumber(number);
        ball.UpdateColor();
    }
    #endregion

    #region 随机小球
    /// <summary>
    /// 加一个随机小球到待生产队列（供按钮挂载），不用通知 GameController。
    /// </summary>
    public void AddRandomBall()
    {
        if (pendingSpawnQueue == null) return;

        int randomNumber = Random.Range(randomMin, randomMax + 1);
        pendingSpawnQueue.Add(randomNumber);
    }
    #endregion

    #region 广播监听
    /// <summary>
    /// 收到合成结果广播：队列已由 GameManager 入队，这里仅作通知，
    /// 实际生成由 SpawnLoop 按生成时间间隔执行。
    /// </summary>
    private void HandleBallToSpawn(int number)
    {
        Debug.Log($"SpawnController 收到生成广播：{number}");
    }
    #endregion
}
