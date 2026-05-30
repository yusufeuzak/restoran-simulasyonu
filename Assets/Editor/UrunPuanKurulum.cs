using UnityEngine;
using UnityEditor;

public class UrunPuanKurulum
{
    [MenuItem("Restoran/Urun Puanlari Ata")]
    public static void Ata()
    {
        GameManager gm = Object.FindFirstObjectByType<GameManager>();
        if (gm == null) { Debug.LogError("GameManager sahnede bulunamadı!"); return; }

        Sprite ayranSpr  = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Icecekler/ayran.png");
        Sprite salgamSpr = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Icecekler/salgam.png");
        Sprite sisSpr    = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Yemekler/sis_pismis.png");
        Sprite donerSpr  = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Yemekler/tabak_durumpng.png");
        Sprite pideSpr   = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Yemekler/pide_pismis.png");

        SerializedObject so   = new SerializedObject(gm);
        SerializedProperty sp = so.FindProperty("urunPuanlar");
        sp.arraySize = 5;
        Set(sp.GetArrayElementAtIndex(0), ayranSpr,  2);
        Set(sp.GetArrayElementAtIndex(1), salgamSpr, 2);
        Set(sp.GetArrayElementAtIndex(2), sisSpr,    3);
        Set(sp.GetArrayElementAtIndex(3), donerSpr,  5);
        Set(sp.GetArrayElementAtIndex(4), pideSpr,   8);
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(gm);

        Debug.Log("Ürün puanları atandı → Ayran:2 | Şalgam:2 | Sis:3 | Döner:5 | Pide:8");
    }

    private static void Set(SerializedProperty e, Sprite s, int p)
    {
        e.FindPropertyRelative("urunSprite").objectReferenceValue = s;
        e.FindPropertyRelative("puan").intValue                   = p;
    }
}
