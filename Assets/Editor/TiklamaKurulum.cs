using UnityEngine;
using UnityEditor;

public class TiklamaKurulum
{
    [MenuItem("Restoran/Tıklama Yöneticisi Ekle")]
    public static void Ekle()
    {
        GameObject eski = GameObject.Find("TiklamaYoneticisi");
        if (eski != null) Object.DestroyImmediate(eski);

        GameObject obj = new GameObject("TiklamaYoneticisi");
        obj.AddComponent<TiklamaYoneticisi>();

        Debug.Log("Tıklama yöneticisi eklendi!");
        EditorUtility.SetDirty(obj);
    }
}
