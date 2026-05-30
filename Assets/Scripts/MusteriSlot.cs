using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MusteriSlot : MonoBehaviour
{
    public Vector2 boyut = new Vector2(2f, 3.5f);
    public Color cercevRengi = new Color(0.2f, 0.8f, 1f, 1f);

    [HideInInspector] public SiparisBalon siparisBalon;

    void OnDrawGizmos()
    {
        Vector3 pos = transform.position;
        float hx = boyut.x / 2f;
        float hy = boyut.y / 2f;

        // Yarı saydam dolgu
        Gizmos.color = new Color(cercevRengi.r, cercevRengi.g, cercevRengi.b, 0.08f);
        Gizmos.DrawCube(pos, new Vector3(boyut.x, boyut.y, 0.01f));

#if UNITY_EDITOR
        // Kalın çerçeve çizgisi (4 piksel)
        Vector3[] koseler = {
            pos + new Vector3(-hx, -hy, 0f),
            pos + new Vector3( hx, -hy, 0f),
            pos + new Vector3( hx,  hy, 0f),
            pos + new Vector3(-hx,  hy, 0f),
            pos + new Vector3(-hx, -hy, 0f)
        };
        Handles.color = cercevRengi;
        Handles.DrawAAPolyLine(4f, koseler);

        // İsim etiketi
        GUIStyle stil = new GUIStyle();
        stil.normal.textColor = cercevRengi;
        stil.fontStyle = FontStyle.Bold;
        stil.fontSize = 12;
        Handles.Label(pos + new Vector3(-hx, hy + 0.1f, 0f), gameObject.name, stil);
#endif
    }
}
