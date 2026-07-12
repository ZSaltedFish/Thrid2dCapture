# Thrid2dCapture

将 Unity 中的 3D 模型动画批量渲染为多方向 2D TextureArray，并自动生成对应的 AnimationClip 和 AnimatorController。

当前版本：`1.3.0`

## 安装

在 Unity Package Manager 中使用以下 Git URL：

```text
https://github.com/ZSaltedFish/Thrid2dCapture.git?path=Assets/Thrid2dCapture
```

## 1.3 标准运行时对象

生成资源的使用对象需要采用以下层级。可以直接使用
`Assets/Thrid2dCapture/Res/Prefabs/EntityFor1.3/EntityFor1.3.prefab`：

```text
EntityFor1.3                 Animator
└── SubRenderer             MeshFilter + Renderer + 生成材质
```

- `Animator` 位于根对象。
- 带材质的 Renderer 位于名为 `SubRenderer` 的直接子对象。
- 生成的 AnimationClip 会把 `material._ArrayIndex` 绑定到 `SubRenderer`。
- `BlockPropSingle` 会在 `SubRenderer` 上设置 TextureArray、方向索引，以及逐帧位移和缩放。

## 自动取景

1.3 使用正交摄像机截图。每次截图前会获取目标所有有效子 Renderer 的世界边框，并执行以下处理：

1. 将渲染边框中心移动到摄像机中心。
2. 根据输出纹理宽高比调整正交尺寸，使边框的限制边尽量占满画面。
3. 记录每个动作、方向和帧对应的摄像机平面偏移与正交尺寸。
4. 运行时由 `BlockPropSingle` 根据当前 `RotateParam` 和动画帧调整 `SubRenderer`。

循环动作会循环使用帧变换；非循环动作结束后会保持最后一帧的位置和缩放。

## 升级注意事项

从 1.2 升级后，需要重新执行截图和生成流程。旧 AnimationClip 的 `_ArrayIndex` 绑定在根对象上，无法控制 1.3 层级中的 `SubRenderer`。

## 测试标记

加入`THRID2DCAPTURE`编译宏启用测试
