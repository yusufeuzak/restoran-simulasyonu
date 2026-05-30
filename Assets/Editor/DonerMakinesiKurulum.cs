using UnityEngine;
using UnityEditor;

public class DonerMakinesiKurulum
{
    [MenuItem("Restoran/Doner Makinesi Kur")]
    public static void Kur()
    {
        string bosYolu  = "Assets/Sprites/Yemekler/doner_bos.png";
        string doluYolu = "Assets/Sprites/Yemekler/doner_dolu.png";
        ZorlaSprite(bosYolu);
        ZorlaSprite(doluYolu);
        Sprite bosSpr  = AssetDatabase.LoadAssetAtPath<Sprite>(bosYolu);
        Sprite doluSpr = AssetDatabase.LoadAssetAtPath<Sprite>(doluYolu);

        // --- Ana obje ---
        GameObject anaObj = GameObject.Find("DonerMakinesi") ?? new GameObject("DonerMakinesi");

        DonerMakinesi script = anaObj.GetComponent<DonerMakinesi>();
        if (script == null) script = anaObj.AddComponent<DonerMakinesi>();

        // --- Döner görseli ---
        Transform donerTr = anaObj.transform.Find("DonerGorsel");
        GameObject donerObj = donerTr != null ? donerTr.gameObject : new GameObject("DonerGorsel");
        donerObj.transform.SetParent(anaObj.transform);
        if (donerTr == null) { donerObj.transform.localPosition = Vector3.zero; donerObj.transform.localScale = Vector3.one; }

        SpriteRenderer sr = donerObj.GetComponent<SpriteRenderer>();
        if (sr == null) sr = donerObj.AddComponent<SpriteRenderer>();
        sr.sprite       = bosSpr;
        sr.sortingOrder = 3;
        EditorUtility.SetDirty(donerObj);

        // --- Kesme alanı ---
        Transform kesTr = anaObj.transform.Find("KesmeAlani");
        GameObject kesObj = kesTr != null ? kesTr.gameObject : new GameObject("KesmeAlani");
        kesObj.transform.SetParent(anaObj.transform);
        if (kesTr == null) { kesObj.transform.localPosition = Vector3.zero; kesObj.transform.localScale = Vector3.one; }

        BoxCollider2D col = kesObj.GetComponent<BoxCollider2D>();
        if (col == null) col = kesObj.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1f, 0.5f);

        DonerKesmeAlani kesmeAlani = kesObj.GetComponent<DonerKesmeAlani>();
        if (kesmeAlani == null) kesmeAlani = kesObj.AddComponent<DonerKesmeAlani>();

        // --- Progress bar ---
        Transform barArkaTr = KurBarObje(kesObj, "BarArka", 6, aktif: false);
        Transform barDoluTr = KurBarObje(kesObj, "BarDolu", 7, aktif: true);

        GameObject salgamBardak1 = GameObject.Find("SalgamBardak_1");
        if (salgamBardak1 != null)
        {
            KopyalaBarSprite(salgamBardak1, "BarArka", barArkaTr);
            KopyalaBarSprite(salgamBardak1, "BarDolu", barDoluTr);
        }

        // --- Alan bağlantıları ---
        SerializedObject soScript = new SerializedObject(script);
        soScript.FindProperty("donerRenderer").objectReferenceValue   = sr;
        soScript.FindProperty("donerBosSprite").objectReferenceValue  = bosSpr;
        soScript.FindProperty("donerDoluSprite").objectReferenceValue = doluSpr;
        soScript.FindProperty("barArka").objectReferenceValue         = barArkaTr;
        soScript.FindProperty("barDolu").objectReferenceValue         = barDoluTr;
        soScript.ApplyModifiedProperties();

        SerializedObject soKes = new SerializedObject(kesmeAlani);
        soKes.FindProperty("donerMakinesi").objectReferenceValue = script;
        soKes.ApplyModifiedProperties();

        EditorUtility.SetDirty(kesObj);
        EditorUtility.SetDirty(anaObj);
        Selection.activeGameObject = anaObj;
        Debug.Log("DonerMakinesi kuruldu!\nDonerGorsel ve KesmeAlani konumlarını sahne üzerinde ayarla.");
    }

    private static Transform KurBarObje(GameObject parent, string isim, int sortOrder, bool aktif)
    {
        Transform mevcutTr = parent.transform.Find(isim);
        GameObject obj = mevcutTr != null ? mevcutTr.gameObject : new GameObject(isim);
        obj.transform.SetParent(parent.transform);
        if (mevcutTr == null) { obj.transform.localPosition = Vector3.zero; obj.transform.localScale = Vector3.one; }
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr == null) sr = obj.AddComponent<SpriteRenderer>();
        sr.sortingOrder = sortOrder;
        obj.SetActive(aktif);
        EditorUtility.SetDirty(obj);
        return obj.transform;
    }

    private static void KopyalaBarSprite(GameObject kaynak, string childIsim, Transform hedef)
    {
        if (hedef == null) return;
        SpriteRenderer kaynakSR = kaynak.transform.Find(childIsim)?.GetComponent<SpriteRenderer>();
        SpriteRenderer hedefSR  = hedef.GetComponent<SpriteRenderer>();
        if (kaynakSR != null && hedefSR != null)
        {
            hedefSR.sprite = kaynakSR.sprite;
            hedefSR.color  = kaynakSR.color;
            EditorUtility.SetDirty(hedef.gameObject);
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
