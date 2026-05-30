using UnityEngine;
using UnityEditor;

public class AyranBarKopyala
{
    [MenuItem("Restoran/Ayran Barlarını Kopyala (Şalgamdan)")]
    public static void Kopyala()
    {
        GameObject salgamBardak1 = GameObject.Find("SalgamBardak_1");
        if (salgamBardak1 == null) { Debug.LogError("SalgamBardak_1 bulunamadı!"); return; }

        Transform barArkaTrKaynak = salgamBardak1.transform.Find("BarArka");
        Transform barDoluTrKaynak = salgamBardak1.transform.Find("BarDolu");

        if (barArkaTrKaynak == null || barDoluTrKaynak == null)
        {
            Debug.LogError("SalgamBardak_1 içinde BarArka veya BarDolu bulunamadı!");
            return;
        }

        SpriteRenderer barArkaSRKaynak = barArkaTrKaynak.GetComponent<SpriteRenderer>();
        SpriteRenderer barDoluSRKaynak = barDoluTrKaynak.GetComponent<SpriteRenderer>();

        for (int i = 1; i <= 3; i++)
        {
            GameObject ayranBardak = GameObject.Find("AyranBardak_" + i);
            if (ayranBardak == null) { Debug.LogWarning($"AyranBardak_{i} bulunamadı, atlandı."); continue; }

            KopyalaBar(barArkaTrKaynak, barArkaSRKaynak, ayranBardak.transform.Find("BarArka"));
            KopyalaBar(barDoluTrKaynak, barDoluSRKaynak, ayranBardak.transform.Find("BarDolu"));

            // dolumSuresi senkronize et
            IcecekYuvasi kaynakYuva = salgamBardak1.GetComponent<IcecekYuvasi>();
            IcecekYuvasi hedefYuva  = ayranBardak.GetComponent<IcecekYuvasi>();
            if (kaynakYuva != null && hedefYuva != null)
            {
                SerializedObject so = new SerializedObject(hedefYuva);
                so.FindProperty("dolumSuresi").floatValue =
                    new SerializedObject(kaynakYuva).FindProperty("dolumSuresi").floatValue;
                so.ApplyModifiedProperties();
            }

            EditorUtility.SetDirty(ayranBardak);
            Debug.Log($"AyranBardak_{i} kopyalandı.");
        }

        Debug.Log("Tamamlandı!");
    }

    private static void KopyalaBar(Transform kaynak, SpriteRenderer kaynakSR, Transform hedef)
    {
        if (hedef == null || kaynak == null) return;

        // Transform
        hedef.localPosition = kaynak.localPosition;
        hedef.localRotation = kaynak.localRotation;
        hedef.localScale    = kaynak.localScale;

        // SpriteRenderer
        SpriteRenderer hedefSR = hedef.GetComponent<SpriteRenderer>();
        if (hedefSR != null && kaynakSR != null)
        {
            hedefSR.sprite       = kaynakSR.sprite;
            hedefSR.color        = kaynakSR.color;
            hedefSR.sortingOrder = kaynakSR.sortingOrder;
        }

        EditorUtility.SetDirty(hedef.gameObject);
    }
}
