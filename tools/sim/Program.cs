using System; using System.Linq; using PirilHali;
// Kullanim: dotnet out/sim.dll [bas] [son] [deneme] [dikkatsizlik 0..1]
class P {
  static void Main(string[] a) {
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
