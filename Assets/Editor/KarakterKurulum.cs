using UnityEngine;
using UnityEditor;

public class KarakterKurulum
{
    [MenuItem("Restoran/Karakter Verileri Oluştur")]
    public static void Olustur()
    {
        string[] karakterler = { "dede", "doktor", "hijab", "mark", "ogretmen", "rapper", "serif", "tomas", "walt", "yakisikli" };
        string kok = "Assets/Sprites/Karakterler/karakterler";
        string cikis = "Assets/Karakterler";

        if (!AssetDatabase.IsValidFolder(cikis))
            AssetDatabase.CreateFolder("Assets", "Karakterler");

        MusteriYoneticisi yonetici = Object.FindFirstObjectByType<MusteriYoneticisi>();
        var veriListesi = new System.Collections.Generic.List<KarakterVerisi>();

        foreach (string ad in karakterler)
        {
            string klasor = $"{kok}/{ad}";
            string assetYolu = $"{cikis}/Karakter_{ad}.asset";

            Sprite normal = YukleSprite(klasor, ad, "normal");
            Sprite kizgin = YukleSprite(klasor, ad, "kizgin");
            Sprite mutlu  = YukleSprite(klasor, ad, "mutlu");

            if (normal == null)
            {
                Debug.LogWarning($"'{ad}' için normal sprite bulunamadı, atlandı.");
                continue;
            }

            KarakterVerisi veri = AssetDatabase.LoadAssetAtPath<KarakterVerisi>(assetYolu);
            if (veri == null)
            {
                veri = ScriptableObject.CreateInstance<KarakterVerisi>();
                AssetDatabase.CreateAsset(veri, assetYolu);
            }

            veri.karakterAdi  = ad;
            veri.normalSprite = normal;
            veri.kizginSprite = kizgin;
            veri.mutluSprite  = mutlu;
            EditorUtility.SetDirty(veri);
            veriListesi.Add(veri);
            Debug.Log($"✓ {ad}");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (yonetici != null)
        {
            SerializedObject so = new SerializedObject(yonetici);
            SerializedProperty prop = so.FindProperty("karakterler");
            prop.arraySize = veriListesi.Count;
            for (int i = 0; i < veriListesi.Count; i++)
                prop.GetArrayElementAtIndex(i).objectReferenceValue = veriListesi[i];
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(yonetici);
            Debug.Log($"MusteriYoneticisi'ne {veriListesi.Count} karakter atandı.");
        }
        else
        {
            Debug.LogWarning("Sahnede MusteriYoneticisi bulunamadı. Önce 'Müşteri Sistemi Kur'u çalıştır.");
        }
    }

    // Dosya adında boşluk veya alt çizgi olabilir, ikisini de dener
    private static Sprite YukleSprite(string klasor, string ad, string durum)
    {
        string[] adaylar = {
            $"{klasor}/{ad}_{durum}.png",
            $"{klasor}/{ad} {durum}.png"
        };
        foreach (string yol in adaylar)
        {
            Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(yol);
            if (s != null) return s;
        }
        return null;
    }
}
