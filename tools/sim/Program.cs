using System; using System.Linq; using PirilHali;
// Kullanim: dotnet out/sim.dll [bas] [son] [deneme] [dikkatsizlik 0..1]
class P {
  // oyuncu tipine gore kazanma: dotnet out/sim.dll tip [eski]  -> bolum araligi x (kolay/orta/zor/cok zor)
  static int Eski(LevelDef d) { float f=new[]{2.1f,1.62f,1.52f,1.5f}[d.tier]; if (d.n>0 && d.n<=5) f=3f; else if (d.intro>=0) f=2.4f; return Math.Max(15,(int)Math.Ceiling(PHBot.Solve(d,false)*f/5f)*5); }   // 24 Ara 2026'ya kadarki depo
  static void Tip(bool eski) {
    foreach (var o in new[]{.3f,.5f,.7f,.9f}) { Console.Write($"dikkatsizlik {o:F1}: ");
      foreach (var (x,y) in new[]{(6,30),(31,60),(61,120),(121,300),(301,480),(481,540)}) { var w=new double[4]; var c=new int[4]; int sifir=0;
        for (int n=x;n<=y;n++) { var d=PHRules.Generate(n,n*7919+13); int su=eski?Eski(d):PHRules.WaterFor(d); int k=0; for (int t=0;t<12;t++) if (PHBot.Solve(d,true,500+t,14,o)<=su) k++; w[d.tier]+=k/12.0; c[d.tier]++; if (k==0) sifir++; }
        Console.Write($" | {x}-{y}: "+string.Join("/",Enumerable.Range(0,4).Select(i=>c[i]==0?"-":(100*w[i]/c[i]).ToString("F0")))+$" ort {100*w.Sum()/c.Sum():F0} duvar {sifir}"); } Console.WriteLine(); }
  }
  static void Main(string[] a) {
    if (a.Length>0 && a[0]=="tip") { Tip(a.Length>1); return; }
    int A = a.Length>0?int.Parse(a[0]):1, B = a.Length>1?int.Parse(a[1]):60, T = a.Length>2?int.Parse(a[2]):6;
    float S = a.Length>3?float.Parse(a[3], System.Globalization.CultureInfo.InvariantCulture):0f;
    double[] tierWin=new double[4]; int[] tierN=new int[4]; double[] st=new double[4];
    var lines=new System.Collections.Generic.List<string>();
    for (int n=A;n<=B;n++){
      var d=PHRules.Generate(n, n*7919+13);
      float bot=PHBot.Solve(d,false);
      int w=PHRules.WaterFor(d);
      int win=0; float hs=0; double stars=0;
      for(int t=0;t<T;t++){ float h=PHBot.Solve(d,true,t+1,14,S); hs+=h; if(h<=w){ win++; stars+=PHRules.Stars(1f-h/w);} }
      string mech = string.Join("",new[]{d.cover[0]>0?"D":"",d.cover[1]>0?"M":"",d.cover[2]>0?"C":"",d.cover[3]>0?"H":"",d.cover[4]>0?"S":"",d.cover[5]>0?"O":"",d.cover[6]>0?"P":"",d.gum>0?"g"+d.gum:"",d.stones>0?"s"+d.stones:"",d.items>0?"i"+d.items:"",d.knots>0?"k"+d.knots:"",d.tears>0?"t"+d.tears:""});
      lines.Add($"{n} {d.tier} {d.intro} {mech} {w} {bot:F1} {hs/T:F1} {100.0*win/T:F0}");
      tierWin[d.tier]+=win/(double)T; tierN[d.tier]++; st[d.tier]+= win>0? stars/win:0;
    }
    if (B-A<=80) foreach(var l in lines) Console.WriteLine(l);
    for(int t=0;t<4;t++) if(tierN[t]>0) Console.WriteLine($"tier{t}: kazanma {100*tierWin[t]/tierN[t]:F0}%  ort.yildiz {st[t]/tierN[t]:F2}  n={tierN[t]}");
  }
}
