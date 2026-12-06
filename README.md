# LetterRun

LetterRun 是用 Unity 6.3 LTS 制作的 2D 像素平台跳跃拼写游戏，面向成年英语初学者。玩家操控三花猫收集字母，再根据图片拼出英文单词。游戏包含水果和动物两个主题、8 个关卡和 14 个目标词。

## 在 Unity 中打开和操作

主菜单右上角可在 **中文** 和 **English** 之间切换。游戏会记住上次选择，切换会更新菜单、操作提示、关卡、测验和学习记录。目标词、答题内容和发音使用英语。简体中文使用项目内置的 [Noto Sans SC](https://github.com/notofonts/noto-cjk/tree/main/Sans)，字体许可证随项目提供。

1. 用 Unity 6.3 LTS（6000.3.24f1）打开 `LetterRunDemo`，载入 `Assets/Scenes/LetterRun.unity`，点击 **Play**。
2. 在主菜单输入参与者 ID。**Start Trail** 和 **Test Mode** 都需要有效 ID，可使用字母、数字、短横线和下划线。同一位参与者在学习和测试时使用同一个 ID。电脑会记住上次使用的 ID，换人时可在主菜单修改。
3. 主菜单和关卡底部显示 **WASD** 和 **Space** 键帽。用 **A / D** 或左右方向键移动，按 **W**、**空格**或上方向键跳跃，可以二段跳。镜头随小猫左右滚动，背包和图片提示固定在屏幕上。
4. 捡到至少一个字母后，按 **Enter** 或点击 **Spell**。点击背包里的字母加入答案，点答案中的字母可以移除。字母不够时，点击 **Back to Trail** 回去继续收集，背包和已选字母会保留。选满单词所需的字母数即可提交，多余的字母可以留在关卡里。拼对并听完两遍单词后，按 **Enter** 或点击 **Continue** 进入下一轮或下一阶段。

## 学习和练习流程

点击 **Start Trail** 后，依次完成 **水果 Learning → 水果 Practice → 水果完成页 → Start Animals → 动物 Learning → 动物 Practice → 通关**。每个主题包含 4 关和 7 个单词。完成某个主题的 Learning 后，游戏自动进入该主题的 Practice。水果完成页可点击 **Start Animals** 或按 **Enter**。

- **Learning** 的收集阶段显示图片和目标词，并自动朗读目标词。点击 **Hear word** 可以重听。进入拼写界面后，原词和重播按钮会隐藏，玩家根据图片完成拼写。
- **Practice** 开始时只显示图片。拼错的次数按当前单词累计。第 4 次拼错后显示前半段拼写，例如 `AP___`。第 6 次拼错后显示完整单词，例如 `APPLE`。
- 两个阶段拼错都会重开当前单词。小猫回到起点，清空本轮背包，字母重新出现。已经完成的单词进度会保留。
- 每轮混入 **2 个不属于目标词的干扰字母**。例如 `APPLE` 的关卡共有 7 枚字母，收集并选对其中 5 枚即可提交，两个 `P` 各占一格。背包最多显示 8 格。

## 关卡、画面与音效

- 水果关使用蓝天、大块像素云、草地、野花和蝴蝶。动物关的 Learning 和 Practice 共用像素农场背景，包含草地纹理、金色土路，以及沿天际线摆放的木栅栏。树木随角色移动连续滚动。动物关有 4 朵同样大小的云，左半边有 2 朵。
- 玩家是重新绘制并用单张贴图渲染的三花猫。角色随移动方向转身，跑动时轻微起伏。
- 每轮固定有 **3 个空平台**，与字母平台高低交错。两种平台大小均为 **82 × 18**，相邻边缘水平间隔统一为 **34** 个游戏单位。高台从空平台借力跳上去。退出 Play Mode 后，可以在 **Hierarchy → LetterRun → Inspector → Platform Heights** 调整平台高度。
- 26 个字母使用同一位美式英语女声逐个录制的真人字母名。捡到字母后，按拾取顺序逐个读完。14 个单词使用 Kokoro 美式女声 **af_heart**。拼对后等队列里的字母读完，再朗读完整单词两遍，然后显示 **Continue**。右上角的 **Sound on / off** 可切换声音。[Kokoro-82M 模型与音色来源](https://huggingface.co/hexgrad/Kokoro-82M#usage)
- 字母录音来自 tim.kahn 在 Freesound 发布的 *The Alphabet*，按 CC BY 4.0 使用。项目转为 24 kHz 单声道、统一音量并裁去多余静音。[原录音](https://freesound.org/people/tim.kahn/packs/4371/) · [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)

## Test Mode 和 Learning Records

1. 点击 **Test Mode**，选择本次测验的自报状态 **Learned（已学习）** 或 **Not learned（未学习）**，然后点击 **Start Test**。
2. 完成 14 道看图拼写题。输入框采用白底深色字，可以留空。按 **Enter** 或点击 **Next** 提交本题并继续。测验过程中不显示单题正误或答案。
3. 提交最后一题后，结果页会显示答对题数和准确率。主菜单和结果页都可以打开 **Learning Records**。
4. 每条学习记录显示 **测试完成时间（本机时间）、准确率、学习状态**，最新记录在上方。Unity 和 Windows 版本按当前 ID 筛选，并保存中途退出前已提交的逐题数据。学习记录页只展示答完 14 题的测验。

## Unity 和 Windows 版本的本机数据

Windows 数据目录为 `%USERPROFILE%\AppData\LocalLow\LetterRun Study\LetterRun\`。每次提交即写入 CSV，继续测试时使用同一个参与者 ID。

| 文件 | 内容 |
| --- | --- |
| `letterrun-attempts.csv` | 游戏拼写日志，包含参与者 ID、会话、Learning 或 Practice、关卡、目标词、尝试次数、答案、正误和用时。 |
| `letterrun-test-answers.csv` | 当前 Test Mode 的逐题记录，包含参与者 ID、会话、学习状态、题号、目标词、答案、正误和 UTC 提交时间。Learning Records 从该文件读取已完成的测验。 |
| `letterrun-assessment.csv` | 旧版前测、即时后测和延迟测的历史记录。当前 Learning Records 不会导入这个文件。 |

数据保存在运行游戏的电脑上。跨电脑收集时，需要分别导出本机 CSV 后再按参与者 ID 汇总。现有的 `study-summary.R` 读取旧版三阶段数据。汇总新版测验时，请使用 `letterrun-test-answers.csv`，按 `participant` 和 `session` 分组，仅将完成 14 题的会话纳入完整测验统计。

## Unity Play 网页试玩

公开 WebGL 版打开后可以直接开始游戏或测验，无需参与者 ID。测验完成后仍会显示准确率，**Learning Records** 可查看本次游戏会话中的测试完成时间、准确率和学习状态。刷新或关闭游戏页面会清空会话记录。公开版无需提交玩家数据。

最新的网页试玩包为桌面上的 `Peace&Love_LetterRun.zip`。该包包含真人美式 A–Z 字母录音、Kokoro 美式单词语音、WASD 键帽、动物关卡树木平滑滚动，以及提前进入拼写。按 **Enter** 可打开拼写界面，也可用于 **Continue**、测验的 **Next** 和水果完成页的 **Start Animals**。

网页源工程已同步中英文切换，需要重新构建后更新至 Unity Play。

更新部署时，打开 [LetterRun 的 Unity Play 页面](https://play.unity.com/en/games/998f29f1-de87-4c0e-bc5d-003c5847df3f/letterrun)，在现有游戏的编辑页把整个 ZIP 传到 **letterrun-game**，保留 **Unlisted**，然后点击 **Update**。保存后可继续分享原链接。网页试玩建议使用电脑和键盘。

## 构建和编辑

游戏逻辑、角色、背景和音频入口为 `Assets/LetterRun.cs`，图片提示在 `Assets/PixelClue.cs`。可通过 Unity **Build Profiles** 生成 Windows 64 位试玩版，也可用 `DemoBuild.Build` 批处理构建到项目旁的 `LetterRun-Windows`。双击 `LetterRun.exe` 运行打包版，保留旁边的资源目录和 DLL。Unity 中保存的修改需要重新构建才会出现在 Windows 试玩版中。
