using UnityEngine;
using UnityEditor;

public class IcecekDuzelt
{
    [MenuItem("Restoran/İçecek Bardaklarını Düzelt")]
    public static void Duzelt()
    {
        string bosBardakYolu = "Assets/Sprites/Icecekler/bos bardak.png";
        string salgamYolu    = "Assets/Sprites/Icecekler/salgam.png";
        string ayranYolu     = "Assets/Sprites/Icecekler/ayran.png";

        ZorlaSprite(bosBardakYolu);
        ZorlaSprite(salgamYolu);
        ZorlaSprite(ayranYolu);

        Sprite bosBardak = AssetDatabase.LoadAssetAtPath<Sprite>(bosBardakYolu);
        Sprite salgam    = AssetDatabase.LoadAssetAtPath<Sprite>(salgamYolu);
        Sprite ayran     = AssetDatabase.LoadAssetAtPath<Sprite>(ayranYolu);

        IcecekYuvasi[] hepsi = Object.FindObjectsByType<IcecekYuvasi>(FindObjectsSortMode.None);
        int duzeltilen = 0;

        foreach (IcecekYuvasi yuva in hepsi)
        {
            // Nesne veya parent adına göre türü belirle
            string ad = yuva.gameObject.name.ToLower()
                        + " " + (yuva.transform.parent?.name ?? "").ToLower();

            bool isSalgam = ad.Contains("salgam");
            bool isAyran  = ad.Contains("ayran");

            Sprite doluSprite = isSalgam ? salgam : (isAyran ? ayran : null);

            SerializedObject so = new SerializedObject(yuva);
            bool degisti = false;

            // bosBardakSprite
            if (so.FindProperty("bosBardakSprite").objectReferenceValue == null && bosBardak != null)
            {
                so.FindProperty("bosBardakSprite").objectReferenceValue = bosBardak;
                degisti = true;
            }

            // doluBardakSprite
            if (doluSprite != null && so.FindProperty("doluBardakSprite").objectReferenceValue == null)
            {
                so.FindProperty("doluBardakSprite").objectReferenceValue = doluSprite;
                degisti = true;
            }

            // urunSprite
            if (doluSprite != null && so.FindProperty("urunSprite").objectReferenceValue == null)
            {
                so.FindProperty("urunSprite").objectReferenceValue = doluSprite;
                degisti = true;
            }

            if (degisti)
            {
                so.ApplyModifiedProperties();

                // Edit modda Awake çalışmaz — SpriteRenderer'ı manuel güncelle
                SpriteRenderer sr = yuva.GetComponent<SpriteRenderer>();
                if (sr != null && sr.sprite == null && bosBardak != null)
                    sr.sprite = bosBardak;

                EditorUtility.SetDirty(yuva);
                duzeltilen++;
                Debug.Log($"✓ {yuva.gameObject.name}: bosBardak={bosBardak?.name}, dolu={doluSprite?.name}, urun={doluSprite?.name}");
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"{duzeltilen} bardak düzeltildi.");

        // MusteriYoneticisi.mevcutUrunler referanslarını da düzelt
        MusteriYoneticisi yonetici = Object.FindFirstObjectByType<MusteriYoneticisi>();
        if (yonetici != null)
        {
            SerializedObject soYon = new SerializedObject(yonetici);
            SerializedProperty urunlerProp = soYon.FindProperty("mevcutUrunler");
            urunlerProp.arraySize = 2;
            urunlerProp.GetArrayElementAtIndex(0).objectReferenceValue = salgam;
            urunlerProp.GetArrayElementAtIndex(1).objectReferenceValue = ayran;
            soYon.ApplyModifiedProperties();
            EditorUtility.SetDirty(yonetici);
            Debug.Log("MusteriYoneticisi.mevcutUrunler → [salgam, ayran] olarak güncellendi.");
        }
        else
        {
            Debug.LogWarning("MusteriYoneticisi sahnede bulunamadı.");
        }
    }

    private static void ZorlaSprite(string yol)
    {
        TextureImporter ti = AssetImporter.GetAtPath(yol) as TextureImporter;
        if (ti != null && (ti.textureType != TextureImporterType.Sprite || ti.spriteImportMode != SpriteImportMode.Single))
        {
            ti.textureType      = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.SaveAndReimport();
        }
    }
}
