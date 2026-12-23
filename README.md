# 2D Hologram Impact / 二维全息碰撞特效

Pooled half-ellipse hologram impact effects on rectangular 2D walls.

在矩形二维墙面上生成与碰撞速度相关的局部全息半椭圆网格。

**Unity target:** 2022.3 LTS / Unity 6 · **C#** · **MIT**

## Quick start / 快速开始

1. In Unity, open Window → Package Manager → + → Install package from git URL. Paste:

   `https://github.com/sdssdsdsddss/unity-hologram-impact-2d.git#v0.1.0`

   或下载 Release ZIP 后解压，选择 Add package from disk，选择根目录的 package.json。
2. Select the package → Samples → Import **Quick Start**. 选择包，导入 Quick Start 示例。
3. Set up a wall with BoxCollider2D, WallHologramImpact2D and the bundled shader. Attach the example to another object, assign the wall, enter Play mode and use its context menu. A half-ellipse grid should expand inward then fade.

创建带 BoxCollider2D 和 WallHologramImpact2D 的矩形墙，指定包内 shader；在另一个物体挂示例，拖入墙组件。Play 后组件菜单执行 Emit at left edge。预期网格从左向墙内扩展再消失。

完整示例脚本：

```csharp
using UnityEngine;
using Reusable.HologramImpact2D;
public class HologramImpactExample : MonoBehaviour
{
    [SerializeField] WallHologramImpact2D wall;
    [ContextMenu("Emit at left edge")]
    void EmitExample()
    {
        if (!Application.isPlaying || wall == null) return;
        var box = wall.GetComponent<BoxCollider2D>();
        Vector3 p = wall.transform.TransformPoint(box.offset + Vector2.left * box.size.x * .5f);
        Vector3 n = wall.transform.TransformDirection(Vector3.right);
        wall.Emit(new Vector2(p.x,p.y),new Vector2(n.x,n.y),4f);
    }
}
```

[API 使用手册（中文）](Documentation~/API.zh-CN.md) · [版本记录](CHANGELOG.md) · [MIT License](LICENSE)

> Validation status: standalone C# core tests passed; Unity Editor, rendering and sample Play mode have not yet been run. 以下为预期效果，不是 Unity 实机验证结果。

碰撞触发的局部半椭圆全息网格特效，采用 Unity C# 组件 + ShaderLab；不需要额外贴图或商业资产。与常见 3D 能量盾不同，针对矩形 2D 墙的局部碰撞：接触点、朝墙内部的法线、速度映射、扩张/保持/淡出、实际墙矩形裁切、固定池。

## 安装与使用
1. Unity 2022.3/6：Window → Package Manager → + → Add package from disk → 选择解压目录 package.json。
2. 在 2D 场景创建墙 GameObject，挂 BoxCollider2D（非 Trigger）与 WallHologramImpact2D。墙应不倾斜出 XY 平面；使用均匀缩放。组件在 Awake 按 box offset/size 建立视觉矩形，运行中不要改变 Collider 的尺寸。
3. Inspector 的 Impact Shader 指定包内 HologramHalfEllipse.shader（必填，避免 Player 构建剥离 Shader.Find 资源）。根据需要调整半径、速度区间、颜色、网格间距、sorting layer/order。速度单位是 Unity 世界单位/秒，半径和网格间距是墙局部单位。
4. 让具有 Rigidbody2D 的物体碰到墙。如果只希望代码触发，取消 Listen To Collisions，调用 Emit(worldPoint, worldInward, speed)。法线必须指向要显示的一侧；自动碰撞时利用 box 中心调整到内侧。
5. 超出池容量回收最早激活的特效；每个活跃实例使用 MaterialPropertyBlock，避免撞击之间材质参数串扰。池在 Awake 预建，禁用时清空，销毁时释放租用的 mesh/material。
6. 正交相机显示效果即可。如果网格被其他物体盖住，检查 sorting layer/order 与相机、墙的位置。没有依赖 Sprite 贴图，程序化网格由 shader 绘制。

## 测试和限制
.NET 独立运行 ImpactProfile 的 6 组测试通过，覆盖速度钳制、椭圆尺寸、生命周期、半平面遮罩、零增长时间和非法参数；核心 netstandard2.1 编译零错误。
Unity 组件及 shader 尚未在 Unity Editor 或 GPU 实机中编译/渲染验收。Shader 采用常规透明 unlit pass，优先测试 Built-in / URP 2D；不声明 HDRP、UI Canvas 或其他渲染管线兼容。建议用两个不同位置/速度的刚体碰撞验证法线方向、裁切、抗锯齿、同时冲击及池满回收，再决定是否公开。不要将此包作为已经视觉验收的商业资产。
独立测试：dotnet run --project Tests~/Standalone/Standalone.csproj -c Release。

## License

MIT. See [LICENSE](LICENSE).

## Run Unity EditMode tests / Unity 测试

在目标 Unity 工程的 Packages/manifest.json 的根级别加入或扩展 `"testables": ["com.sdasd.hologram-impact-2d"]`，然后打开 Window → General → Test Runner，切换 EditMode 并运行对应测试。需要安装 Unity Test Framework。
