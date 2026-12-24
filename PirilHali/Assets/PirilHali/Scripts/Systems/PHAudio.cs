using System.Collections.Generic;
using UnityEngine;

namespace PirilHali
{
    // Ses efektleri (havuzlu) ve bahce ambiyansi.
    public class PHAudio : MonoBehaviour
    {
        static PHAudio I;
        readonly List<AudioSource> pool = new List<AudioSource>();
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        AudioSource amb;
        // muzik: ekrana gore parca, aralarinda capraz gecis
        readonly AudioSource[] mus = new AudioSource[2];
        readonly float[] musW = { 1f, 0f };
        static readonly string[] Tracks = { "mus_menu", "mus_game", "mus_game2" };   // 0 menu, 1 ve 2 oyun (bolum bolum degisir)
        const float XFade = 1.6f;
        int cur;                             // calan kaynak
        readonly int[] parca = { 0, 1 };     // kaynaklara yuklu parcalar
        int istenen;                         // calmasi istenen parca
        float musVol;
        bool xfading;
        float duck = 1f;          // kazanma muzigi calarken muzik kisilir
        int next;

        public static void Create(Transform parent)
        {
            var go = new GameObject("Ses");
            go.transform.SetParent(parent, false);
            I = go.AddComponent<PHAudio>();
            for (int i = 0; i < 10; i++)
            {
                var s = go.AddComponent<AudioSource>();
                s.playOnAwake = false;
                I.pool.Add(s);
            }
            I.amb = go.AddComponent<AudioSource>();
            I.amb.loop = true;
            I.amb.playOnAwake = false;
            I.amb.volume = 0f;
            // v1.2: bahce ambiyansi kaldirildi (kullanici istegi) -> amb kaynagi bos kalir
            for (int i = 0; i < 2; i++)
            {
                var m = go.AddComponent<AudioSource>();
                m.loop = true;
                m.playOnAwake = false;
                m.volume = 0f;
                m.clip = Resources.Load<AudioClip>("Audio/" + Tracks[i]);
                I.mus[i] = m;
            }
            ApplyAmbience();
        }

        AudioClip Clip(string name)
        {
            if (!clips.TryGetValue(name, out var c))
            {
                c = Resources.Load<AudioClip>("Audio/" + name);
                clips[name] = c;
            }
            return c;
        }

        public static void Play(string name, float volume = 1f, float pitchJitter = 0.04f, float pitch = 1f)
        {
            if (I == null || !PHSave.sfx) return;
            var c = I.Clip(name);
            if (c == null) return;
            if (PHDebugTour.VideoMode) Debug.Log("VSES|" + name + "|" + volume.ToString(System.Globalization.CultureInfo.InvariantCulture) + "|" + pitch.ToString(System.Globalization.CultureInfo.InvariantCulture));
            var s = I.pool[I.next];
            I.next = (I.next + 1) % I.pool.Count;
            s.pitch = pitch * (1f + Random.Range(-pitchJitter, pitchJitter));
            s.volume = volume;
            s.clip = c;
            s.Play();
        }

        public static void ApplyAmbience()
        {
            if (I == null) return;
            if (I.amb.clip != null && PHSave.ambience && !I.amb.isPlaying) I.amb.Play();
            var m = I.mus[I.cur];
            if (m.clip != null && PHSave.music && !m.isPlaying) m.Play();
        }

        // gelistirme: siradaki parcaya gecisi hemen baslat
        public static void DebugNextTrack()
        {
            if (I == null) return;
            I.istenen = (I.istenen + 1) % Tracks.Length;
        }

        public static void SetGameMusic(bool game) => SetMusic(game ? 1 : 0);
        public static void SetMusic(int k) { if (I != null) I.istenen = Mathf.Clamp(k, 0, Tracks.Length - 1); }

        public static string NowPlaying => I == null ? "" : Tracks[I.parca[I.cur]] + (I.xfading ? " -> " + Tracks[I.parca[1 - I.cur]] : "");

        public static void Duck(float seconds)
        {
            if (I != null) I.duckTimer = seconds;
        }
        float duckTimer;

        void Update()
        {
            if (amb == null) return;
            // muzik: kazanma sesinde kisa sureligine kisilir
            duckTimer -= PHTime.Dt;
            duck = Mathf.MoveTowards(duck, duckTimer > 0 ? 0.25f : 1f, PHTime.Dt * 1.5f);
            float dt = PHTime.Dt;
            float mt = PHSave.music ? 0.30f * duck : 0f;
            musVol = Mathf.MoveTowards(musVol, mt, dt * 0.4f);
            var a = mus[cur];
            int nx = 1 - cur;
            if (PHSave.music && a.clip != null)
            {
                if (!a.isPlaying) a.Play();
                if (xfading && !mus[nx].isPlaying) mus[nx].Play();
                // v2.0: menude menu parcasi, oyunda oyun parcasi (yumusak gecis)
                if (!xfading && istenen != parca[cur])
                {
                    if (parca[nx] != istenen) { parca[nx] = istenen; mus[nx].clip = Resources.Load<AudioClip>("Audio/" + Tracks[istenen]); }
                    if (mus[nx].clip == null) { istenen = parca[cur]; return; }
                    xfading = true;
                    mus[nx].time = 0f;
                    mus[nx].Play();
                }
                if (xfading)
                {
                    musW[cur] = Mathf.Max(0f, musW[cur] - dt / XFade);
                    musW[nx] = Mathf.Min(1f, musW[nx] + dt / XFade);
                    if (musW[cur] <= 0f)
                    {
                        a.Stop();
                        cur = nx;
                        xfading = false;
                    }
                }
            }
            for (int i = 0; i < 2; i++)
            {
                mus[i].volume = musVol * musW[i];
                if (musVol <= 0.001f && !PHSave.music && mus[i].isPlaying) mus[i].Pause();
            }
            float target = PHSave.ambience ? (PHSave.music ? 0.22f : 0.5f) : 0f;
            amb.volume = Mathf.MoveTowards(amb.volume, target, PHTime.Dt * 0.5f);
            if (amb.volume <= 0.001f && !PHSave.ambience && amb.isPlaying) amb.Pause();
            if (PHSave.ambience && !amb.isPlaying && amb.clip != null) amb.Play();
        }

        // kisa yollar (v2.0 Piril Hali sesleri)
        public static void Tap() => Play("sfx_tap", 0.6f);
        public static void Select() => Play("sfx_select", 0.55f);
        public static void Error() => Play("sfx_error", 0.6f, 0f);
        public static void Win() { Duck(3.5f); Play("sfx_win", 0.9f, 0f); }
        public static void Fail() { Duck(2f); Play("sfx_fail", 0.85f, 0f); }
        public static void Coin() => Play("sfx_coin", 0.6f, 0.08f);
        public static void Found() => Play("sfx_found", 0.8f, 0.05f);
        public static void Meow() => Play("sfx_meow", 0.7f, 0.08f);
        public static void Gum() => Play("sfx_gum", 0.8f, 0.08f);
        public static void Bubble() => Play("sfx_bubble", 0.6f, 0.1f);
        public static void Magnet() => Play("sfx_magnet", 0.8f, 0f);

        // surtme sesi: alet hareket ettikce kisa ornegi tekrar tetikler (hiz/kaldirilan kire gore ses)
        float nextScrub;
        public static void Scrub(Tool t, float intensity, float kir = 0f)
        {
            if (I == null || intensity <= 0.02f || PHTime.T < I.nextScrub) return;
            string c; float gap;
            switch (t)
            {
                case Tool.Hose: c = "sfx_spray"; gap = 0.5f; break;
                case Tool.Spray: c = "sfx_bubble"; gap = 0.42f; break;
                case Tool.Steam: c = "sfx_steam"; gap = 0.55f; break;
                case Tool.Comb: c = "sfx_comb"; gap = 0.52f; break;
                case Tool.Needle: c = "sfx_stitch"; gap = 0.42f; break;
                case Tool.Roller: c = "sfx_roller"; gap = 0.5f; break;
                default: c = "sfx_brush"; gap = 0.32f; break;
            }
            I.nextScrub = PHTime.T + gap;
            Play(c, Mathf.Lerp(0.25f, 0.75f, Mathf.Clamp01(intensity)), 0.1f);
        }
    }
}
