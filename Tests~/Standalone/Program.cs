using System;
using Reusable.HologramImpact2D;
class Program{
 static int n;static void Check(bool v,string m){if(!v)throw new Exception(m);}
 static void Run(string name,Action a){a();n++;Console.WriteLine("PASS "+name);}
 static void Main(){
 var p=new ImpactProfile(.25,.5,.25,1,5,.2,1,2);
 Run("speed clamps",()=>{Check(p.RadiusAtSpeed(0)==.2&&p.RadiusAtSpeed(100)==1,"clamp");Check(Math.Abs(p.RadiusAtSpeed(-3)-.6)<1e-10,"mid");});
 Run("growth and ellipse",()=>{var a=p.Evaluate(.125,5);Check(a.Alive&&a.NormalRadius>0&&a.NormalRadius<1&&a.TangentRadius==a.NormalRadius*2,"grow");});
 Run("hold and fade",()=>{Check(p.Evaluate(.25,5).Alpha==1&&p.Evaluate(.75,5).Alpha==1,"hold");Check(Math.Abs(p.Evaluate(.875,5).Alpha-.5)<1e-9,"fade");Check(!p.Evaluate(1,5).Alive,"expiry");});
 Run("half ellipse and soft edge",()=>{Check(ImpactProfile.Mask(-.01,0,1,2,.5)==0,"outside plane");Check(ImpactProfile.Mask(0,0,1,2,.5)==1,"center");Check(ImpactProfile.Mask(1,0,1,2,.5)==0,"edge");Check(ImpactProfile.Mask(.75,0,1,2,.5)<1&&ImpactProfile.Mask(.75,0,1,2,.5)>0,"feather");});
 Run("zero grow duration",()=>{var z=new ImpactProfile(0,1,0,1,2,1,2,1);Check(z.Evaluate(0,2).NormalRadius==2&&!z.Evaluate(1,2).Alive,"zero grow");});
 Run("invalid profile",()=>{try{new ImpactProfile(0,0,0,1,2,1,2,1);throw new Exception("accepted");}catch(ArgumentOutOfRangeException){}});
 Console.WriteLine("TOTAL "+n+" PASS");
 }
}
