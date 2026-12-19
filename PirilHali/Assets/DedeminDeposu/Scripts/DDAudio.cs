using System.Collections.Generic;
using UnityEngine;

// Kodla uretilen sesler: firca surtunmesi, hortum suyu, tamamlanma melodisi, coin ve tiklama.
// Ileride gercek ses kayitlari gelince klipleri degistirmek yeterli.
public class DDAudio : MonoBehaviour
{
    static DDAudio I;
    AudioSource brushSrc, brushWetSrc, ambSrc, sfx;
    readonly Dictionary<string, AudioSource> toolSrc = new Dictionary<string, AudioSource>();
    readonly Dictionary<string, float> toolTarget = new Dictionary<string, float>();
    AudioSource[] music = new AudioSource[2];
    int musicFront;
    string musicName;
    bool ambienceOn;
    float brushTarget, brushWet;
    AudioClip chime, coin, click, whoosh, rare, paper, buy, unlock, chapter, puff, splash;

    const float MusicVolume = 0.5f;
    const float AmbienceVolume = 0.35f;

    const int Rate = 44100;
    static readonly string[] ToolLoops = { "sfx_hortum", "sfx_rulo", "sfx_sprey", "sfx_basinc", "sfx_buhar" };

    public static void Create(Transform parent)
    {
        if (I != null) return;
        var go = new GameObject("Sesler");
        go.transform.SetParent(parent, false);
        I = go.AddComponent<DDAudio>();
        I.Build();
        ApplyMute();
    }

    public static void ApplyMute() { AudioListener.volume = DDSave.soundOn ? 1f : 0f; }

    // Resources/Audio altindaki ses dosyalari varsa onlar, yoksa kodla uretilen yedekler kullanilir
    static AudioClip Load(string name) => Resources.Load<AudioClip>("Audio/" + name);

    void Build()
    {
        brushSrc = Loop(Load("sfx_firca_kuru") ?? BrushClip());
        brushWetSrc = Loop(Load("sfx_firca_islak") ?? BrushClip());
        // alet donguleri: hortum, rulo, sprey, basincli yikama, buhar
        foreach (var n in ToolLoops)
        {
            var c = Load(n) ?? (n == "sfx_rulo" ? BrushClip() : WaterClip());
            toolSrc[n] = Loop(c);
            toolTarget[n] = 0f;
        }
        ambSrc = Loop(Load("amb_atolye"));
        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        for (int i = 0; i < 2; i++)
        {
            music[i] = gameObject.AddComponent<AudioSource>();
            music[i].loop = true;
            music[i].playOnAwake = false;
            music[i].volume = 0f;
        }

        var synthChime = Chime(new[] { 1046.5f, 1318.5f, 1568f, 2093f }, new[] { 0f, 0.08f, 0.16f, 0.26f }, 1.3f, 0.18f);
        chime = Load("sfx_hali_bitti") ?? synthChime;
        coin = Load("sfx_coin") ?? Chime(new[] { 1975.5f, 2637f }, new[] { 0f, 0.05f }, 0.35f, 0.16f);
        click = Load("sfx_tik") ?? Tick();
        whoosh = Load("sfx_gecis") ?? Whoosh();
        rare = Load("sfx_nadir_hali") ?? chime;
        paper = Load("sfx_kagit") ?? whoosh;
        buy = Load("sfx_satin_alma") ?? coin;
        unlock = Load("sfx_kilit_acilma") ?? buy;
        chapter = Load("sfx_bolum_bitti") ?? chime;
        puff = Load("sfx_toz");
        splash = Load("sfx_sicrama");
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        float fx = DDSave.sfxVol, mu = DDSave.musicVol;
        sfx.volume = fx;
        // firca: kuru (toz) ve islak (camur) sesleri arasinda yumusak gecis
        brushSrc.volume = Mathf.MoveTowards(brushSrc.volume, brushTarget * (1f - brushWet) * fx, dt * 6f);
        brushWetSrc.volume = Mathf.MoveTowards(brushWetSrc.volume, brushTarget * brushWet * fx, dt * 6f);
        brushWetSrc.pitch = brushSrc.pitch;

        // alet donguleri: her kare cagrilmayan ses yumusakca susar
        float toolSum = 0f;
        foreach (var kv in toolSrc)
        {
            float target = toolTarget[kv.Key] * fx;
            kv.Value.volume = Mathf.MoveTowards(kv.Value.volume, target, dt * (target > kv.Value.volume ? 4f : 3f));
            toolSum += kv.Value.volume;
        }
        foreach (var k in ToolLoops) toolTarget[k] = 0f;

        // muzik capraz gecisi; temizlik sirasinda muzik hafifce kisilir
        float duck = 1f - 0.25f * Mathf.Clamp01((brushSrc.volume + brushWetSrc.volume + toolSum) * 1.5f / Mathf.Max(0.2f, fx));
        for (int i = 0; i < 2; i++)
        {
            float target = (i == musicFront && musicName != null) ? MusicVolume * duck * mu : 0f;
            music[i].volume = Mathf.MoveTowards(music[i].volume, target, dt / 1.5f);
            if (i != musicFront && music[i].volume <= 0f && music[i].isPlaying) music[i].Stop();
        }
        ambSrc.volume = Mathf.MoveTowards(ambSrc.volume, ambienceOn ? AmbienceVolume * fx : 0f, dt / 2f);
    }

    AudioSource Loop(AudioClip c)
    {
        var s = gameObject.AddComponent<AudioSource>();
        s.clip = c;
        s.loop = true;
        s.playOnAwake = false;
        s.volume = 0f;
        if (c != null) s.Play();
        return s;
    }

    // ---------- Disaridan kullanim ----------
    // wet: 0 = kuru toz fircalama, 1 = islak camur fircalama
    public static void Brush(float volume, float pitch, float wet = 0f)
    {
        if (I == null) return;
        I.brushTarget = volume;
        I.brushWet = Mathf.MoveTowards(I.brushWet, wet, Time.deltaTime * 3f);
        I.brushSrc.pitch = Mathf.Lerp(I.brushSrc.pitch, pitch, Time.deltaTime * 10f);
    }

    // ekrana gore muzik: ayni parca zaten caliyorsa dokunmaz, degilse yumusakca gecer
    public static void Music(string name)
    {
        if (I == null || name == I.musicName) return;
        var clip = Load(name);
        if (clip == null) return;
        I.musicName = name;
        I.musicFront = 1 - I.musicFront;
        var src = I.music[I.musicFront];
        src.clip = clip;
        src.volume = 0f;
        src.Play();
    }

    // reklam sirasinda butun sesler durur
    public static void Pause() { AudioListener.pause = true; }
    public static void Resume() { AudioListener.pause = false; }

    public static void Ambience(bool on) { if (I != null) I.ambienceOn = on; }

    // aletin calisma sesi: calistigi her kare cagrilir, cagrilmazsa kendiliginden susar
    public static void ToolLoop(string name, float volume)
    {
        if (I == null || name == null || !I.toolTarget.ContainsKey(name)) return;
        I.toolTarget[name] = volume;
    }

    public static void StopLoops()
    {
        if (I == null) return;
        I.brushTarget = 0f;
        I.brushSrc.volume = 0f;
        I.brushWetSrc.volume = 0f;
        foreach (var src in I.toolSrc.Values) src.volume = 0f;
        foreach (var k in ToolLoops) I.toolTarget[k] = 0f;
    }

    public static void Click() { if (I != null) I.sfx.PlayOneShot(I.click, 0.5f); }
    public static void Coin() { if (I != null) I.sfx.PlayOneShot(I.coin, 0.45f); }
    public static void Done() { if (I != null) I.sfx.PlayOneShot(I.chime, 0.9f); }
    public static void Swoosh() { if (I != null) I.sfx.PlayOneShot(I.whoosh, 0.35f); }
    public static void Rare() { if (I != null) I.sfx.PlayOneShot(I.rare, 0.95f); }
    public static void Paper() { if (I != null) I.sfx.PlayOneShot(I.paper, 0.7f); }
    public static void Buy() { if (I != null) I.sfx.PlayOneShot(I.buy, 0.8f); }
    public static void Unlock() { if (I != null) I.sfx.PlayOneShot(I.unlock, 0.85f); }
    public static void Chapter() { if (I != null) I.sfx.PlayOneShot(I.chapter, 0.9f); }
    public static void Puff() { if (I != null && I.puff != null) I.sfx.PlayOneShot(I.puff, 0.35f); }
    public static void Splash() { if (I != null && I.splash != null) I.sfx.PlayOneShot(I.splash, 0.5f); }

    // ---------- Ses uretimi ----------
    AudioClip BrushClip()
    {
        var raw = new float[Rate + 2000];
        var rnd = new System.Random(3);
        float lp = 0f, lp2 = 0f;
        for (int i = 0; i < raw.Length; i++)
        {
            float w = (float)(rnd.NextDouble() * 2.0 - 1.0);
            lp += 0.08f * (w - lp);
            lp2 += 0.35f * (w - lp2);
            float mod = 0.65f + 0.35f * Mathf.Sin(i * 2f * Mathf.PI * 9f / Rate);
            raw[i] = (lp * 3.2f + (lp2 - lp) * 0.7f) * mod;
        }
        return LoopClip("firca", raw, Rate, 2000, 0.8f);
    }

    AudioClip WaterClip()
    {
        var raw = new float[Rate + 4000];
        var rnd = new System.Random(7);
        float lp1 = 0f, lp2 = 0f, lp3 = 0f, wob = 0f;
        for (int i = 0; i < raw.Length; i++)
        {
            float w = (float)(rnd.NextDouble() * 2.0 - 1.0);
            lp1 += 0.12f * (w - lp1);
            lp2 += 0.12f * (lp1 - lp2);
            lp3 += 0.02f * (w - lp3);
            wob += 0.0004f * ((float)rnd.NextDouble() * 2f - 1f) - wob * 0.0002f;
            float mod = 0.8f + 0.2f * Mathf.Sin(i * 2f * Mathf.PI * 3f / Rate) + wob * 40f;
            raw[i] = (lp2 * 2.6f + lp3 * 2.0f) * Mathf.Clamp(mod, 0.5f, 1.2f);
        }
        return LoopClip("hortum", raw, Rate, 4000, 0.7f);
    }

    static AudioClip LoopClip(string name, float[] raw, int len, int fade, float peakTo)
    {
        var data = new float[len];
        for (int i = 0; i < len; i++) data[i] = raw[i];
        for (int k = 0; k < fade; k++)
        {
            float t = k / (float)fade;
            data[k] = raw[k] * t + raw[len + k] * (1f - t);
        }
        Normalize(data, peakTo);
        var clip = AudioClip.Create(name, len, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    static AudioClip Chime(float[] freqs, float[] starts, float seconds, float amp)
    {
        int len = (int)(Rate * seconds);
        var d = new float[len];
        for (int j = 0; j < freqs.Length; j++)
        {
            int s0 = (int)(starts[j] * Rate);
            for (int i = s0; i < len; i++)
            {
                float t = (i - s0) / (float)Rate;
                float env = Mathf.Exp(-t * 4.5f) * Mathf.Min(1f, t * 300f);
                float f = freqs[j];
                d[i] += amp * env * (Mathf.Sin(2f * Mathf.PI * f * t) + 0.25f * Mathf.Sin(4f * Mathf.PI * f * t));
            }
        }
        var clip = AudioClip.Create("chime", len, 1, Rate, false);
        clip.SetData(d, 0);
        return clip;
    }

    // tahta dugmeye dokunma gibi kisa, yumusak tik
    static AudioClip Tick()
    {
        int len = (int)(Rate * 0.06f);
        var d = new float[len];
        var rnd = new System.Random(11);
        float lp = 0f;
        for (int i = 0; i < len; i++)
        {
            float t = i / (float)Rate;
            float w = (float)(rnd.NextDouble() * 2.0 - 1.0);
            lp += 0.3f * (w - lp);
            d[i] = (lp * 0.8f + 0.5f * Mathf.Sin(2f * Mathf.PI * 520f * t)) * Mathf.Exp(-t * 70f);
        }
        Normalize(d, 0.7f);
        var clip = AudioClip.Create("tik", len, 1, Rate, false);
        clip.SetData(d, 0);
        return clip;
    }

    // sahne gecisi icin yumusak hisirti
    static AudioClip Whoosh()
    {
        int len = (int)(Rate * 0.6f);
        var d = new float[len];
        var rnd = new System.Random(19);
        float lp = 0f;
        for (int i = 0; i < len; i++)
        {
            float t = i / (float)len;
            float w = (float)(rnd.NextDouble() * 2.0 - 1.0);
            float k = 0.02f + 0.15f * Mathf.Sin(t * Mathf.PI);
            lp += k * (w - lp);
            d[i] = lp * Mathf.Sin(t * Mathf.PI);
        }
        Normalize(d, 0.6f);
        var clip = AudioClip.Create("whoosh", len, 1, Rate, false);
        clip.SetData(d, 0);
        return clip;
    }

    static void Normalize(float[] d, float to)
    {
        float peak = 0.0001f;
        for (int i = 0; i < d.Length; i++) peak = Mathf.Max(peak, Mathf.Abs(d[i]));
        for (int i = 0; i < d.Length; i++) d[i] = d[i] / peak * to;
    }
}
