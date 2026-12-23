using System;
namespace Reusable.HologramImpact2D
{
    /// <summary>单时刻的半径、透明度和存活状态。</summary>
    public readonly struct ImpactFrame
    {
        /// <summary>法线方向半径。</summary>
        public readonly double NormalRadius;
        /// <summary>切线方向半径。</summary>
        public readonly double TangentRadius;
        /// <summary>透明度。</summary>
        public readonly double Alpha;
        /// <summary>是否仍存活。</summary>
        public readonly bool Alive;
        /// <summary>单时刻的半径、透明度和存活状态。</summary>
        /// <param name="n">法线半径。</param>
        /// <param name="t">切线半径。</param>
        /// <param name="a">透明度。</param>
        /// <param name="alive">存活状态。</param>
        public ImpactFrame(double n,double t,double a,bool alive){NormalRadius=n;TangentRadius=t;Alpha=a;Alive=alive;}
    }
    /// <summary>与引擎无关的扩展、保持、淡出曲线。</summary>
    /// <remarks>Engine-independent grow/hold/fade profile for a half-ellipse impact.</remarks>
    public readonly struct ImpactProfile
    {
        /// <summary>扩展秒数。</summary>
        public readonly double Grow;
        /// <summary>保持秒数。</summary>
        public readonly double Hold;
        /// <summary>淡出秒数。</summary>
        public readonly double Fade;
        /// <summary>速度映射低端。</summary>
        public readonly double SpeedMin;
        /// <summary>速度映射高端。</summary>
        public readonly double SpeedMax;
        /// <summary>最小半径。</summary>
        public readonly double RadiusMin;
        /// <summary>最大半径。</summary>
        public readonly double RadiusMax;
        /// <summary>切线与法线半径比例。</summary>
        public readonly double EllipseRatio;
        /// <summary>特效总时长。</summary>
        public double Lifetime=>Grow+Hold+Fade;
        private static bool Finite(double x)=>!double.IsNaN(x)&&!double.IsInfinity(x);
        /// <summary>与引擎无关的扩展、保持、淡出曲线。</summary>
        /// <param name="grow">扩展秒数。</param>
        /// <param name="hold">保持秒数。</param>
        /// <param name="fade">淡出秒数。</param>
        /// <param name="speedMin">速度映射低端。</param>
        /// <param name="speedMax">速度映射高端。</param>
        /// <param name="radiusMin">最小局部半径。</param>
        /// <param name="radiusMax">最大局部半径。</param>
        /// <param name="ellipseRatio">切线半径与法线半径比例。</param>
        public ImpactProfile(double grow,double hold,double fade,double speedMin,double speedMax,double radiusMin,double radiusMax,double ellipseRatio)
        {
            if(!Finite(grow)||grow<0||!Finite(hold)||hold<0||!Finite(fade)||fade<0||
               !Finite(grow+hold+fade)||grow+hold+fade<=0||
               !Finite(speedMin)||speedMin<0||!Finite(speedMax)||speedMax<=speedMin||
               !Finite(radiusMin)||radiusMin<=0||!Finite(radiusMax)||radiusMax<radiusMin||
               !Finite(ellipseRatio)||ellipseRatio<=0||!Finite(radiusMax*ellipseRatio))
                throw new ArgumentOutOfRangeException(nameof(grow),"Invalid impact profile.");
            Grow=grow;Hold=hold;Fade=fade;SpeedMin=speedMin;SpeedMax=speedMax;RadiusMin=radiusMin;RadiusMax=radiusMax;EllipseRatio=ellipseRatio;
        }
        private static double Unit(double x)=>Math.Max(0,Math.Min(1,x));
        /// <summary>按速度绝对值插值并钳制到半径范围。</summary>
        /// <param name="speed">冲击速度。</param>
        /// <returns>目标法线半径。</returns>
        public double RadiusAtSpeed(double speed)
        {
            if(!Finite(speed)||Lifetime<=0)throw new ArgumentOutOfRangeException(nameof(speed));
            return RadiusMin+(RadiusMax-RadiusMin)*Unit((Math.Abs(speed)-SpeedMin)/(SpeedMax-SpeedMin));
        }
        /// <summary>按经过时间和速度计算当前视觉状态。</summary>
        /// <param name="elapsed">已过去的非负秒数。</param>
        /// <param name="speed">冲击速度。</param>
        /// <returns>当前 ImpactFrame。</returns>
        public ImpactFrame Evaluate(double elapsed,double speed)
        {
            if(!Finite(elapsed)||elapsed<0)throw new ArgumentOutOfRangeException(nameof(elapsed));
            double target=RadiusAtSpeed(speed);
            if(elapsed>=Lifetime)return new ImpactFrame(target,target*EllipseRatio,0,false);
            double growth=Grow>0?Unit(elapsed/Grow):1;
            // Smooth outward motion, constant radius while fading.
            growth=1-(1-growth)*(1-growth);
            double alpha=elapsed<=Grow+Hold?1:(Fade>0?1-Unit((elapsed-Grow-Hold)/Fade):0);
            double normal=target*growth;
            return new ImpactFrame(normal,normal*EllipseRatio,alpha,true);
        }
        /// <summary>计算 CPU 半椭圆遮罩，供数学验证。</summary>
        /// <param name="normalDistance">向内的法线距离。</param>
        /// <param name="tangentDistance">切线距离。</param>
        /// <param name="normalRadius">法线半径。</param>
        /// <param name="tangentRadius">切线半径。</param>
        /// <param name="softness">边缘柔化比例。</param>
        /// <returns>0 至 1 的可见系数。</returns>
        /// <remarks>CPU reference for spatial half-ellipse mask, matching the shader formulas.</remarks>
        public static double Mask(double normalDistance,double tangentDistance,double normalRadius,double tangentRadius,double softness)
        {
            if(normalDistance<0||normalRadius<=0||tangentRadius<=0)return 0;
            double n=normalDistance/normalRadius,t=tangentDistance/tangentRadius;
            double d=Math.Sqrt(n*n+t*t);if(d>=1)return 0;
            double s=Math.Max(.001,Math.Min(1,softness));
            double u=Unit((d-(1-s))/s);
            return 1-u*u*(3-2*u);
        }
    }
}
