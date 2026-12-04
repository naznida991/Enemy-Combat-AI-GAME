using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;
using TMPro;

public static class GuardianArenaBuilder
{
    [MenuItem("Lab10/Build Guardian Arena Scene")]
    public static void Build()
    {
        if (TMP_Settings.instance == null)
        {
            EditorUtility.DisplayDialog("TMP Essentials missing",
                "Import TMP first: Window > TextMeshPro > Import TMP Essential Resources, then run Lab10 > Build Guardian Arena Scene again.", "OK");
            return;
        }

        foreach (string f in new[] { "Scenes", "Scripts", "Materials", "Screenshots" })
            if (!AssetDatabase.IsValidFolder("Assets/" + f)) AssetDatabase.CreateFolder("Assets", f);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Material mFloor = Mat("M_Floor", new Color(0.25f, 0.28f, 0.33f));
        Material mPlayer = Mat("M_Player", new Color(0.15f, 0.4f, 0.95f));
        Material mEnemy = Mat("M_Enemy", new Color(0.9f, 0.15f, 0.15f));
        Material mWall = Mat("M_Wall", new Color(0.55f, 0.55f, 0.6f));
        Material mProp = Mat("M_Prop", new Color(0.65f, 0.45f, 0.2f));
        Material mCore = Mat("M_EnergyCore", new Color(0.1f, 0.9f, 0.8f));
        Material mMarker = Mat("M_Marker", new Color(1f, 0.9f, 0.1f));
        Material mZone = Mat("M_AttackZone", new Color(0.45f, 0.05f, 0.05f));

        // ---------- Arena ----------
        Prim(PrimitiveType.Plane, "Floor", new Vector3(0, 0, 0), new Vector3(2, 1, 2), mFloor, null, true);
        Prim(PrimitiveType.Cube, "Wall_North", new Vector3(0, 1, 10), new Vector3(20, 2, 0.5f), mWall, null, true);
        Prim(PrimitiveType.Cube, "Wall_South", new Vector3(0, 1, -10), new Vector3(20, 2, 0.5f), mWall, null, true);
        Prim(PrimitiveType.Cube, "Wall_East", new Vector3(10, 1, 0), new Vector3(0.5f, 2, 20), mWall, null, true);
        Prim(PrimitiveType.Cube, "Wall_West", new Vector3(-10, 1, 0), new Vector3(0.5f, 2, 20), mWall, null, true);

        // Props (kept at edges, clear of patrol route)
        Prim(PrimitiveType.Cube, "Crate_1", new Vector3(-8, 0.75f, 8), new Vector3(1.5f, 1.5f, 1.5f), mProp, null, true);
        Prim(PrimitiveType.Cube, "Crate_2", new Vector3(8, 0.5f, 8), new Vector3(1f, 1f, 1f), mProp, null, true);
        Prim(PrimitiveType.Cube, "Security_Console", new Vector3(0, 0.6f, 9), new Vector3(3.5f, 1.2f, 1f), mWall, null, true);
        Prim(PrimitiveType.Cylinder, "Pillar_1", new Vector3(8, 2, -8), new Vector3(1, 2, 1), mWall, null, true);
        Prim(PrimitiveType.Cylinder, "Pillar_2", new Vector3(-8, 2, -8.5f), new Vector3(1, 2, 1), mWall, null, true);
        Prim(PrimitiveType.Cube, "Shelf", new Vector3(-9, 1, 2), new Vector3(1, 2, 4), mProp, null, true);
        Prim(PrimitiveType.Sphere, "Energy_Core", new Vector3(8.2f, 1f, 0), new Vector3(1.5f, 1.5f, 1.5f), mCore, null, true);
        Prim(PrimitiveType.Cube, "Gate_Frame", new Vector3(5, 1.5f, 9.4f), new Vector3(3, 3, 0.4f), mCore, null, true);

        // ---------- Player ----------
        var playerRoot = new GameObject("PlayerRoot");
        playerRoot.tag = "Player";
        playerRoot.transform.position = new Vector3(-5, 0, -5);
        var pcc = playerRoot.AddComponent<CharacterController>();
        pcc.height = 2f; pcc.radius = 0.35f; pcc.center = new Vector3(0, 1, 0); pcc.stepOffset = 0.3f;
        Prim(PrimitiveType.Cube, "PlayerVisual", new Vector3(0, 1, 0), new Vector3(0.8f, 1.8f, 0.8f), mPlayer, playerRoot.transform, false);
        Prim(PrimitiveType.Cube, "PlayerFront", new Vector3(0, 1.4f, 0.45f), new Vector3(0.3f, 0.3f, 0.2f), mMarker, playerRoot.transform, false);
        var pc = playerRoot.AddComponent<PrimitivePlayerController>();
        pc.walkSpeed = 4f; pc.sprintSpeed = 6f; pc.jumpHeight = 1.2f; pc.gravity = -20f;
        var ph = playerRoot.AddComponent<PlayerHealth>(); ph.maxHealth = 100;
        var pm = playerRoot.AddComponent<PlayerMeleeAttack>();
        pm.damage = 20; pm.attackRange = 2.2f; pm.attackCooldown = 0.65f; pm.minimumFacingDot = 0f;

        // ---------- Patrol points ----------
        var pp = new GameObject("PatrolPoints");
        Transform[] points = new Transform[3];
        Vector3[] pos = { new Vector3(-2, 0, 3), new Vector3(3, 0, 3), new Vector3(3, 0, -2) };
        for (int i = 0; i < 3; i++)
        {
            var p = new GameObject("Point" + (i + 1));
            p.transform.SetParent(pp.transform, false);
            p.transform.localPosition = pos[i];
            Prim(PrimitiveType.Sphere, "Marker", new Vector3(0, 0.2f, 0), new Vector3(0.4f, 0.4f, 0.4f), mMarker, p.transform, false);
            points[i] = p.transform;
        }

        // ---------- Enemy ----------
        var enemyRoot = new GameObject("EnemyRoot");
        enemyRoot.transform.position = new Vector3(2, 0, 2);
        var ecc = enemyRoot.AddComponent<CharacterController>();
        ecc.height = 2f; ecc.radius = 0.4f; ecc.center = new Vector3(0, 1, 0); ecc.stepOffset = 0.3f;
        Prim(PrimitiveType.Capsule, "EnemyVisual", new Vector3(0, 1, 0), new Vector3(0.9f, 1, 0.9f), mEnemy, enemyRoot.transform, false);
        Prim(PrimitiveType.Cube, "Eye_L", new Vector3(-0.2f, 1.55f, 0.42f), new Vector3(0.15f, 0.15f, 0.1f), mMarker, enemyRoot.transform, false);
        Prim(PrimitiveType.Cube, "Eye_R", new Vector3(0.2f, 1.55f, 0.42f), new Vector3(0.15f, 0.15f, 0.1f), mMarker, enemyRoot.transform, false);
        Prim(PrimitiveType.Cylinder, "AttackZone", new Vector3(0, 0.02f, 0), new Vector3(3.6f, 0.01f, 3.6f), mZone, enemyRoot.transform, false);
        var eh = enemyRoot.AddComponent<EnemyHealth>(); eh.maxHealth = 60;
        var ai = enemyRoot.AddComponent<EnemyCombatAI>();
        ai.player = playerRoot.transform;
        ai.patrolPoints = points;
        ai.patrolSpeed = 1.8f; ai.chaseSpeed = 3.2f; ai.detectionRange = 7f; ai.escapeRange = 10f;
        ai.attackRange = 1.8f; ai.attackDamage = 10; ai.attackCooldown = 1.2f; ai.waypointTolerance = 0.35f;

        // ---------- Camera ----------
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0, 18, -18);
            cam.transform.rotation = Quaternion.Euler(48, 0, 0);
            cam.fieldOfView = 60;
            var fc = cam.gameObject.AddComponent<SimpleFollowCamera>();
            fc.target = playerRoot.transform;
        }

        // ---------- UI ----------
        if (Object.FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));

        var canvasGO = new GameObject("CombatCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        Transform ct = canvasGO.transform;

        var pHpText = Text(ct, "PlayerHealthText", "Player HP: 100", 32, TextAlignmentOptions.Left, new Vector2(0, 1), new Vector2(30, -20), new Vector2(500, 50));
        var pBar = Bar(ct, "PlayerHealthBar", 100, new Color(0.2f, 0.9f, 0.3f), new Vector2(0, 1), new Vector2(30, -80), new Vector2(500, 30));
        var eHpText = Text(ct, "EnemyHealthText", "Enemy HP: 60", 32, TextAlignmentOptions.Right, new Vector2(1, 1), new Vector2(-30, -20), new Vector2(500, 50));
        var eBar = Bar(ct, "EnemyHealthBar", 60, new Color(0.95f, 0.2f, 0.2f), new Vector2(1, 1), new Vector2(-30, -80), new Vector2(500, 30));
        var stateText = Text(ct, "EnemyStateText", "Enemy State: Patrol", 36, TextAlignmentOptions.Center, new Vector2(0.5f, 1), new Vector2(0, -20), new Vector2(700, 50));
        var statusText = Text(ct, "StatusText", "WASD Move | F Attack", 32, TextAlignmentOptions.Center, new Vector2(0.5f, 0), new Vector2(0, 30), new Vector2(1100, 60));
        statusText.transform.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0);

        var panel = new GameObject("ResultPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(ct, false);
        panel.GetComponent<Image>().color = new Color(0, 0, 0, 0.85f);
        var prt = panel.GetComponent<RectTransform>();
        prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(0.5f, 0.5f);
        prt.anchoredPosition = Vector2.zero; prt.sizeDelta = new Vector2(800, 380);

        var resultText = Text(panel.transform, "ResultText", "Result", 52, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0, 70), new Vector2(760, 200));
        resultText.transform.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.5f);

        var btnGO = new GameObject("RestartButton", typeof(RectTransform), typeof(Image), typeof(Button));
        btnGO.transform.SetParent(panel.transform, false);
        var bimg = btnGO.GetComponent<Image>(); bimg.color = new Color(0.2f, 0.5f, 0.9f);
        var btn = btnGO.GetComponent<Button>(); btn.targetGraphic = bimg;
        var brt = btnGO.GetComponent<RectTransform>();
        brt.anchorMin = brt.anchorMax = brt.pivot = new Vector2(0.5f, 0.5f);
        brt.anchoredPosition = new Vector2(0, -110); brt.sizeDelta = new Vector2(360, 80);
        var label = Text(btnGO.transform, "Label", "RESTART GAME", 32, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(340, 70));
        label.transform.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.5f);

        // ---------- GameManager ----------
        var gmGO = new GameObject("GameManager");
        var gm = gmGO.AddComponent<CombatGameManager>();
        gm.playerHealth = ph; gm.enemyHealth = eh; gm.enemyAI = ai;
        gm.playerHealthBar = pBar; gm.enemyHealthBar = eBar;
        gm.playerHealthText = pHpText; gm.enemyHealthText = eHpText;
        gm.enemyStateText = stateText; gm.statusText = statusText;
        gm.resultPanel = panel; gm.resultText = resultText;
        UnityEventTools.AddPersistentListener(btn.onClick, gm.RestartGame);

        // ---------- Save + Build Profiles scene list ----------
        string path = "Assets/Scenes/GuardianArena.unity";
        EditorSceneManager.SaveScene(scene, path);
        bool found = false;
        foreach (var s in EditorBuildSettings.scenes) if (s.path == path) found = true;
        if (!found)
        {
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            list.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = list.ToArray();
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Guardian Arena built and saved. Press Play!");
    }

    static Material Mat(string name, Color c)
    {
        string path = "Assets/Materials/" + name + ".mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) { existing.color = c; return existing; }
        Shader sh = GraphicsSettings.currentRenderPipeline != null ? Shader.Find("Universal Render Pipeline/Lit") : Shader.Find("Standard");
        if (sh == null) sh = Shader.Find("Standard");
        var m = new Material(sh);
        m.color = c;
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    static GameObject Prim(PrimitiveType t, string name, Vector3 pos, Vector3 scale, Material m, Transform parent, bool keepCollider)
    {
        var g = GameObject.CreatePrimitive(t);
        g.name = name;
        if (parent != null) g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        if (m != null) g.GetComponent<Renderer>().sharedMaterial = m;
        if (!keepCollider)
        {
            var col = g.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
        }
        return g;
    }

    static TextMeshProUGUI Text(Transform parent, string name, string txt, float size, TextAlignmentOptions align, Vector2 anchor, Vector2 pos, Vector2 sz)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = txt; t.fontSize = size; t.alignment = align; t.color = Color.white;
        var rt = t.rectTransform;
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = sz;
        return t;
    }

    static Slider Bar(Transform parent, string name, float max, Color fill, Vector2 anchor, Vector2 pos, Vector2 sz)
    {
        var res = new DefaultControls.Resources();
        res.standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        res.background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        res.knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        var go = DefaultControls.CreateSlider(res);
        go.name = name;
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = sz;
        var s = go.GetComponent<Slider>();
        s.minValue = 0; s.maxValue = max; s.wholeNumbers = true; s.value = max;
        var handleArea = go.transform.Find("Handle Slide Area");
        if (handleArea != null) { s.handleRect = null; Object.DestroyImmediate(handleArea.gameObject); }
        s.interactable = false;
        if (s.fillRect != null) s.fillRect.GetComponent<Image>().color = fill;
        return s;
    }
}
