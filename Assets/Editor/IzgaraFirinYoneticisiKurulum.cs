using UnityEngine;
using UnityEditor;

public class IzgaraFirinYoneticisiKurulum
{
    [MenuItem("Restoran/Izgara Fırın Yöneticisi Kur")]
    public static void Kur()
    {
        GameObject grup = GameObject.Find("IzgaraFirinGrubu");
        if (grup == null)
        {
            Debug.LogError("IzgaraFirinGrubu bulunamadı! Önce 'Ocakları Çoğalt' çalıştır.");
            return;
        }

        // Yönetici scripti ekle
        IzgaraFirinYoneticisi yon = grup.GetComponent<IzgaraFirinYoneticisi>();
        if (yon == null) yon = grup.AddComponent<IzgaraFirinYoneticisi>();

        // Tek BoxCollider2D grup üzerinde — ocaklardan büyük bir alan
        BoxCollider2D grupCol = grup.GetComponent<BoxCollider2D>();
        if (grupCol == null) grupCol = grup.AddComponent<BoxCollider2D>();

        // Ocak_1'in collider boyutunu referans al
        GameObject ocak1 = grup.transform.Find("Ocak_1")?.gameObject;
        BoxCollider2D ocak1Col = ocak1 != null ? ocak1.GetComponent<BoxCollider2D>() : null;
        if (ocak1Col != null)
        {
            grupCol.size   = ocak1Col.size;
            grupCol.offset = ocak1Col.offset;
        }
        else
        {
            grupCol.size = new Vector2(2f, 1.5f);
        }

        // Her ocaktaki ayrı BoxCollider2D'yi kaldır
        for (int i = 1; i <= 4; i++)
        {
            Transform ocakTr = grup.transform.Find("Ocak_" + i);
            if (ocakTr == null) continue;
            BoxCollider2D col = ocakTr.GetComponent<BoxCollider2D>();
            if (col != null)
            {
                Object.DestroyImmediate(col);
                Debug.Log($"Ocak_{i} BoxCollider2D kaldırıldı.");
            }
        }

        // Ocaklar dizisini bağla
        SerializedObject so = new SerializedObject(yon);
        SerializedProperty ocaklarProp = so.FindProperty("ocaklar");
        ocaklarProp.arraySize = 4;
        for (int i = 0; i < 4; i++)
        {
            Transform ocakTr = grup.transform.Find("Ocak_" + (i + 1));
            IzgaraFirin script = ocakTr != null ? ocakTr.GetComponent<IzgaraFirin>() : null;
            ocaklarProp.GetArrayElementAtIndex(i).objectReferenceValue = script;
        }
        so.ApplyModifiedProperties();

        EditorUtility.SetDirty(grup);
        Selection.activeGameObject = grup;
        Debug.Log("IzgaraFirinYoneticisi kuruldu. IzgaraFirinGrubu'nun BoxCollider2D'sini sahne üzerinde tüm ocakları kapsayacak şekilde ayarla.");
    }
}
