using UnityEngine;
using UnityEditor;

public class AyranColliderKur
{
    [MenuItem("Restoran/Ayran Collider ve Dolum Kur")]
    public static void Kur()
    {
        // AyranIstasyonu
        GameObject istasyon = GameObject.Find("AyranIstasyonu");
        if (istasyon == null) { Debug.LogError("AyranIstasyonu bulunamadı! Önce 'Ayran Makinesi Kur' çalıştır."); return; }

        // Şalgam istasyonunun collider boyutunu kopyala
        GameObject salgamIstasyon = GameObject.Find("SalgamIstasyonu");
        BoxCollider2D kaynakCol = salgamIstasyon != null ? salgamIstasyon.GetComponent<BoxCollider2D>() : null;

        BoxCollider2D col = istasyon.GetComponent<BoxCollider2D>();
        if (col == null) col = istasyon.AddComponent<BoxCollider2D>();

        if (kaynakCol != null)
        {
            col.size   = kaynakCol.size;
            col.offset = kaynakCol.offset;
            Debug.Log($"Collider boyutu şalgamdan kopyalandı: size={col.size}, offset={col.offset}");
        }
        else
        {
            col.size   = new Vector2(3f, 2f);
            col.offset = Vector2.zero;
            Debug.Log("SalgamIstasyonu collider'ı bulunamadı, varsayılan boyut atandı (3x2). Inspector'dan ayarla.");
        }

        // AyranBardak IcecekYuvasi dolum süresini 1.5s yap
        for (int i = 1; i <= 3; i++)
        {
            GameObject bardak = GameObject.Find("AyranBardak_" + i);
            if (bardak == null) continue;

            IcecekYuvasi yuva = bardak.GetComponent<IcecekYuvasi>();
            if (yuva == null) continue;

            SerializedObject so = new SerializedObject(yuva);
            so.FindProperty("dolumSuresi").floatValue = 1.5f;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(bardak);
        }

        EditorUtility.SetDirty(istasyon);
        Selection.activeGameObject = istasyon;
        Debug.Log("Ayran istasyonu collider eklendi, dolum süresi 1.5s olarak ayarlandı.");
    }
}
