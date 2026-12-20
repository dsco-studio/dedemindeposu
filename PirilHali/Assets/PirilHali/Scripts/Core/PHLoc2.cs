using System.Collections.Generic;

namespace PirilHali
{
    // v2.0 metinleri (elle yazilir; PHLoc.cs uretilmis dosya oldugu icin ona dokunulmaz).
    // Dil sirasi PHLoc.Langs ile ayni: tr, en, de, az. Eksik dil -> Ingilizce.
    public static class PHLoc2
    {
        // v2.0 Piril Hali: tum metinler PHLoc tablosunda (tools/loc/ph_metinler.py); burasi yalnizca eski cagrilar icin kopru
        static readonly Dictionary<string, string[]> t = new Dictionary<string, string[]>();

        public static string T(string key)
        {
            if (!t.TryGetValue(key, out var v)) return PHLoc.T(key);
            int i = PHLoc.Idx;
            return i < v.Length && !string.IsNullOrEmpty(v[i]) ? v[i] : v[1];
        }

        public static string F(string key, params object[] args) => string.Format(T(key), args);
    }
}
