using UnityEngine;
using UnityEditor;

public class FirinKurulum
{
    [MenuItem("Restoran/Firin Kur")]
    public static void Kur()
    {
        string kurekYolu      = "Assets/Sprites/Yemekler/kurek.png";
        string pidePismisYolu = "Assets/Sprites/Yemekler/pide_pismis.png";

        ZorlaSprite(kurekYolu);
        ZorlaSprite(pidePismisYolu);

        Sprite kurekSpr      = AssetDatabase.LoadAssetAtPath<Sprite>(kurekYolu);
        Sprite pidePismisSpr = AssetDatabase.LoadAssetAtPath<Sprite>(pidePismisYolu);

        // --- Firin ana obje ---
        GameObject firinObj = GameObject.Find("Firin") ?? new GameObject("Firin");

        Firin firinScript = firinObj.GetComponent<Firin>();
        if (firinScript == null) firinScript = firinObj.AddComponent<Firin>();

        // --- KurekAlani ---
        GameObject kurekAlaniObj = BulVeyaOlustur(firinObj, "KurekAlani");

        SpriteRenderer kurekSR = kurekAlaniObj.GetComponent<SpriteRenderer>();
        if (kurekSR == null) kurekSR = kurekAlaniObj.AddComponent<SpriteRenderer>();
        kurekSR.sprite       = kurekSpr;
        kurekSR.sortingOrder = 3;

        BoxCollider2D kurekCol = kurekAlaniObj.GetComponent<BoxCollider2D>();
        if (kurekCol == null) kurekCol = kurekAlaniObj.AddComponent<BoxCollider2D>();
        kurekCol.size = new Vector2(1f, 0.5f);

        // PidePismisGorsel (kürek üstünde pişmiş pide)
        GameObject pidePismisObj = BulVeyaOlustur(kurekAlaniObj, "PidePismisGorsel");
        SpriteRenderer pidePismisSR = pidePismisObj.GetComponent<SpriteRenderer>();
        if (pidePismisSR == null) pidePismisSR = pidePismisObj.AddComponent<SpriteRenderer>();
        pidePismisSR.sprite       = pidePismisSpr;
        pidePismisSR.sortingOrder = 4;
        pidePismisObj.SetActive(false);
        EditorUtility.SetDirty(pidePismisObj);

        // --- FirinAlani (fırının içi) ---
        GameObject firinAlaniObj = BulVeyaOlustur(firinObj, "FirinAlani");

        BoxCollider2D firinCol = firinAlaniObj.GetComponent<BoxCollider2D>();
        if (firinCol == null) firinCol = firinAlaniObj.AddComponent<BoxCollider2D>();
        firinCol.size = new Vector2(1f, 0.5f);

        FirinAlani firinAlaniScript = firinAlaniObj.GetComponent<FirinAlani>();
        if (firinAlaniScript == null) firinAlaniScript = firinAlaniObj.AddComponent<FirinAlani>();

        // BarArka ve BarDolu FirinAlani altına
        Transform barArkaTr = KurBarObje(firinAlaniObj, "BarArka", 6, aktif: false);
        Transform barDoluTr = KurBarObje(firinAlaniObj, "BarDolu", 7, aktif: true);

        // SalgamBardak_1'den bar sprite'larını kopyala
        GameObject salgamBardak1 = GameObject.Find("SalgamBardak_1");
        if (salgamBardak1 != null)
        {
            KopyalaBarSprite(salgamBardak1, "BarArka", barArkaTr);
            KopyalaBarSprite(salgamBardak1, "BarDolu", barDoluTr);
        }

        // --- Firin script alanlarını bağla ---
        SerializedObject soFirin = new SerializedObject(firinScript);
        soFirin.FindProperty("pidePismisRenderer").objectReferenceValue = pidePismisSR;
        soFirin.FindProperty("pidePismisSprite").objectReferenceValue   = pidePismisSpr;
        soFirin.FindProperty("urunSprite").objectReferenceValue         = pidePismisSpr;
        soFirin.FindProperty("barArka").objectReferenceValue            = barArkaTr;
        soFirin.FindProperty("barDolu").objectReferenceValue            = barDoluTr;
        soFirin.ApplyModifiedProperties();

        // --- FirinAlani script alanlarını bağla ---
        SerializedObject soAlan = new SerializedObject(firinAlaniScript);
        soAlan.FindProperty("firin").objectReferenceValue = firinScript;
        soAlan.ApplyModifiedProperties();

        EditorUtility.SetDirty(firinObj);
        Selection.activeGameObject = firinObj;
        Debug.Log("Firin kuruldu!\nKurekAlani ve FirinAlani konumlarını sahne üzerinde ayarla.\nPidePismisGorsel'i küreğin üstüne yerleştir.");
    }

    private static GameObject BulVeyaOlustur(GameObject parent, string isim)
    {
        Transform mevcutTr = parent.transform.Find(isim);
        GameObject obj = mevcutTr != null ? mevcutTr.gameObject : new GameObject(isim);
        obj.transform.SetParent(parent.transform);
        if (mevcutTr == null)
        {
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localScale    = Vector3.one;
        }
        EditorUtility.SetDirty(obj);
        return obj;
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
