# Number-JC · Fruit Math Quest

一款面向移动端竖屏的水果卡通风数字运算闯关游戏。玩家通过选择两个水果数字并执行 **加法** 或 **整除**，不断组合出关卡指定的目标数字；完成本关所需目标后即可解锁下一关。

项目基于 **Unity 2022.3 LTS** 开发，目前提供 50 个数据驱动关卡、关卡进度存档、暂停/重置、通关提示及连续挑战等功能。

## 游戏截图

<table>
  <tr>
    <td align="center"><img src="游戏信息/初始界面.png" width="240" alt="游戏初始界面"><br><b>初始界面</b></td>
    <td align="center"><img src="游戏信息/选关界面.png" width="240" alt="关卡选择界面"><br><b>关卡选择</b></td>
  </tr>
  <tr>
    <td align="center"><img src="游戏信息/游戏界面.png" width="240" alt="游戏关卡界面"><br><b>关卡内界面</b></td>
    <td align="center"><img src="游戏信息/通关UI.png" width="240" alt="游戏通关界面"><br><b>通关提示</b></td>
  </tr>
</table>

## 核心特色

- **轻量数字玩法**：围绕加法与整除设计，规则直观，适合快速上手。
- **水果数字系统**：不同数字区间对应不同水果，强化数字辨识和视觉反馈。
- **50 个配置化关卡**：目标分数、目标数字和初始数字球均由 JSON 配置。
- **渐进式解锁**：仅开放已通关最高关卡的下一关，形成清晰的挑战路径。
- **事件驱动架构**：核心模块通过 `EventBus` 通信，降低场景组件之间的直接依赖。
- **可靠本地存档**：使用 JSON 保存最高通关进度，并兼容旧版 `PlayerPrefs` 数据迁移。
- **移动端竖屏 UI**：界面和美术素材针对手机竖屏、卡通可爱风格设计。

## 游戏玩法

1. 点击一个水果数字球作为第一个运算数。
2. 点击另一个水果数字球作为第二个运算数。
3. 使用底部按钮选择 **加法** 或 **除法** 模式。
4. 加法直接计算 `a + b`；除法仅允许 `b != 0` 且 `a % b == 0` 的整除组合。
5. 运算后，原有的两个数字球会被消耗：
   - 结果等于当前目标数字时，本关得分增加；
   - 结果不等于目标数字时，结果会作为新的水果数字球返回场地。
6. 达到关卡要求的目标分数后完成关卡，并可进入下一关。

游戏内同时提供 **暂停、继续、重置、返回选关** 等操作。

## 场景流程

项目包含三个主要 Unity 场景，并按照以下顺序加入 Build Settings：

```mermaid
flowchart LR
    A[StartScene<br/>开始界面] -->|开始游戏| B[LevelChooseScene<br/>关卡选择]
    B -->|选择已解锁关卡| C[GameScene<br/>游戏关卡]
    C -->|返回| B
    C -->|完成关卡| D[通关 UI]
    D -->|下一关| C
```

| Build Index | 场景 | 作用 |
| ---: | --- | --- |
| 0 | `Assets/Scenes/StartScene.unity` | 展示游戏标题并进入选关界面 |
| 1 | `Assets/Scenes/LevelChooseScene.unity` | 生成关卡按钮并显示已解锁关卡 |
| 2 | `Assets/Scenes/GameScene.unity` | 执行数字运算、计分和通关逻辑 |

## 整体架构

```mermaid
flowchart TB
    subgraph Presentation[表现层]
        UI[UGUI / TextMesh Pro]
        BALL[水果数字球]
        POPUP[通关与暂停界面]
    end

    subgraph Gameplay[玩法层]
        GM[GameManager]
        BC[BallController]
        SC[SpawnController]
        MODE[CalcModeButton]
    end

    subgraph LevelSystem[关卡层]
        LC[LevelController]
        LB[LevelButton]
        LD[LevelData]
    end

    subgraph Infrastructure[基础设施层]
        EB[EventBus]
        PD[PlayerData]
        JSON[(levels.json)]
        SAVE[(player-data.json)]
    end

    UI --> GM
    BALL --> BC
    MODE --> GM
    GM <--> EB
    BC <--> EB
    SC <--> EB
    LC <--> EB
    POPUP <--> EB
    LB --> LC
    JSON --> LC
    LC --> LD
    LD --> GM
    EB --> PD
    PD <--> SAVE
```

## 运行时事件架构

`EventBus` 负责广播游戏事件，使数字球、游戏管理器、生成器、关卡进度和 UI 不必彼此持有过多引用。

```mermaid
flowchart TB
    LC[LevelController] -->|OnLevelEntered| EB[EventBus]
    BC[BallController] -->|OnBallClicked| EB
    EB --> GM[GameManager]
    GM -->|OnModeChanged| EB
    GM -->|OnSelectionCleared| EB
    EB --> BC
    GM -->|OnBallToSpawn| EB
    EB --> SC[SpawnController]
    SC -->|生成数字球| BC
    GM -->|OnPauseChanged| EB
    EB --> UI[暂停与操作 UI]
    GM -->|OnLevelCompleted| EB
    EB --> PD[PlayerData]
    EB --> NEXT[NextUIController]
```

主要事件包括：

- `OnBallClicked`：玩家选择水果数字球。
- `OnModeChanged`：切换加法或除法模式。
- `OnSelectionCleared`：清除选中状态并恢复数字球显示。
- `OnBallToSpawn`：将运算结果加入待生成队列。
- `OnPauseChanged`：同步游戏暂停状态。
- `OnLevelEntered`：将当前关卡数据发送给游戏模块。
- `OnLevelCompleted`：通知存档模块和通关 UI。

## 运算与通关流程

```mermaid
flowchart TD
    A[点击第一个水果数字] --> B[点击第二个水果数字]
    B --> C{当前运算模式}
    C -->|加法| D[计算 a + b]
    C -->|除法| E{b 不为 0<br/>且 a 可被 b 整除?}
    E -->|否| F[清空选择并恢复状态]
    F --> A
    E -->|是| G[计算 a / b]
    D --> H{结果等于当前目标?}
    G --> H
    H -->|否| I[结果加入生成队列]
    I --> J[SpawnController 生成新数字球]
    J --> A
    H -->|是| K[当前得分 +1]
    K --> L{达到目标分数?}
    L -->|否| M[切换到下一个目标数字]
    M --> A
    L -->|是| N[广播关卡完成事件]
    N --> O[保存进度并显示通关 UI]
```

## 关卡与存档数据流

```mermaid
flowchart LR
    CONFIG[(Resources/<br/>LevelConfigs/levels.json)] --> LC[LevelController]
    LC -->|解析与校验| DATA[LevelData]
    DATA -->|OnLevelEntered| GM[GameManager]
    GM -->|OnLevelCompleted| EB[EventBus]
    EB --> PD[PlayerData]
    PD -->|临时文件写入并替换| SAVE[(persistentDataPath/<br/>player-data.json)]
    SAVE -->|启动时读取| PD
    LEGACY[(PlayerPrefs<br/>NumberJC.MaxCompletedLevel)] -. 首次迁移 .-> PD
    PD -->|最高已完成关卡| LC
    LC -->|最大已完成关卡 + 1| UNLOCK[关卡解锁状态]
```

存档仅记录玩家的最高已完成关卡。写入时先生成临时文件，再替换正式存档；如果检测到损坏的存档文件，系统会保留备份，避免异常数据持续影响游戏启动。

## 核心模块

| 模块 | 主要职责 |
| --- | --- |
| `GameManager` | 管理运算模式、数字选择、目标数字、得分、暂停、重置和通关判断 |
| `BallController` | 管理水果数字、点击选择、颜色/缩放反馈及碰撞体 |
| `SpawnController` | 按时间间隔消费待生成队列并创建新的数字球 |
| `LevelController` | 读取和校验关卡 JSON、保存当前关卡、切换场景、生成关卡按钮和验证解锁状态 |
| `PlayerData` | 读取、迁移和保存玩家关卡进度 |
| `EventBus` | 广播游戏流程事件，解耦各功能模块 |
| `LevelButton` | 显示关卡编号、更新可用状态并进入指定关卡 |
| `CalcModeButton` | 切换加法/除法并同步按钮的选中状态 |
| `NextUIController` | 响应通关事件，显示通关弹窗并处理下一关操作 |
| `UIConmonController` | 控制通用 Canvas/UI 面板的显示和隐藏 |
| `SceneController` | 封装开始、选关和游戏场景之间的跳转 |

## 项目目录

```text
Number-JC/
├─ Assets/
│  ├─ Scenes/                    # StartScene、LevelChooseScene、GameScene
│  ├─ Resources/
│  │  └─ LevelConfigs/
│  │     └─ levels.json          # 50 个运行时关卡配置
│  ├─ 脚本/                       # 游戏、关卡、UI、事件与存档逻辑
│  ├─ 预制体/                     # 数字球、按钮及 UI 预制体
│  ├─ 素材图片/                   # 导入 Unity 的水果和按钮图片
│  ├─ 关卡配置/                   # 关卡配置源材料
│  ├─ 字体/                       # 游戏字体资源
│  └─ Editor/                    # 编辑器工具与关卡配置导出逻辑
├─ Packages/                     # Unity 包依赖
├─ ProjectSettings/              # Unity 项目设置
├─ 游戏信息/                      # README 使用的实机截图
├─ 素材图片/                      # 原始美术素材
└─ README.md
```

> `Library/`、`Logs/`、`Temp/`、`Obj/` 和用户本地 IDE 文件属于可再生成内容，不应提交到版本库。

## 快速开始

### 环境要求

- Unity Hub
- Unity Editor `2022.3.62f3c1`
- 支持 Unity 项目的 C# 编辑器（Visual Studio、Rider 或 VS Code）

### 运行项目

1. 克隆或下载本项目。
2. 在 Unity Hub 中选择 **Add project from disk**，打开项目根目录。
3. 确认编辑器版本为 `2022.3.62f3c1`。
4. 打开 `Assets/Scenes/StartScene.unity`。
5. 在 **File → Build Settings** 中确认三个场景按 `StartScene`、`LevelChooseScene`、`GameScene` 排列。
6. 点击 Unity 编辑器顶部的 Play 按钮运行游戏。

## 关卡配置

运行时关卡数据位于：

```text
Assets/Resources/LevelConfigs/levels.json
```

单个关卡的数据结构如下：

```json
{
  "levelId": 1,
  "targetScore": 1,
  "targetNumbers": [3],
  "initialBalls": [1, 2]
}
```

| 字段 | 类型 | 说明 |
| --- | --- | --- |
| `levelId` | `int` | 唯一的正整数关卡编号 |
| `targetScore` | `int` | 完成本关需要命中的目标数量 |
| `targetNumbers` | `int[]` | 按顺序提供本关目标数字，数量不能少于 `targetScore` |
| `initialBalls` | `int[]` | 进入关卡时生成的初始数字球，当前设计最多使用 5 个 |

新增或修改关卡后，应确保关卡 ID 不重复、目标分数大于 0，并保证初始数字能够通过允许的加法/整除运算完成目标。

## 水果与 UI 素材

原始素材位于项目根目录的 `素材图片/`，包含：

- 水果背景与游戏标题；
- 草莓、橙子、香蕉和西瓜数字球；
- 开始游戏、关卡选择、返回、暂停、继续、重置、下一关、加法、除法和帮助按钮。

默认的数字水果映射为：

| 数字范围 | 水果 |
| --- | --- |
| 1–2 | 草莓 |
| 3–5 | 橙子 |
| 6–8 | 香蕉 |
| 9–12 | 西瓜 |
| 其他数字 | 草莓（默认回退） |

按钮原图尺寸为 `512 × 192`，在 Unity 中可设置为 Sprite，并使用 **Sliced** 模式适配不同宽度。替换素材时建议保持透明背景、统一描边、相近的视觉重心以及适合手机触控的有效点击区域。

## 技术栈

- Unity `2022.3.62f3c1`（2022.3 LTS）
- C# / MonoBehaviour
- Unity 2D / Physics2D
- UGUI `1.0.0`
- TextMesh Pro `3.0.7`
- 2D Feature `2.0.1`
- Visual Scripting `1.9.4`
- Timeline `1.7.7`
- JSON 数据驱动关卡与本地持久化

## 素材说明

项目中的水果、背景、标题和按钮素材由项目内的本地 PowerShell 素材生成脚本创建，并作为本项目的配套美术资源使用。提交、发布或二次分发前，请根据实际发布平台补充最终许可证与作者信息。

---

如果你正在扩展本项目，建议优先通过 `levels.json` 增加关卡，并继续通过 `EventBus` 添加跨模块事件，以保持玩法逻辑、UI 和数据持久化之间的低耦合。
