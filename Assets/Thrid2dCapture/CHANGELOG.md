# Changelog

All notable changes to this project will be documented in this file.

## [1.3.1] - 2026-07-15

### Changed

- TextureArray 生成现在自动采用输入纹理的实际尺寸和 GPU 格式；同组帧不一致时自动转换为统一的 RGBA32。
- 自动取景增加可配置的边框留白比例，默认保留 5% 空间。

### Fixed

- 修复输入纹理与 TextureArray 的尺寸或压缩格式不同导致 `Graphics.CopyTexture` 失败的问题。
- 修复蒙皮模型离开旧边框后 bounds 未及时更新，导致个别动画帧出界的问题。

## [1.3.0] - 2026-07-12

### Added

- 新增基于 Renderer 世界边框的逐帧自动取景。
- 新增每动作、每方向、每帧的偏移和正交尺寸记录。
- 新增 `Res/Prefabs/EntityFor1.3` 标准 Prefab、材质及 `EntityFor1.3/SubRenderer` 运行时层级。

### Changed

- 截图摄像机改为正交投影，并在每帧截图前自动居中和调整尺寸。
- `_ArrayIndex` 动画曲线改为绑定子对象 `SubRenderer`。
- `BlockPropSingle` 现在根据当前方向和帧调整 `SubRenderer` 的位置与缩放。
- 非循环动作结束后保持最后一帧的位移和缩放。
- 截图用颜色与遮罩摄像机每帧同步主摄像机参数。

### Fixed

- 修复 Unity `Vector2` 被 Newtonsoft.Json 序列化时产生的自引用异常。
- 修复 `EasyCapture` 第一帧关键帧时间除零问题。

## [1.2.2] - 2026-05-18
- **简单录制功能**: 添加了轻量化的录制功能，按照需求录制指定秒数，帧率的图片，并生成TextureArray

## [1.2.1] - 2026-04-19
### Added
- **CustomGen 功能**: 在自动生成 AnimatorController 时支持自定义逻辑调整，提升了工作流的灵活性。

## [1.2.0] - 2026-03-15
### Added
- **TextureArray 渲染支持**: 将所有朝向的动画帧整合进单个 TextureArray。
- **Shader 索引优化**: 实现了基于 `朝向索引 * 动作帧数 + 帧号` 的高效 Shader 采样逻辑。
### Changed
- 废弃了原有的“单动作多状态机”驱动模式，大幅降低了 Draw Call。

## [1.1.0] - 2025-12-20
### Fixed
- 修复了 16 向相机旋转时的微小角度偏移问题。
