using UnityEngine;
using UnityEditor;

public class IzgaraFirinKurulum
{
    [MenuItem("Restoran/Izgara Fırın Kur")]
    public static void Kur()
    {
        string sisCigYolu    = "Assets/Sprites/Yemekler/sis_cig.png";
        string sisPismisYolu = "Assets/Sprites/Yemekler/sis_pismis.png";

        ZorlaSprite(sisCigYolu);
        ZorlaSprite(sisPismisYolu);

        Sprite sisCig    = AssetDatabase.LoadAssetAtPath<Sprite>(sisCigYolu);
        Sprite sisPismis = AssetDatabase.LoadAssetAtPath<Sprite>(sisPismisYolu);

        // --- IzgaraFirin parent ---
        GameObject firin = GameObject.Find("IzgaraFirin");
        if (firin == null) firin = new GameObject("IzgaraFirin");

        // BoxCollider2D
        BoxCollider2D col = firin.GetComponent<BoxCollider2D>();
        if (col == null) col = firin.AddComponent<BoxCollider2D>();
        col.size = new Vector2(2f, 1.5f);

        // IzgaraFirin script
        IzgaraFirin script = firin.GetComponent<IzgaraFirin>();
        if (script == null) script = firin.AddComponent<IzgaraFirin>();

        // --- YiyecekGorsel ---
        Transform yiyecekTr = firin.transform.Find("YiyecekGorsel");
        GameObject yiyecekObj = yiyecekTr != null
            ? yiyecekTr.gameObject
            : new GameObject("YiyecekGorsel");
        yiyecekObj.transform.SetParent(firin.transform);
        if (yiyecekTr == null) yiyecekObj.transform.localPosition = Vector3.zero;

        SpriteRenderer yiyecekSR = yiyecekObj.GetComponent<SpriteRenderer>();
        if (yiyecekSR == null) yiyecekSR = yiyecekObj.AddComponent<SpriteRenderer>();
        yiyecekSR.sprite = sisCig;
        yiyecekSR.sortingOrder = 4;

        // --- BarArka ---
        Transform barArkaTr = firin.transform.Find("BarArka");
        GameObject barArkaObj = barArkaTr != null
            ? barArkaTr.gameObject
            : new GameObject("BarArka");
        barArkaObj.transform.SetParent(firin.transform);
        if (barArkaTr == null)
        {
            barArkaObj.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            barArkaObj.transform.localScale = Vector3.one;
        }
        SpriteRenderer barArkaSR = barArkaObj.GetComponent<SpriteRenderer>();
        if (barArkaSR == null) barArkaSR = barArkaObj.AddComponent<SpriteRenderer>();
        barArkaSR.sortingOrder = 5;
        barArkaObj.SetActive(false);

        // --- BarDolu ---
        Transform barDoluTr = firin.transform.Find("BarDolu");
        GameObject barDoluObj = barDoluTr != null
            ? barDoluTr.gameObject
            : new GameObject("BarDolu");
        barDoluObj.transform.SetParent(firin.transform);
        if (barDoluTr == null)
        {
            barDoluObj.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            barDoluObj.transform.localScale = Vector3.one;
        }
        SpriteRenderer barDoluSR = barDoluObj.GetComponent<SpriteRenderer>();
        if (barDoluSR == null) barDoluSR = barDoluObj.AddComponent<SpriteRenderer>();
        barDoluSR.sortingOrder = 6;

        // Şalgam bardaklarından bar spritelarını kopyala
        GameObject salgamBardak1 = GameObject.Find("SalgamBardak_1");
        if (salgamBardak1 != null)
        {
            SpriteRenderer kaynakArka = salgamBardak1.transform.Find("BarArka")?.GetComponent<SpriteRenderer>();
            SpriteRenderer kaynakDolu = salgamBardak1.transform.Find("BarDolu")?.GetComponent<SpriteRenderer>();
            if (kaynakArka != null) { barArkaSR.sprite = kaynakArka.sprite; barArkaSR.color = kaynakArka.color; }
            if (kaynakDolu != null) { barDoluSR.sprite = kaynakDolu.sprite; barDoluSR.color = kaynakDolu.color; }
        }
        else
        {
            Debug.LogWarning("SalgamBardak_1 bulunamadı — BarArka/BarDolu spritelarını inspector'dan elle ata.");
        }

        // Script alanlarını ata
        SerializedObject so = new SerializedObject(script);
        so.FindProperty("sisCigSprite").objectReferenceValue    = sisCig;
        so.FindProperty("sisPismisSprite").objectReferenceValue = sisPismis;
        so.FindProperty("urunSprite").objectReferenceValue      = sisPismis;
        so.FindProperty("yiyecekRenderer").objectReferenceValue = yiyecekSR;
        so.FindProperty("barArka").objectReferenceValue         = barArkaObj.transform;
        so.FindProperty("barDolu").objectReferenceValue         = barDoluObj.transform;
        so.FindProperty("pisirmeSuresi").floatValue             = 3f;
        so.ApplyModifiedProperties();

        EditorUtility.SetDirty(firin);
        Selection.activeGameObject = firin;
        Debug.Log("IzgaraFirin kuruldu! Fırını sahne üzerinde sağ alta konumlandır, BoxCollider2D boyutunu ayarla.");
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
