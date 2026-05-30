using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using DreamNoms.HeartSystem;
using DreamNoms.HeartSystem.EventSystem;

public class UIKurulum
{
    [MenuItem("Restoran/UI Kurulumu Yap")]
    public static void UIKur()
    {
        // Eski UI varsa temizle
        GameObject eskiCanvas = GameObject.Find("UI_Canvas");
        if (eskiCanvas != null) Object.DestroyImmediate(eskiCanvas);

        GameObject eskiGM = GameObject.Find("GameManager");
        if (eskiGM != null) Object.DestroyImmediate(eskiGM);

        // --- GameManager objesi ---
        GameObject gmObj = new GameObject("GameManager");
        HeartEvents heartEvents = gmObj.AddComponent<HeartEvents>();
        HealthController healthController = gmObj.AddComponent<HealthController>();
        GameManager gameManager = gmObj.AddComponent<GameManager>();

        // HealthController'a HeartEvents ata (4 can)
        SerializedObject soHealth = new SerializedObject(healthController);
        soHealth.FindProperty("heartEvents").objectReferenceValue = heartEvents;
        soHealth.FindProperty("_maxHealth").intValue = 4;
        soHealth.FindProperty("_health").floatValue = 4f;
        soHealth.FindProperty("_lowHealth").floatValue = 1f;
        soHealth.ApplyModifiedProperties();

        // GameManager'a referansları ata
        SerializedObject soGM = new SerializedObject(gameManager);
        soGM.FindProperty("healthController").objectReferenceValue = healthController;
        soGM.FindProperty("heartEvents").objectReferenceValue = heartEvents;
        soGM.ApplyModifiedProperties();

        // --- Canvas ---
        GameObject canvasObj = new GameObject("UI_Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        // --- HeartContainer prefab ---
        GameObject heartContainerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/HeartSystem/Prefabs/HeartContainer.prefab"
        );

        if (heartContainerPrefab == null)
        {
            Debug.LogError("HeartContainer.prefab bulunamadı!");
            return;
        }

        GameObject heartContainerObj = (GameObject)PrefabUtility.InstantiatePrefab(heartContainerPrefab, canvasObj.transform);
        heartContainerObj.name = "HeartContainer";

        RectTransform heartRT = heartContainerObj.GetComponent<RectTransform>();
        heartRT.anchorMin = new Vector2(0, 1);
        heartRT.anchorMax = new Vector2(0, 1);
        heartRT.pivot = new Vector2(0, 1);
        heartRT.anchoredPosition = new Vector2(20, -20);
        heartRT.sizeDelta = new Vector2(260, 60);

        HeartContainer heartContainer = heartContainerObj.GetComponent<HeartContainer>();
        SerializedObject soHC = new SerializedObject(heartContainer);
        soHC.FindProperty("heartEvents").objectReferenceValue = heartEvents;
        soHC.FindProperty("healthController").objectReferenceValue = healthController;
        soHC.ApplyModifiedProperties();

        // --- Puan Çerçevesi (Panel) ---
        GameObject puanPanel = new GameObject("PuanPanel");
        puanPanel.transform.SetParent(canvasObj.transform, false);

        Image panelBG = puanPanel.AddComponent<Image>();
        panelBG.color = new Color(0f, 0f, 0f, 0.55f);

        RectTransform panelRT = puanPanel.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0, 1);
        panelRT.anchorMax = new Vector2(0, 1);
        panelRT.pivot = new Vector2(0, 1);
        panelRT.anchoredPosition = new Vector2(20, -92);
        panelRT.sizeDelta = new Vector2(180, 44);

        // --- Puan Text (panelin içinde) ---
        GameObject puanObj = new GameObject("PuanText");
        puanObj.transform.SetParent(puanPanel.transform, false);

        TextMeshProUGUI puanText = puanObj.AddComponent<TextMeshProUGUI>();
        puanText.text = "Puan: 0";
        puanText.fontSize = 26;
        puanText.color = Color.white;
        puanText.fontStyle = FontStyles.Bold;
        puanText.alignment = TextAlignmentOptions.MidlineLeft;

        TMP_FontAsset defaultFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset"
        );
        if (defaultFont != null)
            puanText.font = defaultFont;

        RectTransform puanRT = puanObj.GetComponent<RectTransform>();
        puanRT.anchorMin = Vector2.zero;
        puanRT.anchorMax = Vector2.one;
        puanRT.offsetMin = new Vector2(10, 0);
        puanRT.offsetMax = new Vector2(-10, 0);

        // GameManager'a puan text ve ürün puanlarını ata
        soGM = new SerializedObject(gameManager);
        soGM.FindProperty("puanText").objectReferenceValue = puanText;

        Sprite ayranSpr   = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Icecekler/ayran.png");
        Sprite salgamSpr  = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Icecekler/salgam.png");
        Sprite sisSpr     = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Yemekler/sis_pismis.png");
        Sprite donerSpr   = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Yemekler/tabak_durumpng.png");
        Sprite pideSpr    = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Yemekler/pide_pismis.png");

        SerializedProperty listeProp = soGM.FindProperty("urunPuanlar");
        listeProp.arraySize = 5;
        SetUrunPuan(listeProp.GetArrayElementAtIndex(0), ayranSpr,  2);
        SetUrunPuan(listeProp.GetArrayElementAtIndex(1), salgamSpr, 2);
        SetUrunPuan(listeProp.GetArrayElementAtIndex(2), sisSpr,    3);
        SetUrunPuan(listeProp.GetArrayElementAtIndex(3), donerSpr,  5);
        SetUrunPuan(listeProp.GetArrayElementAtIndex(4), pideSpr,   8);

        soGM.ApplyModifiedProperties();

        Debug.Log("UI kurulumu tamamlandı! Ayran/Şalgam:2p | Sis:3p | Döner:5p | Pide:8p");
        EditorUtility.SetDirty(canvasObj);
        EditorUtility.SetDirty(gmObj);
    }

    private static void SetUrunPuan(SerializedProperty eleman, Sprite sprite, int puan)
    {
        eleman.FindPropertyRelative("urunSprite").objectReferenceValue = sprite;
        eleman.FindPropertyRelative("puan").intValue                   = puan;
    }
}
