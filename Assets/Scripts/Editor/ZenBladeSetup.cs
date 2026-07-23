using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using System.IO;

public class ZenBladeSetup : EditorWindow
{
    [MenuItem("ZenBlade/Setup Project")]
    public static void SetupProject()
    {
        Debug.Log("=== Memulai Setup Otomatis Proyek ZenBlade AR (Sprite-Based) ===");

        // 1. Pastikan folder-folder Assets ada
        CreateFolderIfMissing("Assets/Scripts");
        CreateFolderIfMissing("Assets/Prefabs");
        CreateFolderIfMissing("Assets/Scenes");
        CreateFolderIfMissing("Assets/Materials");
        CreateFolderIfMissing("Assets/Sprites");

        // Force import folder Sprites agar Unity mendeteksi gambar yang dihasilkan process_images.py
        AssetDatabase.Refresh();

        // Konfigurasi semua gambar PNG di folder Sprites menjadi tipe Sprite (2D and UI)
        ConfigureSprites();

        // 2. Buat Materials
        Material trailMat = CreateTrailMaterial("Assets/Materials/TrailMat.mat", new Color(1f, 0.35f, 0f));
        
        // 3. Buat BioSlice Prefab (Hologram Info Nutrisi)
        GameObject bioSliceObj = new GameObject("BioSliceInfo");
        TextMesh textMesh = bioSliceObj.AddComponent<TextMesh>();
        textMesh.characterSize = 0.1f;
        textMesh.fontSize = 48;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.color = Color.yellow;
        bioSliceObj.AddComponent<BioSliceUI>();
        GameObject bioSlicePrefab = SaveAsPrefab(bioSliceObj, "Assets/Prefabs/BioSliceInfo.prefab");

        // 4. Buat Sliced Halves Prefabs (Bagian buah setengah yang terbelah)
        GameObject slicedWatermelonPrefab = CreateSlicedHalfPrefab("watermelon", Color.red);
        GameObject slicedApplePrefab = CreateSlicedHalfPrefab("apple", Color.white);
        GameObject slicedOrangePrefab = CreateSlicedHalfPrefab("orange", new Color(1f, 0.8f, 0.5f));

        // 4b. Buat Juice Particle Prefabs untuk tiap buah (Cipratan jus berwarna-warni!)
        GameObject watermelonJuicePrefab = CreateJuiceParticlePrefab("Watermelon", new Color(0.9f, 0.05f, 0.2f));
        GameObject appleJuicePrefab     = CreateJuiceParticlePrefab("Apple",      new Color(0.9f, 0.95f, 0.9f));
        GameObject orangeJuicePrefab    = CreateJuiceParticlePrefab("Orange",     new Color(1f, 0.55f, 0f));
        GameObject bombExplosionPrefab  = CreateExplosionParticlePrefab();

        // 5. Buat Fruit & Bomb Prefabs Utama menggunakan Sprite
        GameObject watermelonPrefab = CreateFruitPrefab("Watermelon", "watermelon_whole", slicedWatermelonPrefab, bioSlicePrefab, watermelonJuicePrefab, Color.red, "Vitamin C +10! Hidrasi!", 15);
        GameObject applePrefab = CreateFruitPrefab("Apple", "apple_whole", slicedApplePrefab, bioSlicePrefab, appleJuicePrefab, Color.white, "Serat +5! Kesehatan Jantung!", 10);
        GameObject orangePrefab = CreateFruitPrefab("Orange", "orange_whole", slicedOrangePrefab, bioSlicePrefab, orangeJuicePrefab, Color.yellow, "Vitamin C +15! Imunitas!", 20);
        GameObject bombPrefab = CreateBombPrefab("Bomb", "bomb_whole", bioSlicePrefab, bombExplosionPrefab);

        // Buat Start Fruit Prefab (Buah start menggunakan sprite semangka)
        GameObject startFruitPrefab = CreateFruitPrefab("StartFruit", "watermelon_whole", slicedWatermelonPrefab, bioSlicePrefab, watermelonJuicePrefab, Color.red, "SIAP BERMAIN!", 0);

        // 6. Buat Scene Baru dan Konfigurasi Game Objects
        var scene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.DefaultGameObjects, UnityEditor.SceneManagement.NewSceneMode.Single);
        
        // Dapatkan Kamera Utama
        Camera mainCam = Camera.main;
        mainCam.orthographic = true;
        mainCam.orthographicSize = 5f;
        mainCam.transform.position = new Vector3(0, 0, -10);
        mainCam.clearFlags = CameraClearFlags.SolidColor;
        mainCam.backgroundColor = Color.black; // hitam saat belum tersambung
        mainCam.gameObject.AddComponent<CameraShake>(); // Efek getar gempa bumi

        // 7a. Background Dunia Virtual (Virtual Dojo Background)
        // Quad diletakkan paling belakang (Z=9.5) agar terlihat saat piksel webcam bernilai hijau menjadi transparan
        GameObject virtualBgQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        virtualBgQuad.name = "VirtualBackground";
        virtualBgQuad.transform.position = new Vector3(0f, 0f, 9.5f);
        virtualBgQuad.transform.localScale = new Vector3(18f, 10f, 1f);
        
        Material virtualBgMat = new Material(Shader.Find("Unlit/Texture"));
        virtualBgMat.name = "VirtualBgMaterial";
        
        // Load custom virtual background dojo yang sudah di-generate
        Texture2D vBgTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/virtual_dojo_bg.jpg");
        if (vBgTex != null)
        {
            virtualBgMat.mainTexture = vBgTex;
        }
        else
        {
            virtualBgMat.color = new Color(0.06f, 0.08f, 0.1f); // Fallback color
        }
        
        Renderer virtualBgRenderer = virtualBgQuad.GetComponent<Renderer>();
        virtualBgRenderer.material = virtualBgMat;
        virtualBgRenderer.sortingOrder = -15; // Paling belakang
        DestroyImmediate(virtualBgQuad.GetComponent<MeshCollider>());

        // 7b. Background Webcam: World-Space Quad (dengan Custom ChromaKey Shader)
        // Quad diletakkan di depan virtual background (Z=9)
        GameObject bgQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        bgQuad.name = "WebcamBackground";
        bgQuad.transform.position = new Vector3(0f, 0f, 9f);
        bgQuad.transform.localScale = new Vector3(18f, 10f, 1f);
        
        // Buat material ChromaKey agar bisa mendeteksi warna hijau dan menjadikannya transparan
        Shader chromaShader = Shader.Find("Custom/ChromaKey");
        Material bgMat = new Material(chromaShader != null ? chromaShader : Shader.Find("Unlit/Texture"));
        bgMat.name = "WebcamBgMaterial";
        
        // Set default parameter agar green screen langsung aktif dengan baik
        if (chromaShader != null)
        {
            bgMat.SetColor("_KeyColor", new Color(0.0f, 1.0f, 0.0f, 1.0f));
            bgMat.SetFloat("_Similarity", 0.4f);
            bgMat.SetFloat("_Smoothness", 0.08f);
            bgMat.SetFloat("_Spill", 0.2f);
        }
        
        Renderer bgRenderer = bgQuad.GetComponent<Renderer>();
        bgRenderer.material = bgMat;
        bgRenderer.sortingOrder = -10; // Di depan virtual background, di belakang buah
        DestroyImmediate(bgQuad.GetComponent<MeshCollider>());
        
        RawImage rawImage = null;



        // === PARTIKEL BACKGROUND MEWAH (Ambient Magical Dust) ===
        GameObject bgParticlesObj = new GameObject("AmbientSparkles");
        bgParticlesObj.transform.position = new Vector3(0, -6f, 2f); // Melayang di depan video, di belakang buah
        ParticleSystem bgPS = bgParticlesObj.AddComponent<ParticleSystem>();
        
        var bgMain = bgPS.main;
        bgMain.loop = true;
        bgMain.playOnAwake = true;
        bgMain.duration = 5f;
        bgMain.startLifetime = new ParticleSystem.MinMaxCurve(5f, 9f);
        bgMain.startSpeed = new ParticleSystem.MinMaxCurve(0.4f, 1.2f);
        bgMain.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.2f);
        // Campuran warna cyan es lembut dan emas lembut transparan
        bgMain.startColor = new ParticleSystem.MinMaxGradient(new Color(0.5f, 0.85f, 1f, 0.25f), new Color(1f, 0.85f, 0.5f, 0.2f));
        bgMain.maxParticles = 60;
        bgMain.simulationSpace = ParticleSystemSimulationSpace.World;
        
        var bgEmission = bgPS.emission;
        bgEmission.rateOverTime = 6; // Terus memancar pelan
        
        var bgShape = bgPS.shape;
        bgShape.shapeType = ParticleSystemShapeType.Box;
        bgShape.scale = new Vector3(14f, 1f, 1f); // Sebar selebar layar
        
        // Buat partikel melayang perlahan ke atas (seperti debu ajaib)
        var bgVelocity = bgPS.velocityOverLifetime;
        bgVelocity.enabled = true;
        bgVelocity.y = new ParticleSystem.MinMaxCurve(0.5f, 1.5f);
        bgVelocity.x = new ParticleSystem.MinMaxCurve(-0.2f, 0.2f); // Sedikit bergeser kiri-kanan
        
        var bgParticleRenderer = bgParticlesObj.GetComponent<ParticleSystemRenderer>();
        Shader bgShader = Shader.Find("Mobile/Particles/Additive") ?? Shader.Find("Sprites/Default");
        bgParticleRenderer.material = new Material(bgShader);
        bgParticleRenderer.material.color = Color.white;
        bgParticleRenderer.sortingOrder = -5; // Di belakang gameplay (0) tapi di depan webcam (-10)

        // Buat UI Canvas (untuk HUD, Skor, Menu - Overlay di atas segalanya)

        GameObject canvasObj = new GameObject("UICanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10; // Gambar terakhir (di atas game)
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        // UI Panel - Start Menu
        GameObject startMenuObj = new GameObject("StartMenuPanel");
        startMenuObj.transform.SetParent(canvasObj.transform, false);
        RectTransform startMenuRect = startMenuObj.AddComponent<RectTransform>();
        startMenuRect.anchorMin = Vector2.zero;
        startMenuRect.anchorMax = Vector2.one;
        startMenuRect.sizeDelta = Vector2.zero;

        // Text Start Menu Title - BESAR dan DRAMATIS
        GameObject menuTitleObj = new GameObject("TitleText");
        menuTitleObj.transform.SetParent(startMenuObj.transform, false);
        Text titleText = menuTitleObj.AddComponent<Text>();
        titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        titleText.fontSize = 54;
        titleText.text = "⚡ ZENBLADE AR ⚡\n<size=28>SPATIAL FRUIT MASTER</size>";
        titleText.supportRichText = true;
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.color = new Color(0.3f, 0.85f, 1f); // Biru neon terang
        Outline outlineTitle = menuTitleObj.AddComponent<Outline>();
        outlineTitle.effectColor = new Color(0f, 0.2f, 0.8f, 1f); // Outline biru gelap
        outlineTitle.effectDistance = new Vector2(3f, -3f);
        Shadow shadowTitle = menuTitleObj.AddComponent<Shadow>();
        shadowTitle.effectColor = new Color(0f, 0f, 0f, 0.8f);
        shadowTitle.effectDistance = new Vector2(4f, -4f);
        RectTransform titleRect = menuTitleObj.GetComponent<RectTransform>();
        titleRect.anchoredPosition = new Vector2(0, 160);
        titleRect.sizeDelta = new Vector2(700, 220);

        // Text Start Menu Instructions
        GameObject menuInstructionsObj = new GameObject("InstructionText");
        menuInstructionsObj.transform.SetParent(startMenuObj.transform, false);
        Text instrText = menuInstructionsObj.AddComponent<Text>();
        instrText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        instrText.fontSize = 24;
        instrText.text = "Tebas buah 'START' di layar menggunakan tangan Anda\n(pastikan ar_bridge.py berjalan)";
        instrText.alignment = TextAnchor.MiddleCenter;
        instrText.color = Color.yellow;
        menuInstructionsObj.AddComponent<Outline>().effectColor = Color.black;
        RectTransform instrRect = menuInstructionsObj.GetComponent<RectTransform>();
        instrRect.anchoredPosition = new Vector2(0, -100);
        instrRect.sizeDelta = new Vector2(600, 100);

        // Text Start Menu Highscore
        GameObject menuHighscoreObj = new GameObject("HighscoreText");
        menuHighscoreObj.transform.SetParent(startMenuObj.transform, false);
        Text highText = menuHighscoreObj.AddComponent<Text>();
        highText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        highText.fontSize = 24;
        highText.text = "Highscore: 0";
        highText.alignment = TextAnchor.MiddleCenter;
        highText.color = Color.green;
        menuHighscoreObj.AddComponent<Outline>().effectColor = Color.black;
        RectTransform highRect = menuHighscoreObj.GetComponent<RectTransform>();
        highRect.anchoredPosition = new Vector2(0, 50);
        highRect.sizeDelta = new Vector2(400, 50);

        // UI Panel - Playing UI
        GameObject playingUIObj = new GameObject("PlayingUI");
        playingUIObj.transform.SetParent(canvasObj.transform, false);
        RectTransform playingRect = playingUIObj.AddComponent<RectTransform>();
        playingRect.anchorMin = Vector2.zero;
        playingRect.anchorMax = Vector2.one;
        playingRect.sizeDelta = Vector2.zero;

        // Text Score (Top-Left)
        GameObject scoreTextObj = new GameObject("ScoreText");
        scoreTextObj.transform.SetParent(playingUIObj.transform, false);
        Text scoreTxt = scoreTextObj.AddComponent<Text>();
        scoreTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        scoreTxt.fontSize = 28;
        scoreTxt.text = "Skor: 0";
        scoreTxt.alignment = TextAnchor.MiddleLeft;
        scoreTxt.color = Color.white;
        scoreTextObj.AddComponent<Outline>().effectColor = Color.black;
        RectTransform scoreRect = scoreTextObj.GetComponent<RectTransform>();
        scoreRect.anchorMin = new Vector2(0, 1);
        scoreRect.anchorMax = new Vector2(0, 1);
        scoreRect.pivot = new Vector2(0, 1);
        scoreRect.anchoredPosition = new Vector2(20, -20);
        scoreRect.sizeDelta = new Vector2(200, 50);

        // Text Lives (Top-Right)
        GameObject livesTextObj = new GameObject("LivesText");
        livesTextObj.transform.SetParent(playingUIObj.transform, false);
        Text livesTxt = livesTextObj.AddComponent<Text>();
        livesTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        livesTxt.fontSize = 28;
        livesTxt.text = "Nyawa: 3";
        livesTxt.alignment = TextAnchor.MiddleRight;
        livesTxt.color = Color.red;
        livesTextObj.AddComponent<Outline>().effectColor = Color.black;
        RectTransform livesRect = livesTextObj.GetComponent<RectTransform>();
        livesRect.anchorMin = new Vector2(1, 1);
        livesRect.anchorMax = new Vector2(1, 1);
        livesRect.pivot = new Vector2(1, 1);
        livesRect.anchoredPosition = new Vector2(-20, -20);
        livesRect.sizeDelta = new Vector2(200, 50);

        // UI Panel - Game Over UI
        GameObject gameOverUIObj = new GameObject("GameOverUI");
        gameOverUIObj.transform.SetParent(canvasObj.transform, false);
        RectTransform gameOverRect = gameOverUIObj.AddComponent<RectTransform>();
        gameOverRect.anchorMin = Vector2.zero;
        gameOverRect.anchorMax = Vector2.one;
        gameOverRect.sizeDelta = Vector2.zero;

        // Text Game Over Title
        GameObject goTitleObj = new GameObject("GameOverTitleText");
        goTitleObj.transform.SetParent(gameOverUIObj.transform, false);
        Text goTitleText = goTitleObj.AddComponent<Text>();
        goTitleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        goTitleText.fontSize = 48;
        goTitleText.text = "GAME OVER";
        goTitleText.alignment = TextAnchor.MiddleCenter;
        goTitleText.color = Color.red;
        goTitleObj.AddComponent<Outline>().effectColor = Color.black;
        RectTransform goTitleRect = goTitleObj.GetComponent<RectTransform>();
        goTitleRect.anchoredPosition = new Vector2(0, 100);
        goTitleRect.sizeDelta = new Vector2(400, 100);

        // Text Game Over Final Score
        GameObject goScoreObj = new GameObject("GameOverScoreText");
        goScoreObj.transform.SetParent(gameOverUIObj.transform, false);
        Text goScoreText = goScoreObj.AddComponent<Text>();
        goScoreText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        goScoreText.fontSize = 32;
        goScoreText.text = "Skor Anda: 0";
        goScoreText.alignment = TextAnchor.MiddleCenter;
        goScoreText.color = Color.white;
        goScoreObj.AddComponent<Outline>().effectColor = Color.black;
        RectTransform goScoreRect = goScoreObj.GetComponent<RectTransform>();
        goScoreRect.anchoredPosition = new Vector2(0, 0);
        goScoreRect.sizeDelta = new Vector2(400, 50);

        // Text Game Over Restart Instruction
        GameObject goRestartObj = new GameObject("GameOverRestartText");
        goRestartObj.transform.SetParent(gameOverUIObj.transform, false);
        Text goRestartText = goRestartObj.AddComponent<Text>();
        goRestartText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        goRestartText.fontSize = 20;
        goRestartText.text = "Kembali ke menu dalam 3 detik...";
        goRestartText.alignment = TextAnchor.MiddleCenter;
        goRestartText.color = Color.gray;
        goRestartObj.AddComponent<Outline>().effectColor = Color.black;
        RectTransform goRestartRect = goRestartObj.GetComponent<RectTransform>();
        goRestartRect.anchoredPosition = new Vector2(0, -100);
        goRestartRect.sizeDelta = new Vector2(500, 50);

        // Text Game Over — HIGHSCORE (sebelumnya tidak pernah dibuat!)
        GameObject goHighscoreObj = new GameObject("GameOverHighscoreText");
        goHighscoreObj.transform.SetParent(gameOverUIObj.transform, false);
        Text goHighscoreText = goHighscoreObj.AddComponent<Text>();
        goHighscoreText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        goHighscoreText.fontSize = 24;
        goHighscoreText.text = "Highscore: 0";
        goHighscoreText.alignment = TextAnchor.MiddleCenter;
        goHighscoreText.color = new Color(1f, 0.85f, 0f); // Emas
        goHighscoreObj.AddComponent<Outline>().effectColor = Color.black;
        RectTransform goHsRect = goHighscoreObj.GetComponent<RectTransform>();
        goHsRect.anchoredPosition = new Vector2(0, -50);
        goHsRect.sizeDelta = new Vector2(400, 50);

        // Text NEW RECORD! (sebelumnya tidak pernah dibuat!)
        GameObject goNewRecordObj = new GameObject("NewRecordText");
        goNewRecordObj.transform.SetParent(gameOverUIObj.transform, false);
        Text goNewRecordText = goNewRecordObj.AddComponent<Text>();
        goNewRecordText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        goNewRecordText.fontSize = 36;
        goNewRecordText.text = "🏆 REKOR BARU! 🏆";
        goNewRecordText.alignment = TextAnchor.MiddleCenter;
        goNewRecordText.color = Color.yellow;
        goNewRecordObj.AddComponent<Outline>().effectColor = new Color(0.6f, 0.4f, 0f);
        RectTransform goNrRect = goNewRecordObj.GetComponent<RectTransform>();
        goNrRect.anchoredPosition = new Vector2(0, 50);
        goNrRect.sizeDelta = new Vector2(500, 70);
        goNewRecordObj.SetActive(false);

        // 8. Buat Blade (Pedang Virtual) dengan DUAL TRAIL SYSTEM
        GameObject bladeObj = new GameObject("Blade");
        bladeObj.transform.position = Vector3.zero;
        CircleCollider2D bladeColl = bladeObj.AddComponent<CircleCollider2D>();
        bladeColl.radius = 2.0f; // Hitbox RAKSASA (2.0 unit) biar motong buah jadi gampang banget!
        bladeColl.isTrigger = true;

        // Material putih (unlit) untuk trail
        Material whiteCoreMat = new Material(Shader.Find("Sprites/Default"));
        whiteCoreMat.color = Color.white;
        AssetDatabase.CreateAsset(whiteCoreMat, "Assets/Materials/BladeCoreMat.mat");

        // === EFEK TRAIL SAJA (Tidak ada objek pedang, hanya cahaya memanjang) ===
        // Satu trail tebal dengan transparansi di ujung depan & belakang
        // sehingga terlihat seperti garis cahaya murni, bukan pedang.
        GameObject trailObj = new GameObject("BladeTrail");
        trailObj.transform.SetParent(bladeObj.transform);
        trailObj.transform.localPosition = Vector3.zero;
        TrailRenderer glowTrail = trailObj.AddComponent<TrailRenderer>();
        glowTrail.time = 1.5f;           // Trail bertahan lebih lama (1.5 detik), ekor memanjang indah
        glowTrail.startWidth = 0.6f;      // Lebar dikurangi agar terlihat lebih ramping dan tajam (0.6 unit)
        glowTrail.endWidth   = 0.0f;      // Menyempit tipis di ekor
        glowTrail.minVertexDistance = 0.03f;
        glowTrail.material = trailMat;    // Additive shader biru menyala

        // Gradient: alpha 0 di ujung depan → terang di tengah → fade ke 0 di ekor
        // Teknik ini membuat ujung tidak terlihat seperti ujung pedang
        // Gradient merah-oranye menyala (api) dari ujung → ekor
        Gradient glowGradient = new Gradient();
        glowGradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(new Color(1f,   1f,   0.85f), 0f),    // Putih-kuning panas di ujung
                new GradientColorKey(new Color(1f,   0.7f, 0.1f),  0.12f), // Oranye terang
                new GradientColorKey(new Color(1f,   0.35f, 0f),   0.4f),  // Merah-oranye membara
                new GradientColorKey(new Color(0.85f, 0.1f, 0f),   0.7f),  // Merah dalam
                new GradientColorKey(new Color(0.4f,  0f,   0f),   1f)     // Merah gelap menghilang
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(0.0f,  0.0f),   // Ujung depan = transparan
                new GradientAlphaKey(0.9f,  0.1f),   // Langsung terang setelah tip
                new GradientAlphaKey(1.0f,  0.3f),   // Puncak kecerahan
                new GradientAlphaKey(0.55f, 0.65f),  // Mulai memudar
                new GradientAlphaKey(0.0f,  1.0f)    // Ekor = transparan total
            }
        );
        glowTrail.colorGradient = glowGradient;

        AudioSource bladeAudio = bladeObj.AddComponent<AudioSource>();

        Blade bladeScript = bladeObj.AddComponent<Blade>();
        bladeScript.bladeCollider = bladeColl;
        bladeScript.audioSource = bladeAudio;
        // slashSplash akan di-assign setelah slashPS dibuat di bawah


        // === SPARKLE EMITTER di titik ujung trail (efek jari ajaib!) ===
        // Partikel kecil constant yang muncul di posisi jari
        GameObject sparkObj = new GameObject("BladeSparkle");
        sparkObj.transform.SetParent(bladeObj.transform);
        sparkObj.transform.localPosition = Vector3.zero;
        ParticleSystem sparkPS = sparkObj.AddComponent<ParticleSystem>();

        var sparkMain = sparkPS.main;
        sparkMain.loop = true;
        sparkMain.playOnAwake = true;
        sparkMain.duration = 1f;
        sparkMain.startLifetime = new ParticleSystem.MinMaxCurve(0.15f, 0.35f);
        sparkMain.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 2.5f);
        sparkMain.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.12f);
        sparkMain.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.55f, 0f), new Color(1f, 0.9f, 0.5f)); // Oranye → kuning
        sparkMain.gravityModifier = -0.3f; // Sedikit naik agar terlihat melayang
        sparkMain.maxParticles = 50;
        sparkMain.simulationSpace = ParticleSystemSimulationSpace.World;

        var sparkEmission = sparkPS.emission;
        sparkEmission.rateOverTime = 25; // Terus-menerus memancar

        var sparkShape = sparkPS.shape;
        sparkShape.shapeType = ParticleSystemShapeType.Circle;
        sparkShape.radius = 0.05f;

        var sparkSizeLife = sparkPS.sizeOverLifetime;
        sparkSizeLife.enabled = true;
        sparkSizeLife.size = new ParticleSystem.MinMaxCurve(1f,
            new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f)));

        Shader sparkShader = Shader.Find("Mobile/Particles/Additive") ?? Shader.Find("Sprites/Default");
        var sparkRenderer = sparkObj.GetComponent<ParticleSystemRenderer>();
        sparkRenderer.material = new Material(sparkShader);
        sparkRenderer.material.color = new Color(1f, 0.6f, 0f); // Oranye panas
        sparkRenderer.sortingOrder = 15;

        // === SLASH SPLASH: Percikan api menyemprot saat sabetan cepat ===
        GameObject slashObj = new GameObject("SlashSplash");
        slashObj.transform.SetParent(bladeObj.transform);
        slashObj.transform.localPosition = Vector3.zero;
        ParticleSystem slashPS = slashObj.AddComponent<ParticleSystem>();

        var slashMain = slashPS.main;
        slashMain.loop = false;
        slashMain.playOnAwake = false;
        slashMain.duration = 0.15f;
        slashMain.startLifetime  = new ParticleSystem.MinMaxCurve(0.08f, 0.22f);
        slashMain.startSpeed     = new ParticleSystem.MinMaxCurve(4f, 14f);
        slashMain.startSize      = new ParticleSystem.MinMaxCurve(0.06f, 0.22f);
        slashMain.gravityModifier = 0.4f;
        slashMain.maxParticles   = 120;
        slashMain.simulationSpace = ParticleSystemSimulationSpace.World;
        slashMain.startColor = new ParticleSystem.MinMaxGradient(
            new Color(1f, 0.95f, 0.6f),
            new Color(1f, 0.25f, 0f)
        );

        var slashEmission = slashPS.emission;
        slashEmission.enabled = true;
        slashEmission.rateOverTime = 0;
        slashEmission.SetBursts(new ParticleSystem.Burst[] {
            new ParticleSystem.Burst(0f, 20, 35)
        });

        var slashShape = slashPS.shape;
        slashShape.shapeType = ParticleSystemShapeType.Cone;
        slashShape.angle  = 65f;
        slashShape.radius = 0.05f;

        var slashSizeLife = slashPS.sizeOverLifetime;
        slashSizeLife.enabled = true;
        slashSizeLife.size = new ParticleSystem.MinMaxCurve(1f,
            new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.4f, 0.6f), new Keyframe(1f, 0f)));

        Shader slashShader = Shader.Find("Mobile/Particles/Additive") ?? Shader.Find("Sprites/Default");
        var slashRenderer = slashObj.GetComponent<ParticleSystemRenderer>();
        slashRenderer.material = new Material(slashShader);
        slashRenderer.material.color = Color.white;
        slashRenderer.sortingOrder = 16;
        // Wire ke Blade script agar bisa dipanggil saat sabetan
        bladeScript.slashSplash = slashPS;

        // 9. Buat Spawner
        GameObject spawnerObj = new GameObject("Spawner");
        Spawner spawnerScript = spawnerObj.AddComponent<Spawner>();
        spawnerScript.fruitPrefabs = new GameObject[] { watermelonPrefab, applePrefab, orangePrefab };
        spawnerScript.bombPrefab = bombPrefab;

        // 10. Buat Combo UI
        GameObject comboObj = new GameObject("ComboManager");
        ComboManager comboScript = comboObj.AddComponent<ComboManager>();

        // Combo Text (tengah bawah)
        GameObject comboTextObj = new GameObject("ComboText");
        comboTextObj.transform.SetParent(playingUIObj.transform, false);
        Text comboTxt = comboTextObj.AddComponent<Text>();
        comboTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        comboTxt.fontSize = 30;
        comboTxt.text = "";
        comboTxt.alignment = TextAnchor.MiddleCenter;
        comboTxt.color = Color.cyan;
        comboTextObj.AddComponent<Outline>().effectColor = Color.black;
        RectTransform comboTxtRect = comboTextObj.GetComponent<RectTransform>();
        comboTxtRect.anchorMin = new Vector2(0.5f, 0);
        comboTxtRect.anchorMax = new Vector2(0.5f, 0);
        comboTxtRect.pivot = new Vector2(0.5f, 0);
        comboTxtRect.anchoredPosition = new Vector2(0, 60);
        comboTxtRect.sizeDelta = new Vector2(400, 60);
        comboTextObj.SetActive(false);

        // Combo Multiplier Text (di bawah combo text)
        GameObject comboMultObj = new GameObject("ComboMultiplierText");
        comboMultObj.transform.SetParent(playingUIObj.transform, false);
        Text comboMultTxt = comboMultObj.AddComponent<Text>();
        comboMultTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        comboMultTxt.fontSize = 22;
        comboMultTxt.text = "";
        comboMultTxt.alignment = TextAnchor.MiddleCenter;
        comboMultTxt.color = Color.yellow;
        comboMultObj.AddComponent<Outline>().effectColor = Color.black;
        RectTransform comboMultRect = comboMultObj.GetComponent<RectTransform>();
        comboMultRect.anchorMin = new Vector2(0.5f, 0);
        comboMultRect.anchorMax = new Vector2(0.5f, 0);
        comboMultRect.pivot = new Vector2(0.5f, 0);
        comboMultRect.anchoredPosition = new Vector2(0, 30);
        comboMultRect.sizeDelta = new Vector2(400, 40);
        comboMultObj.SetActive(false);

        comboScript.comboText = comboTxt;
        comboScript.comboMultiplierText = comboMultTxt;

        // 11. Buat ScreenEffects Canvas (untuk flash efek layar)
        GameObject fxCanvasObj = new GameObject("FXCanvas");
        Canvas fxCanvas = fxCanvasObj.AddComponent<Canvas>();
        fxCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        fxCanvas.sortingOrder = 99; // Paling atas dari semua canvas
        fxCanvasObj.AddComponent<CanvasScaler>();

        // Flash Overlay (full screen transparan, untuk flash merah/hijau)
        GameObject flashObj = new GameObject("FlashOverlay");
        flashObj.transform.SetParent(fxCanvasObj.transform, false);
        Image flashImg = flashObj.AddComponent<Image>();
        flashImg.color = new Color(0, 0, 0, 0);
        flashImg.raycastTarget = false;
        RectTransform flashRect = flashObj.GetComponent<RectTransform>();
        flashRect.anchorMin = Vector2.zero;
        flashRect.anchorMax = Vector2.one;
        flashRect.sizeDelta = Vector2.zero;

        // Vignette Overlay
        GameObject vigObj = new GameObject("VignetteOverlay");
        vigObj.transform.SetParent(fxCanvasObj.transform, false);
        Image vigImg = vigObj.AddComponent<Image>();
        vigImg.color = new Color(0, 0, 0, 0);
        vigImg.raycastTarget = false;
        RectTransform vigRect = vigObj.GetComponent<RectTransform>();
        vigRect.anchorMin = Vector2.zero;
        vigRect.anchorMax = Vector2.one;
        vigRect.sizeDelta = Vector2.zero;

        // Pasang ScreenEffects ke FXCanvas
        ScreenEffects fxScript = fxCanvasObj.AddComponent<ScreenEffects>();
        fxScript.flashOverlay = flashImg;
        fxScript.vignetteOverlay = vigImg;

        // 12. Buat ScorePopup Prefab (Skor animasi terbang - World Space TextMesh)
        GameObject popupPrefabObj = new GameObject("ScorePopup");
        TextMesh popupTM = popupPrefabObj.AddComponent<TextMesh>();
        popupTM.characterSize = 0.16f;
        popupTM.fontSize = 48;
        popupTM.anchor = TextAnchor.MiddleCenter;
        popupTM.alignment = TextAlignment.Center;
        popupTM.color = Color.white;
        MeshRenderer popupMR = popupPrefabObj.GetComponent<MeshRenderer>();
        if (popupMR != null) popupMR.sortingOrder = 20; // Tampil di atas segalanya
        ScorePopup popupScript = popupPrefabObj.AddComponent<ScorePopup>();
        popupScript.textMesh = popupTM;
        GameObject scorePopupPrefab = SaveAsPrefab(popupPrefabObj, "Assets/Prefabs/ScorePopup.prefab");
        DestroyImmediate(popupPrefabObj);

        // 13. Buat GameManager + wire SEMUA field (termasuk yang sebelumnya tidak terhubung)
        GameObject gmObj = new GameObject("GameManager");
        GameManager gmScript = gmObj.AddComponent<GameManager>();
        gmScript.startMenuUI = startMenuObj;
        gmScript.gameOverUI  = gameOverUIObj;
        gmScript.playingUI   = playingUIObj;

        gmScript.scoreText            = scoreTxt;
        gmScript.livesText            = livesTxt;
        gmScript.highscoreText        = highText;
        gmScript.gameOverScoreText    = goScoreText;
        gmScript.gameOverHighscoreText = goHighscoreText;  // FIX: sebelumnya tidak pernah di-assign!
        gmScript.newRecordText        = goNewRecordText;   // FIX: sebelumnya tidak pernah di-assign!
        gmScript.scorePopupPrefab     = scorePopupPrefab;

        // MISS popup prefab (TextMesh world space — sama seperti ScorePopup)
        GameObject missPrefabObj = new GameObject("MissPopup");
        TextMesh missTM = missPrefabObj.AddComponent<TextMesh>();
        missTM.characterSize = 0.14f;
        missTM.fontSize      = 40;
        missTM.anchor        = TextAnchor.MiddleCenter;
        missTM.alignment     = TextAlignment.Center;
        missTM.text          = "MISS!";
        missTM.color         = new Color(1f, 0.3f, 0.3f);
        MeshRenderer missMR  = missPrefabObj.GetComponent<MeshRenderer>();
        if (missMR != null) missMR.sortingOrder = 20;
        ScorePopup missPopupScript = missPrefabObj.AddComponent<ScorePopup>();
        missPopupScript.textMesh  = missTM;
        missPopupScript.lifetime  = 0.7f;
        missPopupScript.floatSpeed = 2f;
        GameObject missPopupPrefab = SaveAsPrefab(missPrefabObj, "Assets/Prefabs/MissPopup.prefab");
        DestroyImmediate(missPrefabObj);
        gmScript.missPopupPrefab = missPopupPrefab;

        gmScript.spawner           = spawnerScript;
        gmScript.startFruitPrefab  = startFruitPrefab;

        // Spawnpoint buah start
        GameObject startFruitSpawnObj = new GameObject("StartFruitSpawnPoint");
        startFruitSpawnObj.transform.position = Vector3.zero;
        gmScript.startFruitSpawnPoint = startFruitSpawnObj.transform;

        // === Countdown 3-2-1-GO! ===
        // Teks countdown tengah layar (besar, dramatis)
        GameObject cdTextObj = new GameObject("CountdownText");
        cdTextObj.transform.SetParent(canvasObj.transform, false);
        Text cdTxt = cdTextObj.AddComponent<Text>();
        cdTxt.font      = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        cdTxt.fontSize  = 80;
        cdTxt.text      = "3";
        cdTxt.alignment = TextAnchor.MiddleCenter;
        cdTxt.color     = Color.white;
        Outline cdOutline = cdTextObj.AddComponent<Outline>();
        cdOutline.effectColor    = Color.black;
        cdOutline.effectDistance = new Vector2(3f, -3f);
        Shadow cdShadow = cdTextObj.AddComponent<Shadow>();
        cdShadow.effectColor    = new Color(0, 0, 0, 0.8f);
        cdShadow.effectDistance = new Vector2(5f, -5f);
        RectTransform cdRect = cdTextObj.GetComponent<RectTransform>();
        cdRect.anchorMin     = new Vector2(0.5f, 0.5f);
        cdRect.anchorMax     = new Vector2(0.5f, 0.5f);
        cdRect.anchoredPosition = Vector2.zero;
        cdRect.sizeDelta     = new Vector2(400, 200);
        cdTextObj.SetActive(false);

        GameObject cdControllerObj = new GameObject("CountdownController");
        CountdownController cdCtrl = cdControllerObj.AddComponent<CountdownController>();
        cdCtrl.countdownText = cdTxt;
        cdCtrl.gameManager   = gmScript;
        gmScript.countdownController = cdCtrl;

        // === Combo Announcer (AMAZING!, LEGENDARY! dll) ===
        GameObject announcerObj = new GameObject("AnnouncerText");
        announcerObj.transform.SetParent(canvasObj.transform, false);
        Text annTxt = announcerObj.AddComponent<Text>();
        annTxt.font      = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        annTxt.fontSize  = 62;
        annTxt.text      = "AMAZING!";
        annTxt.alignment = TextAnchor.MiddleCenter;
        annTxt.color     = Color.yellow;
        Outline annOutline = announcerObj.AddComponent<Outline>();
        annOutline.effectColor    = Color.black;
        annOutline.effectDistance = new Vector2(3f, -3f);
        Shadow annShadow = announcerObj.AddComponent<Shadow>();
        annShadow.effectColor    = new Color(0, 0, 0, 0.8f);
        annShadow.effectDistance = new Vector2(4f, -4f);
        RectTransform annRect = announcerObj.GetComponent<RectTransform>();
        annRect.anchorMin      = new Vector2(0.5f, 0.6f);
        annRect.anchorMax      = new Vector2(0.5f, 0.6f);
        annRect.anchoredPosition = Vector2.zero;
        annRect.sizeDelta      = new Vector2(700, 130);
        announcerObj.SetActive(false);
        comboScript.announcerText = annTxt;

        // === AudioManager (SFX Prosedural) ===
        GameObject audioMgrObj = new GameObject("AudioManager");
        audioMgrObj.AddComponent<AudioManager>();

        // 14. Hubungkan ARBridgeClient ke Kamera Utama
        ARBridgeClient arClient = mainCam.gameObject.AddComponent<ARBridgeClient>();
        arClient.webcamDisplay = null;        // Tidak pakai RawImage Canvas (selalu di atas 3D object)
        arClient.webcamRenderer = bgRenderer; // Pakai Quad world-space (di belakang buah)
        arClient.bladeController = bladeObj.transform;


        // 15. Simpan Scene ke Asset File
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainGame.unity");
        Debug.Log("=== Setup Scene 'MainGame' Berhasil Disimpan ===");

        // Tambahkan Scene ke Build Settings
        EditorBuildSettingsScene[] newScenes = new EditorBuildSettingsScene[1];
        newScenes[0] = new EditorBuildSettingsScene("Assets/Scenes/MainGame.unity", true);
        EditorBuildSettings.scenes = newScenes;
        Debug.Log("Scene 'MainGame' didaftarkan ke Build Settings.");

        // Bersihkan objek temp di editor
        DestroyImmediate(bioSliceObj);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Setup Sukses! 🎮", "ZenBlade AR berhasil dikonfigurasi BOMBASTIC!\n\n✅ Sistem Combo x10\n✅ Flash Efek Layar\n✅ Score Popup Animasi\n✅ Getaran Gempa Bumi\n✅ Buah Melayang Animasi\n\nJalankan ar_bridge.py lalu tekan PLAY!", "SIAP BERMAIN! 🗡️");
    }

    private static void CreateFolderIfMissing(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            string name = Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, name);
        }
    }

    private static Material CreateTrailMaterial(string path, Color color)
    {
        // Cari shader additive partikel agar trailnya menyala keren
        Shader additiveShader = Shader.Find("Mobile/Particles/Additive") ?? Shader.Find("Legacy Shaders/Particles/Additive") ?? Shader.Find("Sprites/Default");
        Material mat = new Material(additiveShader);
        mat.color = color;
        if (mat.HasProperty("_TintColor"))
        {
            mat.SetColor("_TintColor", color * 2.5f); // Naikkan intensitas warna agar bersinar (glow)
        }
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    private static void ConfigureSprites()
    {
        string spritesFolder = "Assets/Sprites";
        if (!Directory.Exists(spritesFolder)) return;

        string[] files = Directory.GetFiles(spritesFolder, "*.png");
        foreach (string file in files)
        {
            string assetPath = file.Replace("\\", "/");
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 800f; // Menghilangkan ukuran raksasa dengan PPU 800 (gambar 1024px jadi ~1.2 unit)
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.SaveAndReimport();
            }
        }
    }

    private static GameObject SaveAsPrefab(GameObject obj, string path)
    {
        return PrefabUtility.SaveAsPrefabAsset(obj, path);
    }

    private static GameObject CreateSlicedHalfPrefab(string spriteName, Color innerColor)
    {
        GameObject container = new GameObject(spriteName + "_Sliced");
        
        // Ambil asset Sprite hasil render AI
        Sprite halfSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Sprites/{spriteName}_half.png");

        // Buat potongan kiri (Rotasi normal)
        GameObject leftHalf = new GameObject("LeftHalf");
        leftHalf.transform.SetParent(container.transform);
        leftHalf.transform.localScale = Vector3.one;
        leftHalf.transform.localPosition = new Vector3(-0.4f, 0, 0);
        
        SpriteRenderer srLeft = leftHalf.AddComponent<SpriteRenderer>();
        srLeft.sprite = halfSprite;

        leftHalf.AddComponent<CircleCollider2D>().radius = 0.4f;
        leftHalf.AddComponent<Rigidbody2D>();

        // Buat potongan kanan (Flipped secara horizontal)
        GameObject rightHalf = new GameObject("RightHalf");
        rightHalf.transform.SetParent(container.transform);
        
        // Balikkan scale X menjadi negatif untuk mirroring sprite kanan
        rightHalf.transform.localScale = new Vector3(-1f, 1f, 1f);
        rightHalf.transform.localPosition = new Vector3(0.4f, 0, 0);

        SpriteRenderer srRight = rightHalf.AddComponent<SpriteRenderer>();
        srRight.sprite = halfSprite;

        rightHalf.AddComponent<CircleCollider2D>().radius = 0.4f;
        rightHalf.AddComponent<Rigidbody2D>();

        CreateFolderIfMissing("Assets/Prefabs");
        GameObject prefab = SaveAsPrefab(container, $"Assets/Prefabs/{spriteName}_Sliced.prefab");
        DestroyImmediate(container);
        return prefab;
    }

    private static GameObject CreateFruitPrefab(string name, string spriteFileName, GameObject slicedPrefab, GameObject bioSlicePrefab, GameObject juiceParticlePrefab, Color splashColor, string fact, int points)
    {
        GameObject fruitObj = new GameObject(name);
        fruitObj.transform.localScale = Vector3.one;

        Sprite fruitSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Sprites/{spriteFileName}.png");
        
        SpriteRenderer sr = fruitObj.AddComponent<SpriteRenderer>();
        sr.sprite = fruitSprite;

        CircleCollider2D coll = fruitObj.AddComponent<CircleCollider2D>();
        coll.radius = 0.5f;
        coll.isTrigger = true;

        Rigidbody2D rb = fruitObj.AddComponent<Rigidbody2D>();
        rb.gravityScale = 1.0f;

        Fruit fruitScript = fruitObj.AddComponent<Fruit>();
        fruitScript.type = Fruit.ObjectType.Fruit;
        fruitScript.fruitName = name;
        fruitScript.points = points;
        fruitScript.nutritionFact = fact;
        fruitScript.splashColor = splashColor;
        fruitScript.slicedPrefab = slicedPrefab;
        fruitScript.bioSlicePrefab = bioSlicePrefab;
        fruitScript.sliceParticlePrefab = juiceParticlePrefab;

        // Tambah animasi spin + pop-in elastic agar buah terasa hidup!
        fruitObj.AddComponent<FruitSpinAnimation>();

        GameObject prefab = SaveAsPrefab(fruitObj, $"Assets/Prefabs/{name}.prefab");
        DestroyImmediate(fruitObj);
        return prefab;
    }

    private static GameObject CreateBombPrefab(string name, string spriteFileName, GameObject bioSlicePrefab, GameObject explosionPrefab)
    {
        GameObject bombObj = new GameObject(name);
        bombObj.transform.localScale = Vector3.one;

        Sprite bombSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Sprites/{spriteFileName}.png");

        SpriteRenderer sr = bombObj.AddComponent<SpriteRenderer>();
        sr.sprite = bombSprite;

        CircleCollider2D coll = bombObj.AddComponent<CircleCollider2D>();
        coll.radius = 0.45f;
        coll.isTrigger = true;

        Rigidbody2D rb = bombObj.AddComponent<Rigidbody2D>();
        rb.gravityScale = 1.0f;

        Fruit fruitScript = bombObj.AddComponent<Fruit>();
        fruitScript.type = Fruit.ObjectType.Bomb;
        fruitScript.fruitName = name;
        fruitScript.points = 0;
        fruitScript.bioSlicePrefab = bioSlicePrefab;
        fruitScript.explosionParticlePrefab = explosionPrefab; // Ledakan orange blast!

        GameObject prefab = SaveAsPrefab(bombObj, $"Assets/Prefabs/{name}.prefab");
        DestroyImmediate(bombObj);
        return prefab;
    }

    // ===================================================================
    // JUICE PARTICLE: Cipratan jus berwarna-warni saat buah ditebas
    // ===================================================================
    private static GameObject CreateJuiceParticlePrefab(string fruitName, Color juiceColor)
    {
        GameObject obj = new GameObject(fruitName + "Juice");
        ParticleSystem ps = obj.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.loop = false;
        main.playOnAwake = true;
        main.duration = 0.5f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1.0f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 9f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.22f);
        main.startColor = new ParticleSystem.MinMaxGradient(juiceColor, Color.white);
        main.gravityModifier = 2.5f;
        main.maxParticles = 60;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        // Burst: semua partikel muncul sekaligus saat spawn (bukan bertahap)
        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] {
            new ParticleSystem.Burst(0f, 40, 60)
        });

        // Bentuk cipratan: lingkaran ke segala arah
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.15f;
        shape.radiusThickness = 0f;

        // Partikel mengecil seiring waktu (seperti tetesan yang jatuh)
        var sizeOverLife = ps.sizeOverLifetime;
        sizeOverLife.enabled = true;
        AnimationCurve sizeCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f));
        sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

        // Warna memudar di akhir
        var colorOverLife = ps.colorOverLifetime;
        colorOverLife.enabled = true;
        Gradient colorGrad = new Gradient();
        colorGrad.SetKeys(
            new GradientColorKey[] { new GradientColorKey(juiceColor, 0f), new GradientColorKey(juiceColor, 0.7f), new GradientColorKey(Color.white, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) }
        );
        colorOverLife.color = new ParticleSystem.MinMaxGradient(colorGrad);

        // Material additive agar terlihat menyala
        Shader additiveShader = Shader.Find("Mobile/Particles/Additive") ?? Shader.Find("Legacy Shaders/Particles/Additive") ?? Shader.Find("Sprites/Default");
        var renderer = obj.GetComponent<ParticleSystemRenderer>();
        renderer.material = new Material(additiveShader);
        renderer.material.color = juiceColor;
        renderer.sortingOrder = 10;

        CreateFolderIfMissing("Assets/Prefabs");
        GameObject prefab = SaveAsPrefab(obj, $"Assets/Prefabs/{fruitName}Juice.prefab");
        DestroyImmediate(obj);
        return prefab;
    }

    // ===================================================================
    // BOMB EXPLOSION: Ledakan api oranye-merah dramatis saat bom meledak
    // ===================================================================
    private static GameObject CreateExplosionParticlePrefab()
    {
        GameObject obj = new GameObject("BombExplosion");
        ParticleSystem ps = obj.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.loop = false;
        main.playOnAwake = true;
        main.duration = 0.6f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.9f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(4f, 12f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.2f, 0.6f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.3f, 0f), Color.yellow);
        main.gravityModifier = 0.5f;
        main.maxParticles = 80;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] {
            new ParticleSystem.Burst(0f, 60, 80)
        });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.3f;

        var sizeOverLife = ps.sizeOverLifetime;
        sizeOverLife.enabled = true;
        AnimationCurve sizeCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.4f, 1.5f), new Keyframe(1f, 0f));
        sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

        var colorOverLife = ps.colorOverLifetime;
        colorOverLife.enabled = true;
        Gradient grad = new Gradient();
        grad.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(Color.yellow, 0.15f),
                new GradientColorKey(new Color(1f, 0.3f, 0f), 0.5f),
                new GradientColorKey(new Color(0.3f, 0.3f, 0.3f), 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(1f, 0.5f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLife.color = new ParticleSystem.MinMaxGradient(grad);

        Shader additiveShader = Shader.Find("Mobile/Particles/Additive") ?? Shader.Find("Legacy Shaders/Particles/Additive") ?? Shader.Find("Sprites/Default");
        var renderer = obj.GetComponent<ParticleSystemRenderer>();
        renderer.material = new Material(additiveShader);
        renderer.material.color = new Color(1f, 0.4f, 0f);
        renderer.sortingOrder = 10;

        CreateFolderIfMissing("Assets/Prefabs");
        GameObject prefab = SaveAsPrefab(obj, "Assets/Prefabs/BombExplosion.prefab");
        DestroyImmediate(obj);
        return prefab;
    }
}
