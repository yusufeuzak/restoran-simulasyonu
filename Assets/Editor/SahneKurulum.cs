using UnityEngine;
using UnityEditor;

public class SahneKurulum : EditorWindow
{
    [MenuItem("Restoran/Sahneyi Kur")]
    public static void SahneyiKur()
    {
        // Eski arka planı temizle
        GameObject eskiArkaplan = GameObject.Find("Arkaplan");
        if (eskiArkaplan != null)
            DestroyImmediate(eskiArkaplan);

        // Arka plan sprite'ı yükle
        Sprite arkaplanSprite = AssetDatabase.LoadAssetAtPath<Sprite>(
            "Assets/Sprites/Background/restoran_iskelet.png"
        );

        if (arkaplanSprite == null)
        {
            Debug.LogError("restoran_iskelet.png bulunamadı!");
            return;
        }

        // Arka plan objesi oluştur
        GameObject arkaplan = new GameObject("Arkaplan");
        SpriteRenderer sr = arkaplan.AddComponent<SpriteRenderer>();
        sr.sprite = arkaplanSprite;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = -10;

        // Sprite'ı ekrana tam sığdır
        Camera cam = Camera.main;
        if (cam != null)
        {
            float camHeight = cam.orthographicSize * 2f;
            float camWidth = camHeight * cam.aspect;
            float spriteHeight = sr.bounds.size.y;
            float spriteWidth = sr.bounds.size.x;
            float scaleX = camWidth / spriteWidth;
            float scaleY = camHeight / spriteHeight;
            arkaplan.transform.localScale = new Vector3(scaleX, scaleY, 1f);
            arkaplan.transform.position = Vector3.zero;
        }

        // Kamerayı ayarla
        if (cam != null)
        {
            cam.backgroundColor = new Color(0.2f, 0.2f, 0.2f);
            cam.orthographic = true;
        }

        Debug.Log("Sahne kurulumu tamamlandı!");
        EditorUtility.SetDirty(arkaplan);
    }
}
