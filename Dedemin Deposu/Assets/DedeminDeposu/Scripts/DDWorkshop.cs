using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Atolyenin mantigi: cirak arka planda hali yikar, halilar ipte kurur, kuruyanlar satilir.
// Oyun acikken her kare, kapaliyken de geri donuste toplu olarak hesaplanir.
public static class DDWorkshop
{
    public class Slot
    {
        public int type;        // DDRules.CarpetTypes sirasi
        public float dryLeft;   // saniye; 0 = kuru, satilmaya hazir
        public bool Dry => dryLeft <= 0f;
    }

    public static readonly List<Slot> Rope = new List<Slot>();
    public static bool Active => DDSave.apprenticeOwned;
    public static bool RopeFull => Rope.Count >= DDRules.RopeCapacity;
    public static int DryCount { get { int n = 0; foreach (var s in Rope) if (s.Dry) n++; return n; } }
    public static int DryValue => DryCount * DDRules.ApprenticeValue;

    // yeni hali ipe asildiginda / satildiginda ekranlar haber alsin
    public static event System.Action<int> Washed;            // ip sirasi
    public static event System.Action<int, int> AutoSold;     // adet, coin

    static float saveTimer;

    public static void Load()
    {
        Rope.Clear();
        if (string.IsNullOrEmpty(DDSave.rope)) return;
        foreach (var part in DDSave.rope.Split(';'))
        {
            var kv = part.Split(':');
            if (kv.Length != 2) continue;
            if (int.TryParse(kv[0], out int t) && float.TryParse(kv[1], System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out float d))
                Rope.Add(new Slot { type = Mathf.Clamp(t, 0, DDRules.CarpetTypes.Length - 1), dryLeft = d });
        }
    }

    public static void Store()
    {
        var sb = new StringBuilder();
        for (int i = 0; i < Rope.Count; i++)
        {
            if (i > 0) sb.Append(';');
            sb.Append(Rope[i].type).Append(':').Append(Rope[i].dryLeft.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture));
        }
        DDSave.rope = sb.ToString();
    }

    // ciragin rastgele sectigi hali turu: o bolume kadar acilmis sade turlerden
    static int RandomType()
    {
        int c = DDRules.Chapter;
        int max = c >= 8 ? 6 : c >= 6 ? 5 : 4;
        return Random.Range(0, max);
    }

    // dt saniye ilerlet. Donus: (yikanan, otomatik satilan, kazanilan coin)
    public static Vector3Int Tick(float dt, bool notify)
    {
        var result = Vector3Int.zero;
        if (!Active || dt <= 0f) return result;

        // kurutma
        foreach (var s in Rope) if (s.dryLeft > 0f) s.dryLeft = Mathf.Max(0f, s.dryLeft - dt);

        // otomatik hat kuru halilari satar
        if (DDSave.autoLine)
        {
            int sold = 0;
            for (int i = Rope.Count - 1; i >= 0; i--)
                if (Rope[i].Dry) { Rope.RemoveAt(i); sold++; }
            if (sold > 0)
            {
                int coins = sold * DDRules.ApprenticeValue;
                DDSave.coins += coins;
                result.y += sold; result.z += coins;
                if (notify) AutoSold?.Invoke(sold, coins);
            }
        }

        // yikama (ip doluysa cirak bekler)
        if (!RopeFull)
        {
            DDSave.apprenticeProgress += dt / DDRules.ApprenticeWashTime;
            while (DDSave.apprenticeProgress >= 1f && !RopeFull)
            {
                DDSave.apprenticeProgress -= 1f;
                Rope.Add(new Slot { type = RandomType(), dryLeft = DDRules.DryTime });
                DDSave.apprenticeWashed++;
                result.x++;
                if (notify) Washed?.Invoke(Rope.Count - 1);
            }
            if (RopeFull) DDSave.apprenticeProgress = Mathf.Min(DDSave.apprenticeProgress, 0.999f);
        }
        return result;
    }

    // oyun acikken her kare
    public static void Update(float dt)
    {
        if (!Active) return;
        Tick(Mathf.Min(dt, 0.5f), true);   // uzun duraklamalar SimulateOffline ile hesaplanir
        saveTimer += dt;
        if (saveTimer > 10f) { saveTimer = 0f; Store(); DDSave.Save(); }
    }

    // oyuncu uzaktayken gecen sure; en fazla 4 saat sayilir ve Riza o sirada daha yavas calisir
    public static Vector3Int SimulateOffline(double seconds)
    {
        if (!Active || seconds < 30) return Vector3Int.zero;
        seconds = System.Math.Min(seconds, DDRules.OfflineCapHours * 3600.0) * DDRules.OfflineRate;
        var total = Vector3Int.zero;
        float step = 2f;
        for (double t = 0; t < seconds; t += step) total += Tick((float)System.Math.Min(step, seconds - t), false);
        Store();
        DDSave.Save();
        return total;
    }

    // kuru halilari elle sat
    public static int SellDry()
    {
        int sold = 0;
        for (int i = Rope.Count - 1; i >= 0; i--)
            if (Rope[i].Dry) { Rope.RemoveAt(i); sold++; }
        int coins = sold * DDRules.ApprenticeValue;
        DDSave.coins += coins;
        Store();
        DDSave.Save();
        return coins;
    }

    public static int SellOne(int index)
    {
        if (index < 0 || index >= Rope.Count || !Rope[index].Dry) return 0;
        Rope.RemoveAt(index);
        int coins = DDRules.ApprenticeValue;
        DDSave.coins += coins;
        Store();
        DDSave.Save();
        return coins;
    }
}
