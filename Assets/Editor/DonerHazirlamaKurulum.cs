using UnityEngine;
using UnityEditor;

public class DonerHazirlamaKurulum
{
    [MenuItem("Restoran/Doner Hazirlama Kur")]
    public static void Kur()
    {
        string[] yollar = {
            "Assets/Sprites/Yemekler/tabak_bos.png",
            "Assets/Sprites/Yemekler/tabak_lavas.png",
            "Assets/Sprites/Yemekler/tabak_lavas_marul.png",
            "Assets/Sprites/Yemekler/tabak_lavas_sos.png",
            "Assets/Sprites/Yemekler/tabak_lavas_marul_sos.png",
            "Assets/Sprites/Yemekler/tabak_lavas_doner.png",
            "Assets/Sprites/Yemekler/tabak_lavas_marul_doner.png",
            "Assets/Sprites/Yemekler/tabak_lavas_doner_sos.png",
            "Assets/Sprites/Yemekler/tabak_durumpng.png",
        };
        foreach (string y in yollar) ZorlaSprite(y);

        Sprite bosTabakSpr        = AssetDatabase.LoadAssetAtPath<Sprite>(yollar[0]);
        Sprite lavasTabakSpr      = AssetDatabase.LoadAssetAtPath<Sprite>(yollar[1]);
        Sprite lavasMarulSpr      = AssetDatabase.LoadAssetAtPath<Sprite>(yollar[2]);
        Sprite lavasSosSpr        = AssetDatabase.LoadAssetAtPath<Sprite>(yollar[3]);
        Sprite lavasMarulSosSpr   = AssetDatabase.LoadAssetAtPath<Sprite>(yollar[4]);
        Sprite lavasDonerSpr      = AssetDatabase.LoadAssetAtPath<Sprite>(yollar[5]);
        Sprite lavasMarulDonerSpr = AssetDatabase.LoadAssetAtPath<Sprite>(yollar[6]);
        Sprite lavasSosDonerSpr   = AssetDatabase.LoadAssetAtPath<Sprite>(yollar[7]);
        Sprite tabakDurumSpr      = AssetDatabase.LoadAssetAtPath<Sprite>(yollar[8]);

        // --- Ana obje ---
        GameObject anaObj = GameObject.Find("DonerHazirlama") ?? new GameObject("DonerHazirlama");

        DonerHazirlama script = anaObj.GetComponent<DonerHazirlama>();
        if (script == null) script = anaObj.AddComponent<DonerHazirlama>();

        // --- 4 tabak ---
        Tabak[] tabaklar = new Tabak[4];
        for (int i = 0; i < 4; i++)
        {
            string isim = "Tabak_" + (i + 1);
            Transform mevcutTr = anaObj.transform.Find(isim);
            GameObject tabakObj = mevcutTr != null ? mevcutTr.gameObject : new GameObject(isim);
            tabakObj.transform.SetParent(anaObj.transform);
            if (mevcutTr == null)
            {
                tabakObj.transform.localPosition = new Vector3(i * 1.2f, 0f, 0f);
                tabakObj.transform.localScale    = Vector3.one;
            }

            // Varsa BoxCollider2D'yi temizle
            BoxCollider2D mevcutCol = tabakObj.GetComponent<BoxCollider2D>();
            if (mevcutCol != null) Object.DestroyImmediate(mevcutCol);

            SpriteRenderer sr = tabakObj.GetComponent<SpriteRenderer>();
            if (sr == null) sr = tabakObj.AddComponent<SpriteRenderer>();
            sr.sprite       = bosTabakSpr;
            sr.sortingOrder = 3;

            Tabak tabak = tabakObj.GetComponent<Tabak>();
            if (tabak == null) tabak = tabakObj.AddComponent<Tabak>();

            SerializedObject so = new SerializedObject(tabak);
            so.FindProperty("bosSprite").objectReferenceValue           = bosTabakSpr;
            so.FindProperty("lavasSprite").objectReferenceValue         = lavasTabakSpr;
            so.FindProperty("lavasMarulSprite").objectReferenceValue    = lavasMarulSpr;
            so.FindProperty("lavasSosSprite").objectReferenceValue      = lavasSosSpr;
            so.FindProperty("lavasMarulSosSprite").objectReferenceValue = lavasMarulSosSpr;
            so.FindProperty("lavasDonerSprite").objectReferenceValue    = lavasDonerSpr;
            so.FindProperty("lavasMarulDonerSprite").objectReferenceValue = lavasMarulDonerSpr;
            so.FindProperty("lavasSosDonerSprite").objectReferenceValue  = lavasSosDonerSpr;
            so.FindProperty("tabakDurumSprite").objectReferenceValue    = tabakDurumSpr;
            so.FindProperty("urunSprite").objectReferenceValue          = tabakDurumSpr;
            so.ApplyModifiedProperties();

            tabaklar[i] = tabak;
            EditorUtility.SetDirty(tabakObj);
        }

        // --- 3 malzeme alanı ---
        string[] malzemeIsimler = { "LavasAlani", "MarulAlani", "SosAlani" };
        DonerMalzemeAlani.Malzeme[] malzemeTipler = {
            DonerMalzemeAlani.Malzeme.Lavas,
            DonerMalzemeAlani.Malzeme.Marul,
            DonerMalzemeAlani.Malzeme.Sos
        };
        DonerMalzemeAlani[] malzemeAlanlari = new DonerMalzemeAlani[3];

        for (int i = 0; i < 3; i++)
        {
            Transform mevcutTr = anaObj.transform.Find(malzemeIsimler[i]);
            GameObject alanObj = mevcutTr != null ? mevcutTr.gameObject : new GameObject(malzemeIsimler[i]);
            alanObj.transform.SetParent(anaObj.transform);
            if (mevcutTr == null)
            {
                alanObj.transform.localPosition = new Vector3(i * 1.5f, -1.5f, 0f);
                alanObj.transform.localScale    = Vector3.one;
            }

            BoxCollider2D col = alanObj.GetComponent<BoxCollider2D>();
            if (col == null) col = alanObj.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1f, 0.5f);

            DonerMalzemeAlani alan = alanObj.GetComponent<DonerMalzemeAlani>();
            if (alan == null) alan = alanObj.AddComponent<DonerMalzemeAlani>();

            SerializedObject soAlan = new SerializedObject(alan);
            soAlan.FindProperty("malzeme").enumValueIndex         = (int)malzemeTipler[i];
            soAlan.FindProperty("donerHazirlama").objectReferenceValue = script;
            soAlan.ApplyModifiedProperties();

            malzemeAlanlari[i] = alan;
            EditorUtility.SetDirty(alanObj);
        }

        // --- Döner ekleme alanı ---
        Transform donerEkleTr = anaObj.transform.Find("DonerEkleAlani");
        GameObject donerEkleObj = donerEkleTr != null ? donerEkleTr.gameObject : new GameObject("DonerEkleAlani");
        donerEkleObj.transform.SetParent(anaObj.transform);
        if (donerEkleTr == null) { donerEkleObj.transform.localPosition = new Vector3(4.5f, -1.5f, 0f); donerEkleObj.transform.localScale = Vector3.one; }

        BoxCollider2D donerEkleCol = donerEkleObj.GetComponent<BoxCollider2D>();
        if (donerEkleCol == null) donerEkleCol = donerEkleObj.AddComponent<BoxCollider2D>();
        donerEkleCol.size = new Vector2(1f, 0.5f);

        DonerEkleAlani donerEkleScript = donerEkleObj.GetComponent<DonerEkleAlani>();
        if (donerEkleScript == null) donerEkleScript = donerEkleObj.AddComponent<DonerEkleAlani>();

        SerializedObject soDonerEkle = new SerializedObject(donerEkleScript);
        soDonerEkle.FindProperty("donerHazirlama").objectReferenceValue = script;
        // donerMakinesi sahnede başka yerde — Inspector'dan elle ata
        soDonerEkle.ApplyModifiedProperties();
        EditorUtility.SetDirty(donerEkleObj);

        // --- DonerHazirlama script alanlarını bağla ---
        SerializedObject soAna = new SerializedObject(script);
        SerializedProperty tabaklarProp = soAna.FindProperty("tabaklar");
        tabaklarProp.arraySize = 4;
        for (int i = 0; i < 4; i++)
            tabaklarProp.GetArrayElementAtIndex(i).objectReferenceValue = tabaklar[i];
        SerializedProperty alanlarProp = soAna.FindProperty("malzemeAlanlari");
        alanlarProp.arraySize = 3;
        for (int i = 0; i < 3; i++)
            alanlarProp.GetArrayElementAtIndex(i).objectReferenceValue = malzemeAlanlari[i];
        soAna.ApplyModifiedProperties();

        EditorUtility.SetDirty(anaObj);
        Selection.activeGameObject = anaObj;
        Debug.Log("DonerHazirlama kuruldu!\nTabak_1-4 konumlarını sahne üzerinde ayarla.\nHer tabağın Inspector'ında adimSpriteler dizisine ara sprite'ları ekle.");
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
