using UnityEngine;
using UnityEditor;

public class SiparisZamanBariKurulum
{
    [MenuItem("Restoran/Siparis Zaman Bari Kur")]
    public static void Kur()
    {
        SiparisBalon[] balonlar = Object.FindObjectsByType<SiparisBalon>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (balonlar.Length == 0) { Debug.LogWarning("Sahnede SiparisBalon bulunamadı!"); return; }

        Sprite barSprite = GetOrCreateBarSprite();

        foreach (SiparisBalon balon in balonlar)
        {
            Transform slotParent = balon.transform.parent ?? balon.transform;

            Transform arkaT    = slotParent.Find("BarArka");
            GameObject arkaObj = arkaT != null ? arkaT.gameObject
                : OlusturBar("BarArka", slotParent, new Color(0.1f, 0.1f, 0.1f, 0.85f), 4, barSprite);
            if (arkaT == null)
            {
                arkaObj.transform.localPosition = new Vector3(0f, 1.2f, 0f);
                arkaObj.transform.localScale    = new Vector3(0.7f, 0.08f, 1f);
                arkaObj.SetActive(false);
            }
            else if (arkaT.GetComponent<SpriteRenderer>() is SpriteRenderer arkaSR && arkaSR.sprite == null)
            {
                arkaSR.sprite = barSprite;
            }

            Transform doluT    = slotParent.Find("BarDolu");
            GameObject doluObj = doluT != null ? doluT.gameObject
                : OlusturBar("BarDolu", slotParent, new Color(0.2f, 0.85f, 0.2f, 1f), 5, barSprite);
            if (doluT == null)
            {
                doluObj.transform.localPosition = new Vector3(0f, 1.2f, -0.1f);
                doluObj.transform.localScale    = new Vector3(0.7f, 0.08f, 1f);
                doluObj.SetActive(false);
            }
            else if (doluT.GetComponent<SpriteRenderer>() is SpriteRenderer doluSR && doluSR.sprite == null)
            {
                doluSR.sprite = barSprite;
            }

            SerializedObject so = new SerializedObject(balon);
            so.FindProperty("barArka").objectReferenceValue = arkaObj.transform;
            so.FindProperty("barDolu").objectReferenceValue = doluObj.transform;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(balon.gameObject);
            EditorUtility.SetDirty(slotParent.gameObject);
        }

        Debug.Log($"Zaman barı {balonlar.Length} SiparisBalon'a bağlandı.");
    }

    [MenuItem("Restoran/Bar Onizleme Ac")]
    public static void BarOnizlemeAc()
    {
        Sprite barSprite = GetOrCreateBarSprite();
        Transform[] tumlar = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int sayac = 0;
        foreach (Transform t in tumlar)
        {
            if (t.name != "BarDolu" && t.name != "BarArka") continue;
            SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
            if (sr == null) sr = t.gameObject.AddComponent<SpriteRenderer>();
            if (sr.sprite == null) sr.sprite = barSprite;
            sr.color        = t.name == "BarDolu" ? new Color(0.2f, 0.85f, 0.2f, 1f) : new Color(0.1f, 0.1f, 0.1f, 0.85f);
            sr.sortingOrder = t.name == "BarDolu" ? 5 : 4;
            t.gameObject.SetActive(true);
            EditorUtility.SetDirty(t.gameObject);
            sayac++;
        }
        Debug.Log($"{sayac} bar konumlandırma için gösterildi.");
    }

    [MenuItem("Restoran/Siparis Barlari Gizle")]
    public static void BarlariGizle()
    {
        SiparisBalon[] balonlar = Object.FindObjectsByType<SiparisBalon>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int sayac = 0;
        foreach (SiparisBalon balon in balonlar)
        {
            if (balon.barArka != null) { balon.barArka.gameObject.SetActive(false); EditorUtility.SetDirty(balon.barArka.gameObject); sayac++; }
            if (balon.barDolu != null) { balon.barDolu.gameObject.SetActive(false); EditorUtility.SetDirty(balon.barDolu.gameObject); sayac++; }
        }
        Debug.Log($"{sayac} sipariş balonu barı gizlendi (makine barları etkilenmedi).");
    }

    [MenuItem("Restoran/Siparis Balon Barlari Kaldir")]
    public static void BalonBarlariKaldir()
    {
        SiparisBalon[] balonlar = Object.FindObjectsByType<SiparisBalon>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int silinen = 0;
        foreach (SiparisBalon balon in balonlar)
        {
            foreach (string isim in new[] { "BarArka", "BarDolu" })
            {
                Transform t = balon.transform.Find(isim);
                if (t != null) { Object.DestroyImmediate(t.gameObject); silinen++; }
            }
        }
        Debug.Log($"{silinen} eski bar nesnesi silindi.");
    }

    private static GameObject OlusturBar(string isim, Transform parent, Color renk, int sortOrder, Sprite sprite)
    {
        GameObject obj = new GameObject(isim);
        obj.transform.SetParent(parent);

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.color        = renk;
        sr.sortingOrder = sortOrder;
        sr.sprite       = sprite;

        return obj;
    }

    private static Sprite GetOrCreateBarSprite()
    {
        const string path = "Assets/BarSprite_White.png";
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (existing != null) return existing;

        Texture2D tex = new Texture2D(4, 4);
        Color[] cols = new Color[16];
        for (int i = 0; i < 16; i++) cols[i] = Color.white;
        tex.SetPixels(cols);
        tex.Apply();
        System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);

        TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti != null)
        {
            ti.textureType        = TextureImporterType.Sprite;
            ti.spritePixelsPerUnit = 1f;
            ti.spritePivot        = new Vector2(0f, 0.5f);
            ti.mipmapEnabled      = false;
            ti.filterMode         = FilterMode.Point;
            ti.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
