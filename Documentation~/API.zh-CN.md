# 二维全息碰撞特效 · API 使用手册

在矩形二维墙面上生成与碰撞速度相关的局部全息半椭圆网格。
## 公共接口

### `Runtime/Core/ImpactProfile.cs`

`public readonly struct ImpactFrame`

单时刻的半径、透明度和存活状态。


`public readonly double NormalRadius;`

法线方向半径。


`public readonly double TangentRadius;`

切线方向半径。


`public readonly double Alpha;`

透明度。


`public readonly bool Alive;`

是否仍存活。


`public ImpactFrame(double n,double t,double a,bool alive)`

单时刻的半径、透明度和存活状态。

- `n`：法线半径。
- `t`：切线半径。
- `a`：透明度。
- `alive`：存活状态。

`public readonly struct ImpactProfile`

与引擎无关的扩展、保持、淡出曲线。


`public readonly double Grow;`

扩展秒数。


`public readonly double Hold;`

保持秒数。


`public readonly double Fade;`

淡出秒数。


`public readonly double SpeedMin;`

速度映射低端。


`public readonly double SpeedMax;`

速度映射高端。


`public readonly double RadiusMin;`

最小半径。


`public readonly double RadiusMax;`

最大半径。


`public readonly double EllipseRatio;`

切线与法线半径比例。


`public double Lifetime`

特效总时长。


`public ImpactProfile(double grow,double hold,double fade,double speedMin,double speedMax,double radiusMin,double radiusMax,double ellipseRatio)`

与引擎无关的扩展、保持、淡出曲线。

- `grow`：扩展秒数。
- `hold`：保持秒数。
- `fade`：淡出秒数。
- `speedMin`：速度映射低端。
- `speedMax`：速度映射高端。
- `radiusMin`：最小局部半径。
- `radiusMax`：最大局部半径。
- `ellipseRatio`：切线半径与法线半径比例。

`public double RadiusAtSpeed(double speed)`

按速度绝对值插值并钳制到半径范围。

- `speed`：冲击速度。
- 返回：目标法线半径。

`public ImpactFrame Evaluate(double elapsed,double speed)`

按经过时间和速度计算当前视觉状态。

- `elapsed`：已过去的非负秒数。
- `speed`：冲击速度。
- 返回：当前 ImpactFrame。

`public static double Mask(double normalDistance,double tangentDistance,double normalRadius,double tangentRadius,double softness)`

计算 CPU 半椭圆遮罩，供数学验证。

- `normalDistance`：向内的法线距离。
- `tangentDistance`：切线距离。
- `normalRadius`：法线半径。
- `tangentRadius`：切线半径。
- `softness`：边缘柔化比例。
- 返回：0 至 1 的可见系数。

### `Runtime/Unity/WallHologramImpact2D.cs`

`public sealed class WallHologramImpact2D : MonoBehaviour`

挂在矩形 BoxCollider2D 上，拥有并释放自己创建的视觉池。


`public bool Emit(Vector2 worldPoint,Vector2 worldInward,float speed)`

在世界位置手动产生局部全息冲击。

- `worldPoint`：世界坐标冲击点。
- `worldInward`：指向墙内部的非零世界方向。
- `speed`：世界单位每秒，取绝对值。
- 返回：成功激活特效为 true；未初始化、禁用或输入非法为 false。

## 快速集成与预期结果
创建带 BoxCollider2D 和 WallHologramImpact2D 的矩形墙，指定包内 shader；在另一个物体挂示例，拖入墙组件。Play 后组件菜单执行 Emit at left edge。预期网格从左向墙内扩展再消失。
## 生命周期与限制
详见主 README 的使用契约、参数单位及验证说明。所有示例预期值尚未在 Unity Editor 实机运行。
