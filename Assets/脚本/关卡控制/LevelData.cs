using System;

/// <summary>单个关卡的运行时配置，对应关卡配置表中的一行。</summary>
[Serializable]
public class LevelData
{
    public int levelId;
    public int targetScore;
    public int[] targetNumbers;
    public int[] initialBalls;
}

/// <summary>JsonUtility 需要的关卡配置根节点。</summary>
[Serializable]
public class LevelDatabase
{
    public LevelData[] levels;
}
