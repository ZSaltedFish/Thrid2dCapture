- 生成根目录
    - 角色名文件夹(GameObject name)
        - 动作名文件夹
            - 朝向名_索引.png
            - 朝向名_索引_mask.png
            - AnimationClip
            - baseColor贴图Array
            - mask贴图Array
        - 动作名文件夹
            - 朝向名_索引.png
            - 朝向名_索引_mask.png
            - AnimationClip
            - baseColor贴图Array
            - mask贴图Array
        - 动作详细信息.Json
        - Animator

## 1.3 运行时对象格式

```text
角色根对象（Animator）
└── SubRenderer（MeshFilter + Renderer + 生成材质）
```

`SubRenderer` 名称和层级用于生成以下绑定：

- AnimationClip：`SubRenderer/material._ArrayIndex`
- BlockPropSingle：TextureArray、方向索引、逐帧位置及缩放

动作详细信息 JSON 中的 `FrameTransforms` 按以下方式排列：

```text
方向索引 * 动作帧数 + 帧索引
```

每项包含 `OffsetX`、`OffsetY` 和 `OrthographicSize`。这些数据会在 AnimatorController 生成时保存到对应状态的 `BlockPropSingle`。
