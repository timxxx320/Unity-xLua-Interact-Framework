using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class BagUIPrefabBuilder
{
    private const string OutputDir = "Assets/Resources/UI";

    [MenuItem("Tools/UI/Build BagPanel Prefab")]
    public static void BuildBagPanel()
    {
        EnsureOutputDir();
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // 1. 根节点：全屏半透明遮罩 + UIReferenceCollector
        GameObject root = CreateUIObject("BagPanel", null);
        StretchFull(root.GetComponent<RectTransform>());
        Image maskImg = root.AddComponent<Image>();
        maskImg.color = new Color(0f, 0f, 0f, 0.62f);

        UIReferenceCollector collector = root.AddComponent<UIReferenceCollector>();

        // 2. 居中窗口底板 900x600
        GameObject window = CreateUIObject("Window", root.transform);
        RectTransform winRect = window.GetComponent<RectTransform>();
        winRect.anchorMin = new Vector2(0.5f, 0.5f);
        winRect.anchorMax = new Vector2(0.5f, 0.5f);
        winRect.pivot = new Vector2(0.5f, 0.5f);
        winRect.sizeDelta = new Vector2(900f, 600f);
        Image winImg = window.AddComponent<Image>();
        winImg.color = new Color(0.14f, 0.16f, 0.20f, 0.96f);

        // 3. 顶部标题“背包”
        GameObject titleGo = CreateUIObject("TxtTitle", window.transform);
        RectTransform titleRect = titleGo.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 1f);
        titleRect.anchorMax = new Vector2(0.5f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0f, -18f);
        titleRect.sizeDelta = new Vector2(300f, 50f);
        Text titleTxt = titleGo.AddComponent<Text>();
        titleTxt.font = font;
        titleTxt.text = "背包";
        titleTxt.fontSize = 36;
        titleTxt.alignment = TextAnchor.MiddleCenter;
        titleTxt.color = Color.white;
        titleTxt.raycastTarget = false;

        // 4. 右上角关闭按钮
        GameObject closeGo = CreateButton("BtnClose", window.transform, font, "X", 28,
            new Color(0.75f, 0.25f, 0.25f, 1f));
        RectTransform closeRect = closeGo.GetComponent<RectTransform>();
        closeRect.anchorMin = new Vector2(1f, 1f);
        closeRect.anchorMax = new Vector2(1f, 1f);
        closeRect.pivot = new Vector2(1f, 1f);
        closeRect.anchoredPosition = new Vector2(-16f, -16f);
        closeRect.sizeDelta = new Vector2(50f, 50f);

        // 5. 中间 ScrollView（仅纵向滚动）
        GameObject scrollGo = CreateUIObject("ScrollView", window.transform);
        RectTransform scrollRectTransform = scrollGo.GetComponent<RectTransform>();
        StretchFull(scrollRectTransform, 36f, 36f, 84f, 30f);
        Image scrollBg = scrollGo.AddComponent<Image>();
        scrollBg.color = new Color(0.08f, 0.09f, 0.12f, 0.9f);
        ScrollRect scrollRect = scrollGo.AddComponent<ScrollRect>();
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
        scrollRect.scrollSensitivity = 30f;

        // Viewport（用 RectMask2D 裁剪，零额外 Stencil DrawCall）
        GameObject viewportGo = CreateUIObject("Viewport", scrollGo.transform);
        RectTransform viewportRect = viewportGo.GetComponent<RectTransform>();
        StretchFull(viewportRect);
        viewportGo.AddComponent<RectMask2D>();

        // Content（GridLayoutGroup + ContentSizeFitter）
        GameObject contentGo = CreateUIObject("Content", viewportGo.transform);
        RectTransform contentRect = contentGo.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.offsetMin = Vector2.zero;
        contentRect.offsetMax = Vector2.zero;
        contentRect.anchoredPosition = Vector2.zero;

        GridLayoutGroup grid = contentGo.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(120f, 120f);
        grid.spacing = new Vector2(15f, 15f);
        grid.padding = new RectOffset(15, 15, 15, 15);
        grid.childAlignment = TextAnchor.UpperLeft;

        ContentSizeFitter fitter = contentGo.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scrollRect.viewport = viewportRect;
        scrollRect.content = contentRect;

        // 6. 绑定 UIReferenceCollector 的 2 个 key
        collector.items.Add(new UIReferenceCollector.RefItem { key = "BtnClose", target = closeGo.GetComponent<Button>() });
        collector.items.Add(new UIReferenceCollector.RefItem { key = "Content", target = contentRect });

        SaveAndCleanup(root, Path.Combine(OutputDir, "BagPanel.prefab"));
    }

    [MenuItem("Tools/UI/Build ItemDetailPopup Prefab")]
    public static void BuildItemDetailPopup()
    {
        EnsureOutputDir();
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // 1. 根节点：全屏半透明遮罩 + UIReferenceCollector
        GameObject root = CreateUIObject("ItemDetailPopup", null);
        StretchFull(root.GetComponent<RectTransform>());
        Image maskImg = root.AddComponent<Image>();
        maskImg.color = new Color(0f, 0f, 0f, 0.55f);

        UIReferenceCollector collector = root.AddComponent<UIReferenceCollector>();

        // 2. 居中弹窗底板 480x380
        GameObject panel = CreateUIObject("Window", root.transform);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(480f, 380f);
        Image panelImg = panel.AddComponent<Image>();
        panelImg.color = new Color(0.18f, 0.20f, 0.26f, 0.98f);

        // 3. 右上角关闭按钮
        GameObject closeGo = CreateButton("BtnClose", panel.transform, font, "X", 24,
            new Color(0.75f, 0.25f, 0.25f, 1f));
        RectTransform closeRect = closeGo.GetComponent<RectTransform>();
        closeRect.anchorMin = new Vector2(1f, 1f);
        closeRect.anchorMax = new Vector2(1f, 1f);
        closeRect.pivot = new Vector2(1f, 1f);
        closeRect.anchoredPosition = new Vector2(-14f, -14f);
        closeRect.sizeDelta = new Vector2(44f, 44f);

        // 4. 道具图标
        GameObject iconGo = CreateUIObject("ImgIcon", panel.transform);
        RectTransform iconRect = iconGo.GetComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0f, 1f);
        iconRect.anchorMax = new Vector2(0f, 1f);
        iconRect.pivot = new Vector2(0f, 1f);
        iconRect.anchoredPosition = new Vector2(36f, -44f);
        iconRect.sizeDelta = new Vector2(100f, 100f);
        Image iconImg = iconGo.AddComponent<Image>();
        iconImg.color = Color.white;
        iconImg.raycastTarget = false;

        // 5. 道具名称
        GameObject nameGo = CreateUIObject("TxtName", panel.transform);
        RectTransform nameRect = nameGo.GetComponent<RectTransform>();
        nameRect.anchorMin = new Vector2(0f, 1f);
        nameRect.anchorMax = new Vector2(1f, 1f);
        nameRect.pivot = new Vector2(0f, 1f);
        nameRect.offsetMin = new Vector2(156f, -94f);
        nameRect.offsetMax = new Vector2(-68f, -44f);
        Text nameTxt = nameGo.AddComponent<Text>();
        nameTxt.font = font;
        nameTxt.text = "道具名称";
        nameTxt.fontSize = 30;
        nameTxt.alignment = TextAnchor.MiddleLeft;
        nameTxt.color = Color.white;
        nameTxt.raycastTarget = false;

        // 6. 持有数量
        GameObject countGo = CreateUIObject("TxtCount", panel.transform);
        RectTransform countRect = countGo.GetComponent<RectTransform>();
        countRect.anchorMin = new Vector2(0f, 1f);
        countRect.anchorMax = new Vector2(1f, 1f);
        countRect.pivot = new Vector2(0f, 1f);
        countRect.offsetMin = new Vector2(156f, -140f);
        countRect.offsetMax = new Vector2(-36f, -100f);
        Text countTxt = countGo.AddComponent<Text>();
        countTxt.font = font;
        countTxt.text = "数量: 1";
        countTxt.fontSize = 22;
        countTxt.alignment = TextAnchor.MiddleLeft;
        countTxt.color = new Color(0.85f, 0.90f, 0.98f, 1f);
        countTxt.raycastTarget = false;

        // 7. 描述文本
        GameObject descGo = CreateUIObject("TxtDesc", panel.transform);
        RectTransform descRect = descGo.GetComponent<RectTransform>();
        descRect.anchorMin = new Vector2(0f, 0f);
        descRect.anchorMax = new Vector2(1f, 1f);
        descRect.offsetMin = new Vector2(36f, 100f);
        descRect.offsetMax = new Vector2(-36f, -166f);
        Text descTxt = descGo.AddComponent<Text>();
        descTxt.font = font;
        descTxt.text = "这里是道具描述信息。";
        descTxt.fontSize = 22;
        descTxt.alignment = TextAnchor.UpperLeft;
        descTxt.color = new Color(0.82f, 0.84f, 0.88f, 1f);
        descTxt.raycastTarget = false;

        // 8. 底部“使用”按钮
        GameObject useGo = CreateButton("BtnUse", panel.transform, font, "使用", 26,
            new Color(0.20f, 0.62f, 0.36f, 1f));
        RectTransform useRect = useGo.GetComponent<RectTransform>();
        useRect.anchorMin = new Vector2(0.5f, 0f);
        useRect.anchorMax = new Vector2(0.5f, 0f);
        useRect.pivot = new Vector2(0.5f, 0f);
        useRect.anchoredPosition = new Vector2(0f, 26f);
        useRect.sizeDelta = new Vector2(180f, 54f);

        // 9. 绑定 UIReferenceCollector 的 6 个 key
        collector.items.Add(new UIReferenceCollector.RefItem { key = "ImgIcon", target = iconImg });
        collector.items.Add(new UIReferenceCollector.RefItem { key = "TxtName", target = nameTxt });
        collector.items.Add(new UIReferenceCollector.RefItem { key = "TxtDesc", target = descTxt });
        collector.items.Add(new UIReferenceCollector.RefItem { key = "TxtCount", target = countTxt });
        collector.items.Add(new UIReferenceCollector.RefItem { key = "BtnUse", target = useGo.GetComponent<Button>() });
        collector.items.Add(new UIReferenceCollector.RefItem { key = "BtnClose", target = closeGo.GetComponent<Button>() });

        SaveAndCleanup(root, Path.Combine(OutputDir, "ItemDetailPopup.prefab"));
    }

    private static void EnsureOutputDir()
    {
        if (!Directory.Exists(OutputDir))
        {
            Directory.CreateDirectory(OutputDir);
        }
    }

    private static GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = 5; // UI Layer
        if (parent != null)
        {
            go.transform.SetParent(parent, false);
        }
        return go;
    }

    private static GameObject CreateButton(string name, Transform parent, Font font, string label, int fontSize, Color bgColor)
    {
        GameObject go = CreateUIObject(name, parent);
        Image img = go.AddComponent<Image>();
        img.color = bgColor;
        Button btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        GameObject txtGo = CreateUIObject("Text", go.transform);
        StretchFull(txtGo.GetComponent<RectTransform>());
        Text txt = txtGo.AddComponent<Text>();
        txt.font = font;
        txt.text = label;
        txt.fontSize = fontSize;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.raycastTarget = false;

        return go;
    }

    private static void StretchFull(RectTransform rt, float left = 0f, float right = 0f, float top = 0f, float bottom = 0f)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(-right, -top);
    }

    private static void SaveAndCleanup(GameObject root, string prefabPath)
    {
        string normalized = prefabPath.Replace('\\', '/');
        GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, normalized);
        Object.DestroyImmediate(root);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorGUIUtility.PingObject(saved);
        Debug.Log("[BagUIPrefabBuilder] 已自动生成: " + normalized);
    }
}
