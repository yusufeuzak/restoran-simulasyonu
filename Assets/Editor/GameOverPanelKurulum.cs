using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

public class GameOverPanelKurulum
{
    [MenuItem("Restoran/Game Over Panel Kur")]
    public static void Kur()
    {
        // Canvas bul
        Canvas canvas = null;
        foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (c.name == "UI_Canvas") { canvas = c; break; }
        if (canvas == null)
            canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null) { Debug.LogWarning("Sahnede Canvas bulunamadı!"); return; }

        // Zaten varsa sil ve yeniden yap
        Transform mevcutT = canvas.transform.Find("GameOverPanel");
        if (mevcutT != null) Object.DestroyImmediate(mevcutT.gameObject);

        // ── Panel ────────────────────────────────────────────────────────
        GameObject panel = new GameObject("GameOverPanel");
        panel.transform.SetParent(canvas.transform, false);
        panel.transform.SetAsLastSibling();

        Image panelImg = panel.AddComponent<Image>();
        panelImg.color = new Color(0f, 0f, 0f, 0.82f);

        RectTransform panelRT = panel.GetComponent<RectTransform>();
        panelRT.anchorMin = Vector2.zero;
        panelRT.anchorMax = Vector2.one;
        panelRT.offsetMin = Vector2.zero;
        panelRT.offsetMax = Vector2.zero;

        // ── Başlık ───────────────────────────────────────────────────────
        GameObject baslik = new GameObject("GameOverBaslikText");
        baslik.transform.SetParent(panel.transform, false);
        TextMeshProUGUI baslikTMP = baslik.AddComponent<TextMeshProUGUI>();
        baslikTMP.text      = "OYUN BİTTİ";
        baslikTMP.fontSize  = 90;
        baslikTMP.fontStyle = FontStyles.Bold;
        baslikTMP.alignment = TextAlignmentOptions.Center;
        baslikTMP.color     = Color.white;
        AyarlaRT(baslik.GetComponent<RectTransform>(), 0.5f, 0.62f, 700f, 130f);

        // ── Puan ─────────────────────────────────────────────────────────
        GameObject puan = new GameObject("GameOverPuanText");
        puan.transform.SetParent(panel.transform, false);
        TextMeshProUGUI puanTMP = puan.AddComponent<TextMeshProUGUI>();
        puanTMP.text      = "Puan: 0";
        puanTMP.fontSize  = 55;
        puanTMP.alignment = TextAlignmentOptions.Center;
        puanTMP.color     = new Color(1f, 0.9f, 0.3f);
        AyarlaRT(puan.GetComponent<RectTransform>(), 0.5f, 0.50f, 500f, 90f);

        // ── Yeniden Başla butonu ──────────────────────────────────────────
        GameObject btn = new GameObject("YenidenBaslaBtn");
        btn.transform.SetParent(panel.transform, false);
        Image btnImg = btn.AddComponent<Image>();
        btnImg.color = new Color(0.15f, 0.55f, 0.15f, 1f);
        Button btnComp = btn.AddComponent<Button>();
        ColorBlock cb  = btnComp.colors;
        cb.highlightedColor = new Color(0.25f, 0.75f, 0.25f);
        cb.pressedColor     = new Color(0.1f,  0.35f, 0.1f);
        btnComp.colors = cb;
        AyarlaRT(btn.GetComponent<RectTransform>(), 0.5f, 0.35f, 350f, 90f);

        GameObject btnTxt = new GameObject("Text");
        btnTxt.transform.SetParent(btn.transform, false);
        TextMeshProUGUI btnTMP = btnTxt.AddComponent<TextMeshProUGUI>();
        btnTMP.text      = "Yeniden Başla";
        btnTMP.fontSize  = 38;
        btnTMP.alignment = TextAlignmentOptions.Center;
        btnTMP.color     = Color.white;
        RectTransform btnTxtRT = btnTxt.GetComponent<RectTransform>();
        btnTxtRT.anchorMin = Vector2.zero;
        btnTxtRT.anchorMax = Vector2.one;
        btnTxtRT.offsetMin = Vector2.zero;
        btnTxtRT.offsetMax = Vector2.zero;

        // Butona YenidenBaslaButon scripti ekle (OnClick yerine runtime listener kullanır)
        btn.AddComponent<YenidenBaslaButon>();

        // ── GameManager bağla ─────────────────────────────────────────────
        GameManager gm = Object.FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            SerializedObject so = new SerializedObject(gm);
            so.FindProperty("gameOverPanel").objectReferenceValue    = panel;
            so.FindProperty("gameOverPuanText").objectReferenceValue = puanTMP;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(gm.gameObject);
        }
        else
        {
            Debug.LogWarning("GameManager bulunamadı — panel referanslarını kendin bağla.");
        }

        // Paneli başlangıçta gizle
        panel.SetActive(false);
        EditorUtility.SetDirty(canvas.gameObject);

        // Sahneyi Build Settings'e ekle (SceneManager.LoadScene için gerekli)
        SahneyiBuildSettingsEEkle();

        Debug.Log("Game Over paneli oluşturuldu ve GameManager'a bağlandı.");
    }

    [MenuItem("Restoran/Sahneyi Build Settings'e Ekle")]
    public static void SahneyiBuildSettingsEkleMenu()
    {
        SahneyiBuildSettingsEEkle();
    }

    private static void SahneyiBuildSettingsEEkle()
    {
        string scenePath = UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;
        if (string.IsNullOrEmpty(scenePath)) return;

        foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
            if (s.path == scenePath) return; // zaten var

        var liste = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        liste.Add(new EditorBuildSettingsScene(scenePath, true));
        EditorBuildSettings.scenes = liste.ToArray();
        Debug.Log($"'{scenePath}' Build Settings'e eklendi.");
    }

    private static void AyarlaRT(RectTransform rt, float anchorX, float anchorY, float genislik, float yukseklik)
    {
        rt.anchorMin        = new Vector2(anchorX, anchorY);
        rt.anchorMax        = new Vector2(anchorX, anchorY);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta        = new Vector2(genislik, yukseklik);
    }
}
