using NUnit.Framework;
namespace Reusable.HologramImpact2D.Tests
{
    public class ImpactProfileTests
    {
        [Test] public void GrowthHoldFade()
        {
            var p=new ImpactProfile(.25,.5,.25,1,5,.2,1,2);
            Assert.That(p.Evaluate(.25,5).NormalRadius, Is.EqualTo(1d));
            Assert.That(p.Evaluate(.875,5).Alpha, Is.EqualTo(.5d).Within(1e-9));
            Assert.That(p.Evaluate(1,5).Alive, Is.False);
        }
        [Test] public void HalfEllipse()
        {
            Assert.That(ImpactProfile.Mask(-.1,0,1,2,.5), Is.Zero);
            Assert.That(ImpactProfile.Mask(0,0,1,2,.5), Is.EqualTo(1d));
            Assert.That(ImpactProfile.Mask(1,0,1,2,.5), Is.Zero);
        }
    }
}
