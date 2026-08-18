# SpectrumJudge Rule 与内部 ID 说明

## 1. 普通用户应该看到什么（但是为什么你会来看这个）

UI 优先显示可读名称。然后我也不知道编什么

## 2. Rule 模型

Rule = Match + Patch。

### Match

- `id`：稳定 ID，Rule 排序后不变。
- `name`：用户可读名称。
- `enabled`：是否参与匹配。
- `priority`：覆盖优先级，高值优先；同值后定义优先。
- `unit`：`angle` 或 `ms`。
- `minimum` / `maximum`：匹配范围。
- `includeMinimum` / `includeMaximum`：完整 `[]()` 区间语义。
- `matchRoundingEnabled`：是否在匹配前取整。
- `matchRoundingDigits`：小数位。
- `matchRoundingMode`：见下方舍入 ID。
- `matchFailMiss`：是否让这条 Rule 参与原版最终提交的 `FailMiss`。默认 `false`。
- `matchFailOverload`：是否让这条 Rule 参与原版最终提交的 `FailOverload / OverPress / Overload`。默认 `false`。

### Patch

两个显示字段彼此独立：

- `textSet + text`
- `colorSet + color`

`*Set=false` 表示这条 Rule 不覆盖该字段，继续向较低优先级匹配 Rule / 默认值继承。

文字允许显式为空，代表该 Rule 可以隐藏文字，同时保留颜色、统计等其它效果。

## 3. 颜色内部语法

### 单色

```text
#RRGGBB
#RRGGBBAA
```

例如：

```text
#00ffff
#0011ff80
```

### Gradient / 渐变

```text
gradient(unit,min,max,colorA,colorB)
```

例如：

```text
gradient(angle,-30,30,#FFFF00,#00FF00)
```

### Spectrum / 固定光谱

```text
spectrum(unit,min,max[,alpha])
```

例如：

```text
spectrum(angle,-60,60,1)
```

### Rainbow / 流动彩虹 (性能警告！)

```text
rainbow(unit,min,max,speed[,alpha])
```

例如：

```text
rainbow(angle,-60,60,0.2,1)
```

`speed` 单位是循环/秒，可以为负数表示反向流动。

## 4. 单位 ID

```text
angle -> 角度
ms    -> 毫秒
```

## 5. 舍入 ID

```text
AwayFromZero -> 普通四舍五入
ToEven       -> 银行家舍入（四舍六入五成双，奇进偶弃）
Truncate     -> 截断
```

默认推荐 `AwayFromZero`。

## 6. 内置 Profile ID

这些值只用于文件/API 识别：

```text
builtin-121-zh-v3
builtin-original-approx-v1
builtin-continuous-spectrum-v1
builtin-rainbow-v1
```

UI 中对应：

```text
121 中文
贴近原版
连续光谱
流动彩虹
```

Preset 载入后立即成为普通可编辑 Profile，不存在运行时“Preset 锁定模式”。

## 7. Restriction

Restriction 与普通 Rule 分离。

普通 Rule 默认只影响显示、分类、统计。Restriction 才能让原版本来成功的 hit 额外失败，而且不能把原版失败改成成功。

`restriction.killPlayer` 默认 `false`。关闭时 Restriction 只把这次原本成功的 hit 改成失败；开启后直接走当前游戏的玩家级死亡入口 `scrPlayer.DieByHitbox(null)`。当前 `Assembly-CSharp.dll` 中 `scrPlanet.player` 是公开的 `scrPlayer`，`DieByHitbox` 会调用 `Die(false, false, failMessage, true)`；`scrPlayer.Die` 自己负责对应玩家的 `PlanetarySystem.Die`、`scrController.OnPlayerDied`、`scrMarginTracker.MarkDeath`、相机和多人存活状态。死亡目标优先使用触发这次 `SwitchChosen` 的 `scrPlanet.player`，仅在拿不到时才按 0 基 `PlayerId` 从 `scrPlayerManager.players` 找玩家。多人目标无法确认时放弃强制死亡并记录日志，避免误杀其他玩家。本地 `autoProtectionAndCorrectionEnabled` 默认 `true`；开启时 Auto Play 和自动格子绕过 Restriction，包括死亡处理，关闭后则正常受限制器影响。

UI 中规则限制优先使用当前列表编号：

```text
1-15,31-45,61
```

保存时会自动转换成稳定 Rule ID。

## Multiplayer / Checkpoint runtime

- `PlayerId` 内部统一为 0 基索引。最终判定提交优先使用 `scrMistakesManager.marginTrackers` 中实际触发 `AddHit` 的 tracker 位置。
- `preserveJudgementsOnCheckpointRespawn` 是本地设置，默认 `true`。开启时 checkpoint 复活保留本次 Run 已记录的判定和玩家最后判定状态；关闭时恢复到 checkpoint 记录的位置。
