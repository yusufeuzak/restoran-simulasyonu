using UnityEngine;
using UnityEditor;

public class SalgamKurulum
{
    [MenuItem("Restoran/Şalgam Makinesi Kur")]
    public static void Kur()
    {
        Sprite bosBardak = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Icecekler/bos bardak.png");
        Sprite salgam    = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Icecekler/salgam.png");

        if (bosBardak == null || salgam == null)
        {
            Debug.LogError("İçecek sprite'ları bulunamadı!");
            return;
        }

        bool istasyonYeni = GameObject.Find("SalgamIstasyonu") == null;
        GameObject istasyon = GameObject.Find("SalgamIstasyonu") ?? new GameObject("SalgamIstasyonu");

        SalgamMakinesi makineScript = istasyon.GetComponent<SalgamMakinesi>()
            ?? istasyon.AddComponent<SalgamMakinesi>();

        BoxCollider2D makineCol = istasyon.GetComponent<BoxCollider2D>()
            ?? istasyon.AddComponent<BoxCollider2D>();
        if (istasyonYeni)
        {
            makineCol.offset = new Vector2(-6.2f, -0.5f);
            makineCol.size   = new Vector2(2.2f, 2.8f);
        }

        Transform eskiTiklama = istasyon.transform.Find("SalgamMakineTiklama");
        if (eskiTiklama != null) Object.DestroyImmediate(eskiTiklama.gameObject);

        float[] xPoz = { -6.8f, -6.2f, -5.6f };
        float   yPoz = -1.2f;
        IcecekYuvasi[] bardaklar = new IcecekYuvasi[3];

        for (int i = 0; i < 3; i++)
        {
            string    isim    = "SalgamBardak_" + (i + 1);
            Transform mevcutT = istasyon.transform.Find(isim);
            GameObject bardak;

            if (mevcutT != null)
            {
                bardak = mevcutT.gameObject;
            }
            else
            {
                bardak = new GameObject(isim);
                bardak.transform.SetParent(istasyon.transform);
                bardak.transform.position   = new Vector3(xPoz[i], yPoz, 0f);
                bardak.transform.localScale = new Vector3(0.35f, 0.35f, 1f);

                SpriteRenderer sr = bardak.AddComponent<SpriteRenderer>();
                sr.sprite       = bosBardak;
                sr.sortingOrder = 3;

                BoxCollider2D col = bardak.AddComponent<BoxCollider2D>();
                col.size = new Vector2(1.2f, 2f);
            }

            // ProgressCanvas varsa temizle (eski UI sistemi kalıntısı)
            Transform eskiCanvas = bardak.transform.Find("ProgressCanvas");
            if (eskiCanvas != null) Object.DestroyImmediate(eskiCanvas.gameObject);

            // BarArka ve BarDolu oluştur (yoksa)
            GameObject barArka = bardak.transform.Find("BarArka")?.gameObject
                ?? OlusturBarObj("BarArka", bardak.transform, new Color(0.1f, 0.1f, 0.1f, 0.85f), 4);
            if (bardak.transform.Find("BarArka") == null)
            {
                barArka.transform.localPosition = new Vector3(0f, -1.8f, -0.1f);
                barArka.transform.localScale    = new Vector3(2.0f, 0.3f, 1f);
            }

            GameObject barDolu = bardak.transform.Find("BarDolu")?.gameObject
                ?? OlusturBarObj("BarDolu", bardak.transform, new Color(0.15f, 0.85f, 0.2f, 1f), 5);
            if (bardak.transform.Find("BarDolu") == null)
            {
                barDolu.transform.localPosition = new Vector3(-1.0f, -1.8f, -0.2f);
                barDolu.transform.localScale    = new Vector3(2.0f, 0.3f, 1f);
            }

            IcecekYuvasi yuva = bardak.GetComponent<IcecekYuvasi>()
                ?? bardak.AddComponent<IcecekYuvasi>();

            SerializedObject soYuva = new SerializedObject(yuva);
            soYuva.FindProperty("bosBardakSprite").objectReferenceValue  = bosBardak;
            soYuva.FindProperty("doluBardakSprite").objectReferenceValue = salgam;
            soYuva.FindProperty("barArka").objectReferenceValue          = barArka.transform;
            soYuva.FindProperty("barDolu").objectReferenceValue          = barDolu.transform;
            soYuva.ApplyModifiedProperties();

            bardaklar[i] = yuva;
        }

        SerializedObject soM = new SerializedObject(makineScript);
        SerializedProperty prop = soM.FindProperty("bardaklar");
        prop.arraySize = 3;
        for (int i = 0; i < 3; i++)
            prop.GetArrayElementAtIndex(i).objectReferenceValue = bardaklar[i];
        soM.ApplyModifiedProperties();

        Debug.Log("Kuruldu! Hierarchy: SalgamIstasyonu > SalgamBardak_1 > BarArka / BarDolu");
        EditorUtility.SetDirty(istasyon);
    }

    private static GameObject OlusturBarObj(string isim, Transform parent, Color renk, int sortOrder)
    {
        GameObject obj = new GameObject(isim);
        obj.transform.SetParent(parent);

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.color        = renk;
        sr.sortingOrder = sortOrder;

        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        sr.sprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0f, 0.5f), 1f);

        return obj;
    }
}
