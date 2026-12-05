#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ThreeKO;

public static class ThreeKingdomsAutoSetup
{
    public const string MainScenePath = "Assets/Scenes/ThreeKingdoms_Main.unity";

    [MenuItem("3KO Tools/1. Bangun Scene 3K Online Otomatis")]
    public static void BuildThreeKingdomsSceneMenu()
    {
        BuildThreeKingdomsScene(false);
    }

    public static void BuildThreeKingdomsScene(bool silent)
    {
        EnsureFolder("Assets/Materials");
        EnsureFolder("Assets/Scenes");

        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        ApplySemiRealistic3KOLighting();

        // 1. Medan Perang: Kota Luo Yang (Zona Awal) -> Jalan Batu -> Gerbang Hu Lao
        GameObject envRoot = new GameObject("Environment_3KO");
        BuildBattlefieldEnvironment(envRoot.transform);

        // 2. Karakter Player (Siap ditukar Model .FBX di ModelRoot)
        GameObject player = BuildHumanoidUnit(
            "Player_Jenderal", new Vector3(0f, 1.0f, -24f),
            "Mat_PlayerArmor", new Color(0.62f, 0.14f, 0.12f),
            "Mat_GoldTrim", new Color(0.85f, 0.68f, 0.25f), 1.05f,
            out Transform shaft, out Transform blade, out Light forgeLight
        );
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.center = new Vector3(0f, 1.0f, 0f);
        cc.height = 2.0f;
        cc.radius = 0.42f;

        WeaponVisualSwitcher wSwitch = player.AddComponent<WeaponVisualSwitcher>();
        wSwitch.weaponShaft = shaft;
        wSwitch.weaponBlade = blade;
        wSwitch.forgeAuraLight = forgeLight;

        CharacterStats pStats = player.AddComponent<CharacterStats>();
        pStats.unitName = "Jenderal Wei";
        pStats.isPlayer = true;
        pStats.teamId = 0;
        pStats.currentJob = JobType.Warrior;

        PlayerController3KO pCtrl = player.AddComponent<PlayerController3KO>();
        pCtrl.modelRoot = player.transform.Find("ModelRoot");
        SkillSystem3KO pSkill = player.AddComponent<SkillSystem3KO>();
        pCtrl.skillSystem = pSkill;

        // 3. Kamera Orbit Ala Genshin Impact
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        cam.nearClipPlane = 0.2f;
        cam.farClipPlane = 300f;
        cam.backgroundColor = new Color(0.32f, 0.27f, 0.23f);
        camObj.AddComponent<AudioListener>();

        GenshinOrbitCamera orbitCam = camObj.AddComponent<GenshinOrbitCamera>();
        orbitCam.target = player.transform;
        pCtrl.orbitCamera = orbitCam;

        // 4. Prajurit Pendamping (Soldier AI)
        GameObject soldiersRoot = new GameObject("Soldiers_3KO");
        Vector3[] offsets = { new Vector3(-2.4f, 0f, -2.0f), new Vector3(2.4f, 0f, -2.0f), new Vector3(-3.8f, 0f, -3.5f) };
        for (int i = 0; i < offsets.Length; i++)
        {
            GameObject sObj = BuildHumanoidUnit(
                $"Prajurit_Tombak_{i + 1}", player.transform.position + offsets[i],
                "Mat_SoldierArmor", new Color(0.22f, 0.34f, 0.55f),
                "Mat_IronTrim", new Color(0.75f, 0.72f, 0.62f), 0.92f,
                out _, out _, out _
            );
            sObj.transform.SetParent(soldiersRoot.transform);
            CharacterStats sStats = sObj.AddComponent<CharacterStats>();
            sStats.unitName = $"Prajurit {i + 1}";
            sStats.teamId = 0;
            sStats.maxHp = 450f; sStats.currentHp = 450f;
            sStats.attackPower = 34f; sStats.defense = 12f;

            SoldierAI ai = sObj.AddComponent<SoldierAI>();
            ai.commander = player.transform;
            ai.formationOffset = offsets[i];
        }

        // 5. Monster Yellow Turban & Boss Lu Bu
        GameObject enemiesRoot = new GameObject("Enemies_3KO");
        Vector3[] mobPos = {
            new Vector3(-7f, 0f, -6f), new Vector3(7f, 0f, -6f),
            new Vector3(-5f, 0f, 5f), new Vector3(5f, 0f, 5f),
            new Vector3(0f, 0f, 1f)
        };
        for (int i = 0; i < mobPos.Length; i++)
        {
            GameObject mob = BuildHumanoidUnit(
                $"Bandit_YellowTurban_{i + 1}", mobPos[i],
                "Mat_BanditArmor", new Color(0.55f, 0.44f, 0.14f),
                "Mat_DarkLeather", new Color(0.25f, 0.22f, 0.18f), 0.96f,
                out _, out _, out _
            );
            mob.transform.SetParent(enemiesRoot.transform);
            CapsuleCollider col = mob.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 1f, 0f); col.height = 2f; col.radius = 0.45f;

            CharacterStats mStats = mob.AddComponent<CharacterStats>();
            mStats.unitName = "Yellow Turban";
            mStats.teamId = 1;
            mStats.maxHp = 320f; mStats.currentHp = 320f;
            mStats.attackPower = 24f; mStats.defense = 8f;

            EnemyAI3KO eAi = mob.AddComponent<EnemyAI3KO>();
            eAi.expReward = 45f; eAi.goldReward = 45;
        }

        // Boss Lu Bu
        GameObject lubu = BuildHumanoidUnit(
            "BOSS_LuBu", new Vector3(0f, 0f, 18f),
            "Mat_LuBuArmor", new Color(0.45f, 0.06f, 0.08f),
            "Mat_GoldTrim", new Color(0.95f, 0.72f, 0.12f), 1.38f,
            out _, out _, out _
        );
        lubu.transform.SetParent(enemiesRoot.transform);
        CapsuleCollider bossCol = lubu.AddComponent<CapsuleCollider>();
        bossCol.center = new Vector3(0f, 1.3f, 0f); bossCol.height = 2.6f; bossCol.radius = 0.65f;
        CharacterStats bStats = lubu.AddComponent<CharacterStats>();
        bStats.unitName = "BOSS Lu Bu";
        bStats.teamId = 1;
        bStats.maxHp = 2200f; bStats.currentHp = 2200f;
        bStats.attackPower = 62f; bStats.defense = 18f;
        EnemyAI3KO bAi = lubu.AddComponent<EnemyAI3KO>();
        bAi.isBoss = true; bAi.expReward = 350f; bAi.goldReward = 450;

        // 6. Patung Clan Total War (Gerbang Hu Lao)
        GameObject statue = BuildClanStatue(new Vector3(0f, 0f, 32f));
        statue.transform.SetParent(envRoot.transform);
        ClanStatueObjective warObj = statue.GetComponent<ClanStatueObjective>();

        // 7. GameManager & HUD Android (Landscape)
        GameObject gmObj = new GameObject("GameManager_3KO");
        GameManager3KO gm = gmObj.AddComponent<GameManager3KO>();
        gm.playerStats = pStats;
        gm.playerController = pCtrl;
        gm.warStatue = warObj;

        HudManager3KO hud = BuildAndroidHud(pStats, pCtrl, pSkill, orbitCam, warObj, gm);
        gm.hudManager = hud;

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), MainScenePath);

        // Daftarkan Scene otomatis ke Build Settings agar siap Export APK
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(MainScenePath, true) };

        if (!silent)
        {
            EditorUtility.DisplayDialog(
                "3KO Native Siap!",
                "Scene 'ThreeKingdoms_Main' berhasil dibuat dan otomatis dimasukkan ke Build Settings!\n\n" +
                "Langkah lanjut: Klik menu '3KO Tools -> 2. Build APK Android Langsung' untuk langsung mengompilasi file .apk.",
                "Siap!"
            );
        }
    }

    public static void ApplySemiRealistic3KOLighting()
    {
        GameObject sunObj = new GameObject("Sun_3KO_Dusk");
        Light sun = sunObj.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(1.0f, 0.88f, 0.72f);
        sun.intensity = 1.25f;
        sun.shadows = LightShadows.Soft;
        sunObj.transform.rotation = Quaternion.Euler(42f, -35f, 0f);

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.55f, 0.50f, 0.44f);
        RenderSettings.ambientEquatorColor = new Color(0.38f, 0.34f, 0.29f);
        RenderSettings.ambientGroundColor = new Color(0.22f, 0.19f, 0.16f);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.46f, 0.40f, 0.34f);
        RenderSettings.fogDensity = 0.0085f;
    }

    private static void EnsureFolder(string path)
    {
        string[] parts = path.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }

    private static Material GetOrCreatePersistentMat(string matName, Color color, float metallic = 0.1f, float smoothness = 0.35f)
    {
        string assetPath = $"Assets/Materials/{matName}.mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
        if (existing != null) return existing;

        Shader s = Shader.Find("Standard");
        if (s == null) s = Shader.Find("Diffuse");

        Material m = new Material(s);
        if (m.HasProperty("_Color")) m.SetColor("_Color", color);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);

        AssetDatabase.CreateAsset(m, assetPath);
        return m;
    }

    private static Font GetSafeFont()
    {
        Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return f;
    }

    private static void BuildBattlefieldEnvironment(Transform parent)
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground_Battlefield";
        ground.transform.SetParent(parent);
        ground.transform.localScale = new Vector3(16f, 1f, 16f);
        ground.GetComponent<Renderer>().sharedMaterial = GetOrCreatePersistentMat("Mat_GroundSoil", new Color(0.44f, 0.37f, 0.26f), 0f, 0.12f);

        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "Stone_Road";
        road.transform.SetParent(parent);
        road.transform.position = new Vector3(0f, 0.02f, 4f);
        road.transform.localScale = new Vector3(7.5f, 0.08f, 70f);
        road.GetComponent<Renderer>().sharedMaterial = GetOrCreatePersistentMat("Mat_StoneRoad", new Color(0.48f, 0.46f, 0.42f), 0f, 0.2f);

        Material redWood = GetOrCreatePersistentMat("Mat_RedWood", new Color(0.56f, 0.12f, 0.10f), 0.1f, 0.3f);
        Material stoneWall = GetOrCreatePersistentMat("Mat_StoneWall", new Color(0.42f, 0.40f, 0.38f), 0.05f, 0.2f);
        Material darkRoof = GetOrCreatePersistentMat("Mat_DarkRoof", new Color(0.18f, 0.19f, 0.22f), 0.2f, 0.45f);
        Material goldTrim = GetOrCreatePersistentMat("Mat_GoldTrim", new Color(0.85f, 0.66f, 0.20f), 0.7f, 0.65f);

        // Pos Luo Yang (Pandai Besi & Tabib di awal map)
        CreateBox("LuoYang_Pavilion_Left", parent, new Vector3(-9.5f, 2.2f, -24f), new Vector3(6f, 4.4f, 6f), redWood);
        CreateBox("LuoYang_Roof_Left", parent, new Vector3(-9.5f, 4.8f, -24f), new Vector3(7.5f, 1.0f, 7.5f), darkRoof);
        CreateBox("LuoYang_Pavilion_Right", parent, new Vector3(9.5f, 2.2f, -24f), new Vector3(6f, 4.4f, 6f), stoneWall);
        CreateBox("LuoYang_Roof_Right", parent, new Vector3(9.5f, 4.8f, -24f), new Vector3(7.5f, 1.0f, 7.5f), darkRoof);

        // Gerbang Hu Lao
        CreateBox("Wall_Left", parent, new Vector3(-16f, 4f, 24f), new Vector3(22f, 8f, 3.5f), stoneWall);
        CreateBox("Wall_Right", parent, new Vector3(16f, 4f, 24f), new Vector3(22f, 8f, 3.5f), stoneWall);
        CreateBox("Gate_Pillar_L", parent, new Vector3(-4.8f, 4.5f, 24f), new Vector3(1.2f, 9f, 1.2f), redWood);
        CreateBox("Gate_Pillar_R", parent, new Vector3(4.8f, 4.5f, 24f), new Vector3(1.2f, 9f, 1.2f), redWood);
        CreateBox("Gate_Beam", parent, new Vector3(0f, 8.6f, 24f), new Vector3(13f, 1.4f, 2.2f), redWood);
        CreateBox("Gate_Roof", parent, new Vector3(0f, 10.1f, 24f), new Vector3(16f, 1.6f, 5.2f), darkRoof);
        CreateBox("Gate_Plaque_Gold", parent, new Vector3(0f, 8.6f, 22.8f), new Vector3(4.2f, 1.0f, 0.25f), goldTrim);

        for (int z = -14; z <= 14; z += 14)
        {
            CreateBox($"Banner_L_{z}", parent, new Vector3(-5.2f, 2.6f, z), new Vector3(0.25f, 5.2f, 0.25f), redWood);
            CreateBox($"Flag_L_{z}", parent, new Vector3(-4.5f, 4.1f, z), new Vector3(1.3f, 1.8f, 0.08f), goldTrim);
            CreateBox($"Banner_R_{z}", parent, new Vector3(5.2f, 2.6f, z), new Vector3(0.25f, 5.2f, 0.25f), redWood);
            CreateBox($"Flag_R_{z}", parent, new Vector3(4.5f, 4.1f, z), new Vector3(1.3f, 1.8f, 0.08f), goldTrim);
        }
    }

    private static GameObject BuildHumanoidUnit(string name, Vector3 pos, string armorMatName, Color armorColor, string trimMatName, Color trimColor, float scale, out Transform weaponShaft, out Transform weaponBlade, out Light forgeLight)
    {
        GameObject root = new GameObject(name);
        root.transform.position = pos;

        GameObject modelRoot = new GameObject("ModelRoot");
        modelRoot.transform.SetParent(root.transform);
        modelRoot.transform.localPosition = Vector3.zero;
        modelRoot.transform.localScale = Vector3.one * scale;

        Material armorMat = GetOrCreatePersistentMat(armorMatName, armorColor, 0.45f, 0.55f);
        Material trimMat = GetOrCreatePersistentMat(trimMatName, trimColor, 0.65f, 0.65f);
        Material skinMat = GetOrCreatePersistentMat("Mat_Skin", new Color(0.84f, 0.68f, 0.55f), 0f, 0.25f);
        Material steelMat = GetOrCreatePersistentMat("Mat_SteelBlade", new Color(0.75f, 0.78f, 0.82f), 0.85f, 0.8f);

        CreatePrimitiveChild(PrimitiveType.Capsule, "Torso_Armor", modelRoot.transform, new Vector3(0f, 1.05f, 0f), new Vector3(0.62f, 0.58f, 0.42f), armorMat);
        CreatePrimitiveChild(PrimitiveType.Cube, "Shoulder_L", modelRoot.transform, new Vector3(-0.44f, 1.38f, 0f), new Vector3(0.32f, 0.22f, 0.36f), trimMat);
        CreatePrimitiveChild(PrimitiveType.Cube, "Shoulder_R", modelRoot.transform, new Vector3(0.44f, 1.38f, 0f), new Vector3(0.32f, 0.22f, 0.36f), trimMat);
        CreatePrimitiveChild(PrimitiveType.Sphere, "Head", modelRoot.transform, new Vector3(0f, 1.72f, 0f), new Vector3(0.38f, 0.42f, 0.38f), skinMat);
        CreatePrimitiveChild(PrimitiveType.Cylinder, "Helmet", modelRoot.transform, new Vector3(0f, 1.88f, 0f), new Vector3(0.42f, 0.14f, 0.42f), trimMat);
        CreatePrimitiveChild(PrimitiveType.Cube, "Plume", modelRoot.transform, new Vector3(0f, 2.08f, -0.14f), new Vector3(0.08f, 0.35f, 0.25f), armorMat);
        CreatePrimitiveChild(PrimitiveType.Capsule, "Leg_L", modelRoot.transform, new Vector3(-0.18f, 0.42f, 0f), new Vector3(0.22f, 0.42f, 0.22f), armorMat);
        CreatePrimitiveChild(PrimitiveType.Capsule, "Leg_R", modelRoot.transform, new Vector3(0.18f, 0.42f, 0f), new Vector3(0.22f, 0.42f, 0.22f), armorMat);

        GameObject shaftObj = CreatePrimitiveChild(PrimitiveType.Cylinder, "Weapon_Shaft", modelRoot.transform, new Vector3(0.48f, 1.15f, 0.35f), new Vector3(0.06f, 1.1f, 0.06f), trimMat, Quaternion.Euler(25f, 0f, 0f));
        GameObject bladeObj = CreatePrimitiveChild(PrimitiveType.Cube, "Weapon_Blade", modelRoot.transform, new Vector3(0.48f, 2.05f, 0.78f), new Vector3(0.07f, 0.65f, 0.18f), steelMat, Quaternion.Euler(25f, 0f, 0f));

        forgeLight = bladeObj.AddComponent<Light>();
        forgeLight.type = LightType.Point;
        forgeLight.range = 4.5f;
        forgeLight.enabled = false;

        weaponShaft = shaftObj.transform;
        weaponBlade = bladeObj.transform;
        return root;
    }

    private static GameObject BuildClanStatue(Vector3 pos)
    {
        GameObject statue = new GameObject("ClanStatue_HuLao");
        statue.transform.position = pos;

        Material stone = GetOrCreatePersistentMat("Mat_StatueStone", new Color(0.55f, 0.52f, 0.46f), 0.2f, 0.3f);
        Material gold = GetOrCreatePersistentMat("Mat_GoldTrim", new Color(0.92f, 0.72f, 0.18f), 0.8f, 0.75f);

        CreateBox("Pedestal", statue.transform, new Vector3(0f, 0.75f, 0f), new Vector3(4.0f, 1.5f, 4.0f), stone);
        CreateBox("Pillar", statue.transform, new Vector3(0f, 3.0f, 0f), new Vector3(1.6f, 3.4f, 1.6f), stone);
        CreatePrimitiveChild(PrimitiveType.Sphere, "Dragon_Emblem", statue.transform, new Vector3(0f, 5.2f, 0f), new Vector3(1.6f, 1.6f, 1.6f), gold);

        BoxCollider col = statue.AddComponent<BoxCollider>();
        col.center = new Vector3(0f, 2.5f, 0f);
        col.size = new Vector3(4.0f, 5.5f, 4.0f);

        CharacterStats st = statue.AddComponent<CharacterStats>();
        st.unitName = "Patung Gerbang Hu Lao";
        st.teamId = 1;
        st.maxHp = 3500f; st.currentHp = 3500f;
        st.defense = 12f;

        statue.AddComponent<ClanStatueObjective>();
        return statue;
    }

    private static void CreateBox(string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name;
        g.transform.SetParent(parent);
        g.transform.localPosition = localPos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = mat;
    }

    private static GameObject CreatePrimitiveChild(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat, Quaternion? rot = null)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        g.name = name;
        g.transform.SetParent(parent);
        g.transform.localPosition = localPos;
        g.transform.localRotation = rot ?? Quaternion.identity;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        Collider c = g.GetComponent<Collider>();
        if (c != null) Object.DestroyImmediate(c);
        return g;
    }

    private static HudManager3KO BuildAndroidHud(CharacterStats pStats, PlayerController3KO pCtrl, SkillSystem3KO pSkill, GenshinOrbitCamera orbitCam, ClanStatueObjective warObj, GameManager3KO gm)
    {
        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<StandaloneInputModule>();

        GameObject canvasObj = new GameObject("Canvas_HUD_3KO");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        Font font = GetSafeFont();
        HudManager3KO hud = canvasObj.AddComponent<HudManager3KO>();
        hud.gameManager = gm;
        hud.playerStats = pStats;
        hud.playerController = pCtrl;
        hud.skillSystem = pSkill;
        hud.warStatue = warObj;

        // 1. Touch Camera Zone (Kanan)
        GameObject camZoneObj = CreateUiPanel("TouchCameraZone", canvasObj.transform, new Vector2(0.38f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero, new Color(0, 0, 0, 0));
        TouchCameraZone camZone = camZoneObj.AddComponent<TouchCameraZone>();
        camZone.orbitCamera = orbitCam;

        // 2. Status Panel Kiri Atas
        GameObject topLeft = CreateUiPanel("Panel_Status", canvasObj.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(30, -30), new Vector2(560, 168), new Color(0.10f, 0.08f, 0.06f, 0.84f));
        SetPivot(topLeft, new Vector2(0, 1));
        hud.infoHeaderText = CreateUiText("InfoText", topLeft.transform, new Vector2(18, -12), new Vector2(520, 62), font, 21, Color.white, TextAnchor.UpperLeft);

        hud.hpFill = CreateBar("HP_Bar", topLeft.transform, new Vector2(18, -82), new Vector2(515, 22), new Color(0.82f, 0.16f, 0.14f));
        hud.mpFill = CreateBar("MP_Bar", topLeft.transform, new Vector2(18, -110), new Vector2(515, 18), new Color(0.16f, 0.48f, 0.88f));
        hud.expFill = CreateBar("EXP_Bar", topLeft.transform, new Vector2(18, -136), new Vector2(515, 12), new Color(0.92f, 0.72f, 0.16f));

        // 3. Status Total War Tengah Atas
        GameObject warPanel = CreateUiPanel("Panel_TotalWar", canvasObj.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -25), new Vector2(540, 52), new Color(0.16f, 0.07f, 0.06f, 0.84f));
        SetPivot(warPanel, new Vector2(0.5f, 1));
        hud.warStatusText = CreateUiText("WarStatus", warPanel.transform, Vector2.zero, new Vector2(520, 48), font, 22, new Color(1f, 0.86f, 0.32f), TextAnchor.MiddleCenter);

        GameObject bannerObj = CreateUiPanel("Panel_Banner", canvasObj.transform, new Vector2(0.5f, 0.78f), new Vector2(0.5f, 0.78f), Vector2.zero, new Vector2(960, 64), new Color(0, 0, 0, 0));
        hud.bannerText = CreateUiText("BannerText", bannerObj.transform, Vector2.zero, new Vector2(940, 60), font, 28, new Color(1f, 0.9f, 0.25f), TextAnchor.MiddleCenter);

        // 4. Tombol Kanan Atas: Ganti Job, Auto-Battle, Tempa Senjata, Perintah Prajurit
        hud.switchJobButton = CreateButton("Btn_SwitchJob", canvasObj.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-110, -55), new Vector2(175, 56), new Color(0.55f, 0.36f, 0.12f, 0.9f), "Ganti Job", font, 20);
        hud.autoBattleButton = CreateButton("Btn_AutoBattle", canvasObj.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-298, -55), new Vector2(175, 56), new Color(0.16f, 0.48f, 0.26f, 0.9f), "Auto-Battle", font, 20);
        hud.forgeWeaponButton = CreateButton("Btn_Forge", canvasObj.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-486, -55), new Vector2(175, 56), new Color(0.68f, 0.28f, 0.10f, 0.9f), "Tempa +0", font, 20);
        hud.forgeBtnLabel = hud.forgeWeaponButton.GetComponentInChildren<Text>();

        hud.soldierAttackButton = CreateButton("Btn_SolAttack", canvasObj.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-110, -122), new Vector2(175, 48), new Color(0.62f, 0.18f, 0.16f, 0.88f), "Soldier: Serang", font, 18);
        hud.soldierDefendButton = CreateButton("Btn_SolDefend", canvasObj.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-298, -122), new Vector2(175, 48), new Color(0.20f, 0.38f, 0.62f, 0.88f), "Soldier: Jaga", font, 18);
        hud.soldierFollowButton = CreateButton("Btn_SolFollow", canvasObj.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-486, -122), new Vector2(175, 48), new Color(0.32f, 0.32f, 0.32f, 0.88f), "Soldier: Ikut", font, 18);

        // 5. Potion HP & MP (Kiri Tengah Bawah)
        hud.hpPotButton = CreateButton("Btn_HpPot", canvasObj.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(415, 110), new Vector2(104, 104), new Color(0.70f, 0.14f, 0.14f, 0.9f), "HP Pot\n(5)", font, 18);
        hud.hpPotLabel = hud.hpPotButton.GetComponentInChildren<Text>();
        hud.mpPotButton = CreateButton("Btn_MpPot", canvasObj.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(532, 110), new Vector2(104, 104), new Color(0.14f, 0.42f, 0.78f, 0.9f), "MP Pot\n(5)", font, 18);
        hud.mpPotLabel = hud.mpPotButton.GetComponentInChildren<Text>();

        // 6. Virtual Joystick Kiri Bawah
        GameObject joyBg = CreateUiPanel("Joystick_BG", canvasObj.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(205, 205), new Vector2(250, 250), new Color(0.12f, 0.10f, 0.08f, 0.50f));
        GameObject joyHandle = CreateUiPanel("Joystick_Handle", joyBg.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(105, 105), new Color(0.88f, 0.72f, 0.30f, 0.84f));
        VirtualJoystick joy = joyBg.AddComponent<VirtualJoystick>();
        joy.background = joyBg.GetComponent<RectTransform>();
        joy.handle = joyHandle.GetComponent<RectTransform>();
        pCtrl.joystick = joy;

        // 7. Tombol Serang, Dash, Jump & 6 Skill Kanan Bawah
        hud.basicAttackButton = CreateButton("Btn_Attack", canvasObj.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-150, 155), new Vector2(175, 175), new Color(0.75f, 0.18f, 0.14f, 0.92f), "SERANG", font, 28);
        hud.sprintButton = CreateButton("Btn_Sprint", canvasObj.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-130, 325), new Vector2(115, 115), new Color(0.25f, 0.52f, 0.72f, 0.88f), "DASH", font, 22);
        hud.jumpButton = CreateButton("Btn_Jump", canvasObj.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-265, 345), new Vector2(105, 105), new Color(0.28f, 0.58f, 0.34f, 0.88f), "LOMPAT", font, 20);

        Vector2[] skillOffsets = {
            new Vector2(-340, 120),
            new Vector2(-465, 120),
            new Vector2(-590, 120),
            new Vector2(-390, 245),
            new Vector2(-515, 245),
            new Vector2(-640, 245)
        };

        for (int i = 0; i < 6; i++)
        {
            Color btnCol = (i == 5) ? new Color(0.76f, 0.50f, 0.08f, 0.94f) : new Color(0.22f, 0.16f, 0.12f, 0.90f);
            Button btn = CreateButton($"Btn_Skill_{i + 1}", canvasObj.transform, new Vector2(1, 0), new Vector2(1, 0), skillOffsets[i], new Vector2(112, 112), btnCol, $"S{i + 1}", font, 19);
            hud.skillButtons[i] = btn;
            hud.skillButtonLabels[i] = btn.GetComponentInChildren<Text>();

            GameObject cdObj = new GameObject("CD_Overlay");
            cdObj.transform.SetParent(btn.transform, false);
            RectTransform cdRt = cdObj.AddComponent<RectTransform>();
            cdRt.anchorMin = Vector2.zero; cdRt.anchorMax = Vector2.one;
            cdRt.offsetMin = Vector2.zero; cdRt.offsetMax = Vector2.zero;
            Image cdImg = cdObj.AddComponent<Image>();
            cdImg.color = new Color(0f, 0f, 0f, 0.65f);
            cdImg.type = Image.Type.Filled;
            cdImg.fillMethod = Image.FillMethod.Vertical;
            cdImg.fillAmount = 0f;
            cdImg.raycastTarget = false;
            hud.skillCooldownOverlays[i] = cdImg;
        }

        hud.RefreshJobLabels();
        return hud;
    }

    private static GameObject CreateUiPanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;
        Image img = go.AddComponent<Image>();
        img.color = color;
        return go;
    }

    private static void SetPivot(GameObject go, Vector2 pivot)
    {
        go.GetComponent<RectTransform>().pivot = pivot;
    }

    private static Text CreateUiText(string name, Transform parent, Vector2 pos, Vector2 size, Font font, int fontSize, Color color, TextAnchor align)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        if (align == TextAnchor.MiddleCenter)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
        }
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Text t = go.AddComponent<Text>();
        t.font = font;
        t.fontSize = fontSize;
        t.color = color;
        t.alignment = align;
        t.raycastTarget = false;
        return t;
    }

    private static Image CreateBar(string name, Transform parent, Vector2 pos, Vector2 size, Color fillColor)
    {
        GameObject bg = CreateUiPanel(name + "_BG", parent, new Vector2(0, 1), new Vector2(0, 1), pos, size, new Color(0.05f, 0.05f, 0.05f, 0.9f));
        SetPivot(bg, new Vector2(0, 1));
        GameObject fillObj = new GameObject(name + "_Fill");
        fillObj.transform.SetParent(bg.transform, false);
        RectTransform rt = fillObj.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        Image img = fillObj.AddComponent<Image>();
        img.color = fillColor;
        img.type = Image.Type.Filled;
        img.fillMethod = Image.FillMethod.Horizontal;
        img.fillAmount = 1f;
        return img;
    }

    private static Button CreateButton(string name, Transform parent, Vector2 aMin, Vector2 aMax, Vector2 pos, Vector2 size, Color color, string label, Font font, int fontSize)
    {
        GameObject go = CreateUiPanel(name, parent, aMin, aMax, pos, size, color);
        Button btn = go.AddComponent<Button>();
        Text txt = CreateUiText("Label", go.transform, Vector2.zero, size, font, fontSize, Color.white, TextAnchor.MiddleCenter);
        txt.text = label;
        txt.fontStyle = FontStyle.Bold;
        return btn;
    }
}
#endif
