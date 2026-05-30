using UnityEngine;
using UnityEditor;

public class TepsiKurulum
{
    [MenuItem("Restoran/Tepsi Kur")]
    public static void Kur()
    {
        string tepsiYolu    = "Assets/Sprites/Yemekler/tepsi.png";
        string hamurYolu    = "Assets/Sprites/Yemekler/hamur.png";
        string hamurCigYolu = "Assets/Sprites/Yemekler/pide_hamur.png"; // hamur_cig yoksa pide_hamur kullanılır
        string pideCigYolu  = "Assets/Sprites/Yemekler/pide_cig.png";

        ZorlaSprite(tepsiYolu);
        ZorlaSprite(hamurYolu);
        ZorlaSprite(hamurCigYolu);
        ZorlaSprite(pideCigYolu);

        Sprite tepsiSpr    = AssetDatabase.LoadAssetAtPath<Sprite>(tepsiYolu);
        Sprite hamurSpr    = AssetDatabase.LoadAssetAtPath<Sprite>(hamurYolu);
        Sprite hamurCigSpr = AssetDatabase.LoadAssetAtPath<Sprite>(hamurCigYolu);
        Sprite pideCigSpr  = AssetDatabase.LoadAssetAtPath<Sprite>(pideCigYolu);

        // --- Tepsi ana obje ---
        GameObject tepsiObj = GameObject.Find("Tepsi") ?? new GameObject("Tepsi");

        SpriteRenderer sr = tepsiObj.GetComponent<SpriteRenderer>();
        if (sr == null) sr = tepsiObj.AddComponent<SpriteRenderer>();
        sr.sprite       = tepsiSpr;
        sr.sortingOrder = 3;

        Tepsi tepsiScript = tepsiObj.GetComponent<Tepsi>();
        if (tepsiScript == null) tepsiScript = tepsiObj.AddComponent<Tepsi>();

        // --- Hamur_1 ---
        SpriteRenderer hamur1SR = KurHamurObje(tepsiObj, "Hamur_1", hamurSpr, sortOrder: 4);

        // --- Hamur_2 ---
        SpriteRenderer hamur2SR = KurHamurObje(tepsiObj, "Hamur_2", hamurSpr, sortOrder: 4);

        // --- HamurAlani (BoxCollider2D) ---
        KurAlan(tepsiObj, "HamurAlani", TepsiAlani.AlanTipi.Hamur, tepsiScript);

        // --- KiymaAlani (BoxCollider2D) ---
        KurAlan(tepsiObj, "KiymaAlani", TepsiAlani.AlanTipi.Kiyma, tepsiScript);

        // --- MerdaneAlani (BoxCollider2D + BarArka/BarDolu) ---
        KurAlan(tepsiObj, "MerdaneAlani", TepsiAlani.AlanTipi.Merdane, tepsiScript);

        // MerdaneAlani altına progress bar oluştur
        Transform merdaneTr = tepsiObj.transform.Find("MerdaneAlani");
        Transform barArkaTr = null, barDoluTr = null;
        if (merdaneTr != null)
        {
            barArkaTr = KurBarObje(merdaneTr.gameObject, "BarArka", 6, aktif: false);
            barDoluTr = KurBarObje(merdaneTr.gameObject, "BarDolu", 7, aktif: true);

            // Şalgam bardaklarından bar spriteleri kopyala
            GameObject salgamBardak1 = GameObject.Find("SalgamBardak_1");
            if (salgamBardak1 != null)
            {
                KopyalaBarSprite(salgamBardak1, "BarArka", barArkaTr);
                KopyalaBarSprite(salgamBardak1, "BarDolu", barDoluTr);
            }
        }

        // Tepsi script alanlarını bağla
        SerializedObject soTepsi = new SerializedObject(tepsiScript);
        soTepsi.FindProperty("hamur1").objectReferenceValue           = hamur1SR;
        soTepsi.FindProperty("hamur2").objectReferenceValue           = hamur2SR;
        soTepsi.FindProperty("hamurSprite").objectReferenceValue      = hamurSpr;
        soTepsi.FindProperty("hamurCigSprite").objectReferenceValue   = hamurCigSpr;
        soTepsi.FindProperty("pideCigSprite").objectReferenceValue    = pideCigSpr;
        soTepsi.FindProperty("merdaneBarArka").objectReferenceValue   = barArkaTr;
        soTepsi.FindProperty("merdaneBarDolu").objectReferenceValue   = barDoluTr;
        soTepsi.ApplyModifiedProperties();

        EditorUtility.SetDirty(tepsiObj);
        Selection.activeGameObject = tepsiObj;
        Debug.Log("Tepsi kuruldu!\nHamur_1 ve Hamur_2 objelerini sahne üzerinde tepsinin içine konumlandır.\nHamurAlani ve KiymaAlani BoxCollider2D'lerini de ayarla.");
    }

    private static SpriteRenderer KurHamurObje(GameObject parent, string isim, Sprite sprite, int sortOrder)
    {
        Transform mevcutTr = parent.transform.Find(isim);
        GameObject obj = mevcutTr != null ? mevcutTr.gameObject : new GameObject(isim);
        obj.transform.SetParent(parent.transform);
        if (mevcutTr == null)
        {
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localScale    = Vector3.one;
        }

        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr == null) sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite       = sprite;
        sr.sortingOrder = sortOrder;
        obj.SetActive(false);

        EditorUtility.SetDirty(obj);
        return sr;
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

    private static void KurAlan(GameObject parent, string isim, TepsiAlani.AlanTipi tip, Tepsi tepsi)
    {
        Transform mevcutTr = parent.transform.Find(isim);
        GameObject alanObj = mevcutTr != null ? mevcutTr.gameObject : new GameObject(isim);
        alanObj.transform.SetParent(parent.transform);
        if (mevcutTr == null)
        {
            alanObj.transform.localPosition = Vector3.zero;
            alanObj.transform.localScale    = Vector3.one;
        }

        BoxCollider2D col = alanObj.GetComponent<BoxCollider2D>();
        if (col == null) col = alanObj.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1f, 0.5f);

        TepsiAlani alan = alanObj.GetComponent<TepsiAlani>();
        if (alan == null) alan = alanObj.AddComponent<TepsiAlani>();

        SerializedObject so = new SerializedObject(alan);
        so.FindProperty("tip").enumValueIndex         = (int)tip;
        so.FindProperty("tepsi").objectReferenceValue = tepsi;
        so.ApplyModifiedProperties();

        EditorUtility.SetDirty(alanObj);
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
