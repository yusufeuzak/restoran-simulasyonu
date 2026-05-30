using UnityEngine;
using UnityEditor;

public class MusteriKurulum
{
    [MenuItem("Restoran/Müşteri Sistemi Kur")]
    public static void Kur()
    {
        // Texture import tipini Sprite/Single'a zorla (Multiple olsa bile düzelt)
        string balonYolu = "Assets/Sprites/UI/siparis.png";
        TextureImporter ti = AssetImporter.GetAtPath(balonYolu) as TextureImporter;
        if (ti != null && (ti.textureType != TextureImporterType.Sprite || ti.spriteImportMode != SpriteImportMode.Single))
        {
            ti.textureType      = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.SaveAndReimport();
        }

        Sprite siparisBalonSprite = AssetDatabase.LoadAssetAtPath<Sprite>(balonYolu);
        if (siparisBalonSprite == null)
            Debug.LogWarning("siparis.png bulunamadı! Assets/Sprites/UI/ klasörüne koyuldu mu?");

        // --- MusteriYoneticisi ---
        GameObject yoneticisi = GameObject.Find("MusteriYoneticisi")
            ?? new GameObject("MusteriYoneticisi");
        MusteriYoneticisi yon = yoneticisi.GetComponent<MusteriYoneticisi>();
        if (yon == null) yon = yoneticisi.AddComponent<MusteriYoneticisi>();

        // --- 3 Slot ---
        float[] varsayilanX = { -4f, 0f, 4f };
        Transform[] slotlar = new Transform[3];

        for (int i = 0; i < 3; i++)
        {
            string isim = "MusteriSlot_" + (i + 1);
            Transform mevcutSlot = yoneticisi.transform.Find(isim);

            GameObject slotObj;
            if (mevcutSlot != null)
            {
                slotObj = mevcutSlot.gameObject;
            }
            else
            {
                slotObj = new GameObject(isim);
                slotObj.transform.SetParent(yoneticisi.transform);
                slotObj.transform.position = new Vector3(varsayilanX[i], 0f, 0f);
            }

            MusteriSlot slotScript = slotObj.GetComponent<MusteriSlot>();
            if (slotScript == null) slotScript = slotObj.AddComponent<MusteriSlot>();

            // --- Eski BalonNoktasi hiyerarşisini temizle ---
            Transform eskiBalonNoktasi = slotObj.transform.Find("BalonNoktasi");
            if (eskiBalonNoktasi != null)
                Object.DestroyImmediate(eskiBalonNoktasi.gameObject);

            // --- SiparisBaloncu (kullanıcı bunu Rect Tool ile konumlandırır/büyütür) ---
            Transform siparisBalonTr = slotObj.transform.Find("SiparisBaloncu");
            GameObject siparisBalonObj;
            if (siparisBalonTr != null)
            {
                siparisBalonObj = siparisBalonTr.gameObject;
            }
            else
            {
                siparisBalonObj = new GameObject("SiparisBaloncu");
                siparisBalonObj.transform.SetParent(slotObj.transform);
                siparisBalonObj.transform.localPosition = new Vector3(0.5f, 1.5f, 0f);
                siparisBalonObj.transform.localScale    = Vector3.one;
            }

            SpriteRenderer balonSR = siparisBalonObj.GetComponent<SpriteRenderer>();
            if (balonSR == null) balonSR = siparisBalonObj.AddComponent<SpriteRenderer>();
            balonSR.sprite       = siparisBalonSprite;
            balonSR.sortingOrder = 5;

            SiparisBalon balonScript = siparisBalonObj.GetComponent<SiparisBalon>();
            if (balonScript == null) balonScript = siparisBalonObj.AddComponent<SiparisBalon>();

            // --- 3 ikon slotu ---
            for (int j = 0; j < 3; j++)
            {
                string slotIsim = "SiparisSlot_" + j;
                Transform mevcutIkon = siparisBalonObj.transform.Find(slotIsim);
                if (mevcutIkon != null) continue;

                GameObject ikonObj = new GameObject(slotIsim);
                ikonObj.transform.SetParent(siparisBalonObj.transform);
                ikonObj.transform.localPosition = Vector3.zero;
                ikonObj.transform.localScale    = Vector3.one;
                ikonObj.AddComponent<SpriteRenderer>().sortingOrder = 6;
                ikonObj.SetActive(false);
            }

            // Editörde görünür kalır; runtime'da MusteriYoneticisi.Start() gizler

            // MusteriSlot'a balonScript referansını ata
            SerializedObject soSlot = new SerializedObject(slotScript);
            soSlot.FindProperty("siparisBalon").objectReferenceValue = balonScript;
            soSlot.ApplyModifiedProperties();
            EditorUtility.SetDirty(slotObj);

            slotlar[i] = slotObj.transform;
        }

        // Yakisikli_Test varsa kaldır
        GameObject eskiTest = GameObject.Find("Yakisikli_Test");
        if (eskiTest != null) Object.DestroyImmediate(eskiTest);

        // Slotları ve _musteriler'i ata
        SerializedObject soYon = new SerializedObject(yon);
        SerializedProperty slotProp = soYon.FindProperty("slotlar");
        slotProp.arraySize = 3;
        for (int i = 0; i < 3; i++)
            slotProp.GetArrayElementAtIndex(i).objectReferenceValue = slotlar[i];
        SerializedProperty musteriProp = soYon.FindProperty("_musteriler");
        musteriProp.arraySize = 3;
        for (int i = 0; i < 3; i++)
            musteriProp.GetArrayElementAtIndex(i).objectReferenceValue = null;
        soYon.ApplyModifiedProperties();

        EditorUtility.SetDirty(yoneticisi);
        Selection.activeGameObject = yoneticisi;

        Debug.Log("Müşteri sistemi kuruldu!\nHer slottaki BalonNoktasi objesini Scene view'da istediğin konuma taşı ve ölçekle.");
    }
}
