using UnityEngine;
using UnityEditor;

public class OcakCogalt
{
    [MenuItem("Restoran/Ocakları Çoğalt (4 Ocak)")]
    public static void Cogalt()
    {
        // Şablon olarak mevcut IzgaraFirin'i bul
        GameObject sablon = GameObject.Find("IzgaraFirin");
        if (sablon == null)
        {
            Debug.LogError("IzgaraFirin bulunamadı! Önce 'Izgara Fırın Kur' çalıştır.");
            return;
        }

        // Grup parent'ı oluştur veya bul
        GameObject grup = GameObject.Find("IzgaraFirinGrubu");
        if (grup == null) grup = new GameObject("IzgaraFirinGrubu");

        // Mevcut IzgaraFirin'i grup altına al ve Ocak_1 olarak yeniden adlandır
        if (sablon.transform.parent != grup.transform)
        {
            Undo.SetTransformParent(sablon.transform, grup.transform, "Ocak_1 grupla");
            sablon.name = "Ocak_1";
        }

        // IzgaraFirin scriptinden kaynak verileri oku
        IzgaraFirin kaynakScript = sablon.GetComponent<IzgaraFirin>();

        // 3 yeni ocak oluştur
        for (int i = 2; i <= 4; i++)
        {
            string isim = "Ocak_" + i;
            Transform mevcutTr = grup.transform.Find(isim);
            if (mevcutTr != null)
            {
                Debug.Log($"{isim} zaten mevcut, atlandı.");
                continue;
            }

            GameObject ocak = OlusturOcak(isim, grup.transform, kaynakScript);
            // Sablon'un hemen yanına yerleştir (kullanıcı sonra taşır)
            ocak.transform.position = sablon.transform.position + new Vector3(i * 0.1f, 0f, 0f);

            EditorUtility.SetDirty(ocak);
            Debug.Log($"{isim} oluşturuldu.");
        }

        EditorUtility.SetDirty(grup);
        Selection.activeGameObject = grup;
        Debug.Log("4 ocak hazır. Ocak_2/3/4'ü sahne üzerinde konumlandır.");
    }

    private static GameObject OlusturOcak(string isim, Transform parent, IzgaraFirin sablon)
    {
        GameObject ocak = new GameObject(isim);
        ocak.transform.SetParent(parent);
        ocak.transform.localScale = Vector3.one;

        // BoxCollider2D — şablondan kopyala
        BoxCollider2D sablonCol = sablon != null ? sablon.GetComponent<BoxCollider2D>() : null;
        BoxCollider2D col = ocak.AddComponent<BoxCollider2D>();
        if (sablonCol != null) { col.size = sablonCol.size; col.offset = sablonCol.offset; }

        // IzgaraFirin script
        IzgaraFirin script = ocak.AddComponent<IzgaraFirin>();

        // YiyecekGorsel
        GameObject yiyecekObj = new GameObject("YiyecekGorsel");
        yiyecekObj.transform.SetParent(ocak.transform);
        yiyecekObj.transform.localPosition = sablon != null && sablon.yiyecekRenderer != null
            ? sablon.yiyecekRenderer.transform.localPosition : Vector3.zero;
        yiyecekObj.transform.localScale = Vector3.one;
        SpriteRenderer yiyecekSR = yiyecekObj.AddComponent<SpriteRenderer>();

        // BarArka
        GameObject barArkaObj = new GameObject("BarArka");
        barArkaObj.transform.SetParent(ocak.transform);
        SpriteRenderer barArkaSR = barArkaObj.AddComponent<SpriteRenderer>();

        // BarDolu
        GameObject barDoluObj = new GameObject("BarDolu");
        barDoluObj.transform.SetParent(ocak.transform);
        SpriteRenderer barDoluSR = barDoluObj.AddComponent<SpriteRenderer>();

        // Şablondan transform ve sprite değerlerini kopyala
        if (sablon != null)
        {
            KopyalaBar(sablon.barArka, barArkaObj.transform, barArkaSR);
            KopyalaBar(sablon.barDolu, barDoluObj.transform, barDoluSR);

            if (sablon.yiyecekRenderer != null)
            {
                yiyecekSR.sprite       = sablon.yiyecekRenderer.sprite;
                yiyecekSR.sortingOrder = sablon.yiyecekRenderer.sortingOrder;
            }
        }

        barArkaObj.SetActive(false);

        // Script alanlarını ata
        SerializedObject so = new SerializedObject(script);
        so.FindProperty("sisCigSprite").objectReferenceValue    = sablon != null ? sablon.sisCigSprite    : null;
        so.FindProperty("sisPismisSprite").objectReferenceValue = sablon != null ? sablon.sisPismisSprite : null;
        so.FindProperty("urunSprite").objectReferenceValue      = sablon != null ? sablon.urunSprite      : null;
        so.FindProperty("yiyecekRenderer").objectReferenceValue = yiyecekSR;
        so.FindProperty("barArka").objectReferenceValue         = barArkaObj.transform;
        so.FindProperty("barDolu").objectReferenceValue         = barDoluObj.transform;
        so.FindProperty("pisirmeSuresi").floatValue             = sablon != null ? sablon.pisirmeSuresi : 3f;
        so.ApplyModifiedProperties();

        return ocak;
    }

    private static void KopyalaBar(Transform kaynak, Transform hedef, SpriteRenderer hedefSR)
    {
        if (kaynak == null) return;
        hedef.localPosition = kaynak.localPosition;
        hedef.localRotation = kaynak.localRotation;
        hedef.localScale    = kaynak.localScale;

        SpriteRenderer kaynakSR = kaynak.GetComponent<SpriteRenderer>();
        if (kaynakSR != null && hedefSR != null)
        {
            hedefSR.sprite       = kaynakSR.sprite;
            hedefSR.color        = kaynakSR.color;
            hedefSR.sortingOrder = kaynakSR.sortingOrder;
        }

        EditorUtility.SetDirty(hedef.gameObject);
    }
}
