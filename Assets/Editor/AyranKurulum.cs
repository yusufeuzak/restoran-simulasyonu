using UnityEngine;
using UnityEditor;

public class AyranKurulum
{
    [MenuItem("Restoran/Ayran Makinesi Kur")]
    public static void Kur()
    {
        string ayranYolu   = "Assets/Sprites/Icecekler/ayran.png";
        string bosBardakYolu = "Assets/Sprites/Icecekler/bos bardak.png";

        // Sprite import modunu zorla
        ZorlaSprite(ayranYolu);
        ZorlaSprite(bosBardakYolu);

        Sprite ayranSprite   = AssetDatabase.LoadAssetAtPath<Sprite>(ayranYolu);
        Sprite bosBardakSprite = AssetDatabase.LoadAssetAtPath<Sprite>(bosBardakYolu);

        // --- AyranIstasyonu ---
        GameObject istasyon = GameObject.Find("AyranIstasyonu");
        if (istasyon == null) istasyon = new GameObject("AyranIstasyonu");

        SalgamMakinesi makine = istasyon.GetComponent<SalgamMakinesi>();
        if (makine == null) makine = istasyon.AddComponent<SalgamMakinesi>();

        IcecekYuvasi[] bardaklar = new IcecekYuvasi[3];

        for (int i = 0; i < 3; i++)
        {
            string isim = "AyranBardak_" + (i + 1);
            Transform mevcutTr = istasyon.transform.Find(isim);
            GameObject bardakObj = mevcutTr != null
                ? mevcutTr.gameObject
                : new GameObject(isim);

            bardakObj.transform.SetParent(istasyon.transform);
            if (mevcutTr == null)
                bardakObj.transform.localPosition = new Vector3(i * 1.2f, 0f, 0f);

            SpriteRenderer bardakSR = bardakObj.GetComponent<SpriteRenderer>();
            if (bardakSR == null) bardakSR = bardakObj.AddComponent<SpriteRenderer>();
            if (bosBardakSprite != null) bardakSR.sprite = bosBardakSprite;
            bardakSR.sortingOrder = 3;

            IcecekYuvasi yuva = bardakObj.GetComponent<IcecekYuvasi>();
            if (yuva == null) yuva = bardakObj.AddComponent<IcecekYuvasi>();

            // BarArka
            Transform barArkaTr = bardakObj.transform.Find("BarArka");
            GameObject barArkaObj;
            if (barArkaTr != null)
            {
                barArkaObj = barArkaTr.gameObject;
            }
            else
            {
                barArkaObj = new GameObject("BarArka");
                barArkaObj.transform.SetParent(bardakObj.transform);
                barArkaObj.transform.localPosition = new Vector3(0f, -0.4f, 0f);
                barArkaObj.transform.localScale = Vector3.one;
                barArkaObj.AddComponent<SpriteRenderer>().sortingOrder = 4;
                barArkaObj.SetActive(false);
            }

            // BarDolu
            Transform barDoluTr = bardakObj.transform.Find("BarDolu");
            GameObject barDoluObj;
            if (barDoluTr != null)
            {
                barDoluObj = barDoluTr.gameObject;
            }
            else
            {
                barDoluObj = new GameObject("BarDolu");
                barDoluObj.transform.SetParent(bardakObj.transform);
                barDoluObj.transform.localPosition = new Vector3(0f, -0.4f, 0f);
                barDoluObj.transform.localScale = Vector3.one;
                barDoluObj.AddComponent<SpriteRenderer>().sortingOrder = 5;
            }

            // IcecekYuvasi alanlarını ata
            SerializedObject so = new SerializedObject(yuva);
            so.FindProperty("bosBardakSprite").objectReferenceValue = bosBardakSprite;
            so.FindProperty("doluBardakSprite").objectReferenceValue = ayranSprite;
            so.FindProperty("urunSprite").objectReferenceValue = ayranSprite;
            so.FindProperty("barDolu").objectReferenceValue = barDoluObj.transform;
            so.FindProperty("barArka").objectReferenceValue = barArkaObj.transform;
            so.ApplyModifiedProperties();

            EditorUtility.SetDirty(bardakObj);
            bardaklar[i] = yuva;
        }

        // Bardakları makineye bağla
        SerializedObject soMakine = new SerializedObject(makine);
        SerializedProperty prop = soMakine.FindProperty("bardaklar");
        prop.arraySize = 3;
        for (int i = 0; i < 3; i++)
            prop.GetArrayElementAtIndex(i).objectReferenceValue = bardaklar[i];
        soMakine.ApplyModifiedProperties();
        EditorUtility.SetDirty(istasyon);

        Selection.activeGameObject = istasyon;
        Debug.Log("Ayran makinesi kuruldu! AyranIstasyonu ve bardakları sahneye eklendi.\nBarArka/BarDolu spritelarını şalgam bardaklarından kopyalayarak ata.");
    }

    private static void ZorlaSprite(string yol)
    {
        TextureImporter ti = AssetImporter.GetAtPath(yol) as TextureImporter;
        if (ti != null && (ti.textureType != TextureImporterType.Sprite || ti.spriteImportMode != SpriteImportMode.Single))
        {
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.SaveAndReimport();
        }
    }
}
