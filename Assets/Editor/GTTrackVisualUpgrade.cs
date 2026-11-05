using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class GTTrackVisualUpgrade
{
    private const string ScenePath = "Assets/Scenes/CarScene2.unity";
    private const string RootName = "GT Track Visual Upgrade";
    private const string AssetRoot = "Assets/VisualUpgrade";
    private const string MaterialRoot = AssetRoot + "/Materials";

    [MenuItem("Tools/Showcase/Apply GT Track Visual Upgrade")]
    public static void ApplyUpgrade()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        EnsureFolders();

        var previousRoot = GameObject.Find(RootName);
        if (previousRoot != null)
        {
            Object.DestroyImmediate(previousRoot);
        }

        var root = new GameObject(RootName);
        var materials = CreateMaterials();

        UpgradeExistingSurfaces(materials);
        UpgradeLightingAndAtmosphere(materials);
        BuildPitComplex(root.transform, materials);
        BuildStartGantry(root.transform, materials);
        BuildStartingGrid(root.transform, materials);
        BuildFloodlights(root.transform, materials);
        BuildCircuitBoards(root.transform, materials);
        BuildLandscaping(root.transform, materials);
        UpgradeCameras();
        ConfigurePostProcessing();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("GT track visual upgrade applied successfully.");
    }

    [MenuItem("Tools/Showcase/Refine GT Track Visual Upgrade")]
    public static void RefineUpgrade()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var root = GameObject.Find(RootName);
        if (root == null)
        {
            ApplyUpgrade();
            return;
        }

        var materials = CreateMaterials();
        UpgradeExistingSurfaces(materials);
        UpgradeLightingAndAtmosphere(materials);
        RefinePitComplex(root.transform, materials);
        UpgradeCameras();
        ConfigurePostProcessing();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("GT track visual refinement applied successfully.");
    }

    private static void EnsureFolders()
    {
        EnsureFolder("Assets", "VisualUpgrade");
        EnsureFolder(AssetRoot, "Materials");
    }

    private static void EnsureFolder(string parent, string child)
    {
        var path = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder(parent, child);
        }
    }

    private static TrackMaterials CreateMaterials()
    {
        var grassTexture = CreateGrassTexture();
        var grass = CreateMaterial("Grass", new Color(0.055f, 0.18f, 0.075f), 0f, 0.03f);
        grass.SetTexture("_BaseMap", grassTexture);
        grass.SetTextureScale("_BaseMap", new Vector2(22f, 22f));

        var asphalt = CreateMaterial("Asphalt", new Color(0.035f, 0.043f, 0.052f), 0.08f, 0.28f);
        var concrete = CreateMaterial("Concrete", new Color(0.28f, 0.3f, 0.32f), 0.02f, 0.22f);
        var darkMetal = CreateMaterial("DarkMetal", new Color(0.025f, 0.035f, 0.048f), 0.75f, 0.68f);
        var carbon = CreateMaterial("Carbon", new Color(0.015f, 0.019f, 0.025f), 0.45f, 0.42f);
        var glass = CreateGlassMaterial();
        var white = CreateMaterial("RaceWhite", new Color(0.86f, 0.89f, 0.92f), 0.05f, 0.45f);
        var red = CreateMaterial("RaceRed", new Color(0.66f, 0.018f, 0.028f), 0.15f, 0.5f);
        var blue = CreateMaterial("RaceBlue", new Color(0.015f, 0.16f, 0.42f), 0.25f, 0.55f);
        var tire = CreateMaterial("TireRubber", new Color(0.012f, 0.014f, 0.017f), 0f, 0.12f);
        var foliage = CreateMaterial("Foliage", new Color(0.018f, 0.12f, 0.045f), 0f, 0.14f);
        var foliageLight = CreateMaterial("FoliageLight", new Color(0.04f, 0.22f, 0.07f), 0f, 0.12f);
        var bark = CreateMaterial("Bark", new Color(0.12f, 0.065f, 0.025f), 0f, 0.18f);
        var warmLight = CreateEmissionMaterial("WarmLight", new Color(1f, 0.48f, 0.14f), 5f);
        var coolLight = CreateEmissionMaterial("CoolLight", new Color(0.12f, 0.58f, 1f), 6f);
        var screen = CreateEmissionMaterial("CircuitScreen", new Color(0.03f, 0.7f, 1f), 4.5f);

        return new TrackMaterials
        {
            Grass = grass,
            Asphalt = asphalt,
            Concrete = concrete,
            DarkMetal = darkMetal,
            Carbon = carbon,
            Glass = glass,
            White = white,
            Red = red,
            Blue = blue,
            Tire = tire,
            Foliage = foliage,
            FoliageLight = foliageLight,
            Bark = bark,
            WarmLight = warmLight,
            CoolLight = coolLight,
            Screen = screen
        };
    }

    private static Texture2D CreateGrassTexture()
    {
        var path = AssetRoot + "/GrassDetail.asset";
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (texture == null)
        {
            texture = new Texture2D(256, 256, TextureFormat.RGB24, true)
            {
                name = "Grass Detail",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Trilinear,
                anisoLevel = 4
            };
            AssetDatabase.CreateAsset(texture, path);
        }

        var pixels = new Color[texture.width * texture.height];
        for (var y = 0; y < texture.height; y++)
        {
            for (var x = 0; x < texture.width; x++)
            {
                var large = Mathf.PerlinNoise(x * 0.035f + 11.2f, y * 0.035f + 4.7f);
                var fine = Mathf.PerlinNoise(x * 0.19f + 31.4f, y * 0.19f + 18.9f);
                var value = Mathf.Lerp(0.62f, 1.08f, large * 0.7f + fine * 0.3f);
                pixels[y * texture.width + x] = new Color(0.105f * value, 0.285f * value, 0.12f * value);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply(true, false);
        EditorUtility.SetDirty(texture);
        return texture;
    }

    private static Material CreateMaterial(string name, Color color, float metallic, float smoothness)
    {
        var path = $"{MaterialRoot}/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name };
            AssetDatabase.CreateAsset(material, path);
        }

        material.SetColor("_BaseColor", color);
        material.SetFloat("_Metallic", metallic);
        material.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material CreateEmissionMaterial(string name, Color color, float intensity)
    {
        var material = CreateMaterial(name, color, 0.1f, 0.6f);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", color * intensity);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material CreateGlassMaterial()
    {
        var material = CreateMaterial("PitGlass", new Color(0.025f, 0.14f, 0.2f, 0.58f), 0.2f, 0.92f);
        material.SetFloat("_Surface", 1f);
        material.SetFloat("_Blend", 0f);
        material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_ZWrite", 0f);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.renderQueue = 3000;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void UpgradeExistingSurfaces(TrackMaterials materials)
    {
        var floor = GameObject.Find("floor");
        if (floor != null && floor.TryGetComponent<Renderer>(out var floorRenderer))
        {
            floorRenderer.sharedMaterial = materials.Grass;
        }

        var track = GameObject.Find("track");
        if (track != null)
        {
            foreach (var renderer in track.GetComponentsInChildren<Renderer>(true))
            {
                renderer.sharedMaterial = materials.Asphalt;
            }
        }

        foreach (var renderer in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            var lowerName = renderer.gameObject.name.ToLowerInvariant();
            if (lowerName.Contains("barrier_concrete"))
            {
                renderer.sharedMaterial = materials.Concrete;
            }
            else if (lowerName.Contains("tyre_wall") || lowerName.Contains("tire_wall"))
            {
                renderer.sharedMaterial = materials.Tire;
            }
        }
    }

    private static void UpgradeLightingAndAtmosphere(TrackMaterials materials)
    {
        var lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None)
            .Where(light => light.type == LightType.Directional)
            .ToArray();

        if (lights.Length > 0)
        {
            var sun = lights[0];
            sun.color = new Color(1f, 0.92f, 0.82f);
            sun.intensity = 1.18f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.82f;
            sun.transform.rotation = Quaternion.Euler(48f, -118f, 0f);
            RenderSettings.sun = sun;
        }

        for (var i = 1; i < lights.Length; i++)
        {
            lights[i].intensity = 0.32f;
            lights[i].color = new Color(0.48f, 0.62f, 0.84f);
            lights[i].shadows = LightShadows.None;
        }

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.36f, 0.48f, 0.62f);
        RenderSettings.ambientEquatorColor = new Color(0.25f, 0.29f, 0.34f);
        RenderSettings.ambientGroundColor = new Color(0.1f, 0.13f, 0.12f);
        RenderSettings.ambientIntensity = 1.12f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.22f, 0.31f, 0.39f);
        RenderSettings.fogDensity = 0.0014f;

        var skyPath = MaterialRoot + "/RaceDaySky.mat";
        var sky = AssetDatabase.LoadAssetAtPath<Material>(skyPath);
        if (sky == null)
        {
            sky = new Material(Shader.Find("Skybox/Procedural")) { name = "Race Day Sky" };
            AssetDatabase.CreateAsset(sky, skyPath);
        }

        sky.SetFloat("_SunSize", 0.035f);
        sky.SetFloat("_SunSizeConvergence", 4f);
        sky.SetFloat("_AtmosphereThickness", 0.78f);
        sky.SetColor("_SkyTint", new Color(0.23f, 0.45f, 0.72f));
        sky.SetColor("_GroundColor", new Color(0.16f, 0.18f, 0.2f));
        sky.SetFloat("_Exposure", 1.15f);
        EditorUtility.SetDirty(sky);
        RenderSettings.skybox = sky;
    }

    private static void BuildPitComplex(Transform parent, TrackMaterials materials)
    {
        var complex = NewGroup("GT Pit Complex", parent);

        CreateBox("Pit Building", complex, new Vector3(18f, 3.2f, -18f), new Vector3(8f, 6.4f, 30f), materials.DarkMetal);
        CreateBox("Glass Facade", complex, new Vector3(13.85f, 3.9f, -18f), new Vector3(0.24f, 3.5f, 28.5f), materials.Glass);
        CreateBox("Roof Canopy", complex, new Vector3(16.5f, 6.55f, -18f), new Vector3(11f, 0.4f, 32f), materials.Carbon);
        CreateBox("Pit Wall", complex, new Vector3(9.8f, 0.9f, -18f), new Vector3(0.4f, 1.8f, 29f), materials.Concrete);

        for (var i = 0; i < 8; i++)
        {
            var z = -30.25f + i * 3.5f;
            CreateBox($"Garage {i + 1}", complex, new Vector3(13.65f, 2f, z), new Vector3(0.3f, 3.4f, 2.8f), i % 2 == 0 ? materials.Red : materials.Blue);
            CreateBox($"Garage Light {i + 1}", complex, new Vector3(13.42f, 4.3f, z), new Vector3(0.14f, 0.16f, 2.45f), i % 2 == 0 ? materials.WarmLight : materials.CoolLight);
        }

        AddWorldText("APEX GT PADDOCK", complex, new Vector3(13.55f, 5.6f, -18f), Quaternion.Euler(0f, -90f, 0f), 1.05f, Color.white);
    }

    private static void RefinePitComplex(Transform root, TrackMaterials materials)
    {
        SetTransform(root, "GT Pit Complex/Pit Building", new Vector3(18f, 3.2f, -18f), new Vector3(8f, 6.4f, 30f));
        SetTransform(root, "GT Pit Complex/Glass Facade", new Vector3(13.85f, 3.9f, -18f), new Vector3(0.24f, 3.5f, 28.5f));
        SetTransform(root, "GT Pit Complex/Roof Canopy", new Vector3(16.5f, 6.55f, -18f), new Vector3(11f, 0.4f, 32f));
        SetTransform(root, "GT Pit Complex/Pit Wall", new Vector3(9.8f, 0.9f, -18f), new Vector3(0.4f, 1.8f, 29f));

        for (var i = 0; i < 8; i++)
        {
            var z = -30.25f + i * 3.5f;
            SetTransform(root, $"GT Pit Complex/Garage {i + 1}", new Vector3(13.65f, 2f, z), new Vector3(0.3f, 3.4f, 2.8f));
            SetTransform(root, $"GT Pit Complex/Garage Light {i + 1}", new Vector3(13.42f, 4.3f, z), new Vector3(0.14f, 0.16f, 2.45f));
        }

        var label = root.Find("GT Pit Complex/APEX GT PADDOCK");
        if (label != null)
        {
            label.localPosition = new Vector3(13.55f, 5.6f, -18f);
            label.localScale = Vector3.one;
        }

        var complex = root.Find("GT Pit Complex");
        if (complex != null && complex.Find("Roof Identity Panel") == null)
        {
            CreateBox("Roof Identity Panel", complex, new Vector3(16.5f, 6.79f, -18f), new Vector3(8.5f, 0.08f, 14f), materials.Blue);
            CreateBox("Roof Center Stripe", complex, new Vector3(16.5f, 6.84f, -18f), new Vector3(1.1f, 0.05f, 13.2f), materials.White);
            for (var i = 0; i < 5; i++)
            {
                CreateBox($"Solar Panel {i + 1}", complex, new Vector3(16.5f, 6.86f, -12.8f - i * 2.6f), new Vector3(7.6f, 0.04f, 1.6f), materials.Screen);
            }
        }
    }

    private static void SetTransform(Transform root, string path, Vector3 position, Vector3 scale)
    {
        var target = root.Find(path);
        if (target == null) return;
        target.localPosition = position;
        target.localScale = scale;
    }

    private static void BuildStartGantry(Transform parent, TrackMaterials materials)
    {
        var gantry = NewGroup("Start Finish Gantry", parent);
        const float centerX = -5.3f;
        const float z = -1.5f;

        CreateBox("Left Tower", gantry, new Vector3(centerX - 7.5f, 3.4f, z), new Vector3(0.55f, 6.8f, 0.55f), materials.DarkMetal);
        CreateBox("Right Tower", gantry, new Vector3(centerX + 7.5f, 3.4f, z), new Vector3(0.55f, 6.8f, 0.55f), materials.DarkMetal);
        CreateBox("Main Beam", gantry, new Vector3(centerX, 6.25f, z), new Vector3(15.5f, 1.55f, 0.7f), materials.Carbon);
        CreateBox("Timing Screen", gantry, new Vector3(centerX, 6.25f, z - 0.38f), new Vector3(8f, 0.88f, 0.08f), materials.Screen);

        for (var i = 0; i < 12; i++)
        {
            var material = i % 2 == 0 ? materials.White : materials.Red;
            CreateBox($"Gantry Stripe {i}", gantry, new Vector3(centerX - 7.15f + i * 1.3f, 5.58f, z - 0.42f), new Vector3(0.8f, 0.12f, 0.09f), material);
        }

        AddWorldText("APEX MOTORSPORT", gantry, new Vector3(centerX, 6.16f, z - 0.46f), Quaternion.identity, 0.7f, Color.white);
    }

    private static void BuildStartingGrid(Transform parent, TrackMaterials materials)
    {
        var grid = NewGroup("Starting Grid Markings", parent);
        const float centerX = -5.3f;

        CreateBox("Start Line", grid, new Vector3(centerX, 0.035f, -2.3f), new Vector3(14f, 0.035f, 0.55f), materials.White);
        CreateBox("Lane Divider", grid, new Vector3(centerX, 0.03f, -14f), new Vector3(0.12f, 0.03f, 23f), materials.White);

        for (var i = 0; i < 6; i++)
        {
            var z = -5.2f - i * 3.4f;
            CreateGridSlot(grid, new Vector3(centerX - 3.5f, 0.04f, z), materials.White);
            CreateGridSlot(grid, new Vector3(centerX + 3.5f, 0.04f, z - 1.7f), materials.White);
        }
    }

    private static void CreateGridSlot(Transform parent, Vector3 center, Material material)
    {
        CreateBox("Grid L", parent, center + new Vector3(-1.4f, 0f, 0f), new Vector3(0.12f, 0.04f, 2.4f), material);
        CreateBox("Grid R", parent, center + new Vector3(1.4f, 0f, 0f), new Vector3(0.12f, 0.04f, 2.4f), material);
        CreateBox("Grid Rear", parent, center + new Vector3(0f, 0f, -1.15f), new Vector3(2.9f, 0.04f, 0.12f), material);
    }

    private static void BuildFloodlights(Transform parent, TrackMaterials materials)
    {
        var lights = NewGroup("Circuit Floodlights", parent);
        var positions = new[]
        {
            new Vector3(-42f, 0f, 14f), new Vector3(40f, 0f, 14f),
            new Vector3(-43f, 0f, -48f), new Vector3(43f, 0f, -48f),
            new Vector3(-38f, 0f, -82f), new Vector3(38f, 0f, -82f)
        };

        for (var i = 0; i < positions.Length; i++)
        {
            var tower = NewGroup($"Floodlight Tower {i + 1}", lights);
            tower.localPosition = positions[i];
            CreateCylinder("Mast", tower, new Vector3(0f, 8f, 0f), new Vector3(0.28f, 8f, 0.28f), materials.DarkMetal);
            CreateBox("Light Bar", tower, new Vector3(0f, 15.2f, 0f), new Vector3(4.4f, 1.2f, 0.45f), materials.DarkMetal);

            for (var lamp = -2; lamp <= 2; lamp++)
            {
                CreateBox($"Lamp {lamp + 3}", tower, new Vector3(lamp * 0.82f, 15.2f, -0.26f), new Vector3(0.58f, 0.72f, 0.08f), materials.WarmLight);
            }
        }
    }

    private static void BuildCircuitBoards(Transform parent, TrackMaterials materials)
    {
        var boards = NewGroup("GT Circuit Boards", parent);
        var boardData = new[]
        {
            (new Vector3(-28f, 1.6f, -4f), new Vector3(0.5f, 3.2f, 10f), 0f),
            (new Vector3(28f, 1.6f, -58f), new Vector3(0.5f, 3.2f, 12f), 0f),
            (new Vector3(-22f, 1.6f, -78f), new Vector3(12f, 3.2f, 0.5f), 0f),
            (new Vector3(31f, 1.6f, 6f), new Vector3(12f, 3.2f, 0.5f), 0f)
        };

        for (var i = 0; i < boardData.Length; i++)
        {
            var material = i % 3 == 0 ? materials.Red : i % 3 == 1 ? materials.Blue : materials.Carbon;
            CreateBox($"Circuit Board {i + 1}", boards, boardData[i].Item1, boardData[i].Item2, material);
        }

        AddWorldText("GT RACING", boards, new Vector3(-27.72f, 2f, -4f), Quaternion.Euler(0f, 90f, 0f), 1.15f, Color.white);
        AddWorldText("APEX // SPEED", boards, new Vector3(27.72f, 2f, -58f), Quaternion.Euler(0f, -90f, 0f), 1.05f, Color.white);
    }

    private static void BuildLandscaping(Transform parent, TrackMaterials materials)
    {
        var landscaping = NewGroup("Circuit Landscaping", parent);
        var index = 0;

        for (var z = -78f; z <= 16f; z += 8f)
        {
            CreateTree(landscaping, new Vector3(-46f, 0f, z), index++, materials);
            CreateTree(landscaping, new Vector3(46f, 0f, z + 3f), index++, materials);
        }

        for (var x = -34f; x <= 34f; x += 9f)
        {
            CreateTree(landscaping, new Vector3(x, 0f, -87f), index++, materials);
            if (x < -15f || x > 20f)
            {
                CreateTree(landscaping, new Vector3(x + 2f, 0f, 20f), index++, materials);
            }
        }
    }

    private static void CreateTree(Transform parent, Vector3 position, int index, TrackMaterials materials)
    {
        var tree = NewGroup($"Tree {index + 1}", parent);
        tree.localPosition = position;
        var height = 3.5f + (index % 4) * 0.45f;
        var crownScale = 2.2f + (index % 3) * 0.3f;
        CreateCylinder("Trunk", tree, new Vector3(0f, height * 0.42f, 0f), new Vector3(0.32f, height * 0.42f, 0.32f), materials.Bark);
        CreateSphere("Crown Lower", tree, new Vector3(0f, height, 0f), new Vector3(crownScale, crownScale * 0.85f, crownScale), index % 2 == 0 ? materials.Foliage : materials.FoliageLight);
        CreateSphere("Crown Upper", tree, new Vector3(0.35f, height + 1.25f, -0.2f), new Vector3(crownScale * 0.72f, crownScale * 0.7f, crownScale * 0.72f), materials.Foliage);
    }

    private static void UpgradeCameras()
    {
        var mainCamera = GameObject.Find("Main Camera");
        if (mainCamera != null && mainCamera.TryGetComponent<Camera>(out var overview))
        {
            overview.backgroundColor = new Color(0.08f, 0.12f, 0.16f);
            overview.allowHDR = true;
            overview.fieldOfView = 57f;
            var data = mainCamera.GetComponent<UniversalAdditionalCameraData>();
            if (data != null)
            {
                data.renderPostProcessing = false;
                data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            }
        }

        var chase = GameObject.Find("ChaseCam");
        if (chase != null && chase.TryGetComponent<Camera>(out var chaseCamera))
        {
            chase.transform.localPosition = new Vector3(0f, 3.4f, -7.6f);
            chase.transform.localRotation = Quaternion.Euler(15f, 0f, 0f);
            chaseCamera.fieldOfView = 72f;
            chaseCamera.backgroundColor = new Color(0.08f, 0.12f, 0.16f);
            chaseCamera.allowHDR = true;
            var data = chase.GetComponent<UniversalAdditionalCameraData>();
            if (data != null)
            {
                data.renderPostProcessing = true;
                data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            }
        }
    }

    private static void ConfigurePostProcessing()
    {
        var profilePath = AssetRoot + "/GTTrackVolumeProfile.asset";
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, profilePath);
        }

        if (!profile.TryGet(out Tonemapping tonemapping)) tonemapping = profile.Add<Tonemapping>();
        tonemapping.mode.Override(TonemappingMode.ACES);

        if (!profile.TryGet(out ColorAdjustments color)) color = profile.Add<ColorAdjustments>();
        color.postExposure.Override(0.58f);
        color.contrast.Override(8f);
        color.saturation.Override(10f);
        color.colorFilter.Override(new Color(1f, 0.985f, 0.96f));

        if (!profile.TryGet(out Bloom bloom)) bloom = profile.Add<Bloom>();
        bloom.threshold.Override(1.35f);
        bloom.intensity.Override(0.04f);
        bloom.scatter.Override(0.58f);

        if (!profile.TryGet(out Vignette vignette)) vignette = profile.Add<Vignette>();
        vignette.intensity.Override(0.08f);
        vignette.smoothness.Override(0.42f);

        var globalVolumeObject = GameObject.Find("Global Volume");
        if (globalVolumeObject == null)
        {
            globalVolumeObject = new GameObject("Global Volume");
        }

        var volume = globalVolumeObject.GetComponent<Volume>();
        if (volume == null) volume = globalVolumeObject.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 10f;
        volume.sharedProfile = profile;
        EditorUtility.SetDirty(profile);
    }

    private static Transform NewGroup(string name, Transform parent)
    {
        var group = new GameObject(name).transform;
        group.SetParent(parent, false);
        return group;
    }

    private static GameObject CreateBox(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        return CreatePrimitive(PrimitiveType.Cube, name, parent, position, scale, material);
    }

    private static GameObject CreateCylinder(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        return CreatePrimitive(PrimitiveType.Cylinder, name, parent, position, scale, material);
    }

    private static GameObject CreateSphere(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        return CreatePrimitive(PrimitiveType.Sphere, name, parent, position, scale, material);
    }

    private static GameObject CreatePrimitive(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        var gameObject = GameObject.CreatePrimitive(type);
        gameObject.name = name;
        gameObject.transform.SetParent(parent, false);
        gameObject.transform.localPosition = position;
        gameObject.transform.localScale = scale;

        var collider = gameObject.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);

        var renderer = gameObject.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.On;
        renderer.receiveShadows = true;
        return gameObject;
    }

    private static void AddWorldText(string text, Transform parent, Vector3 position, Quaternion rotation, float size, Color color)
    {
        var gameObject = new GameObject(text);
        gameObject.transform.SetParent(parent, false);
        gameObject.transform.localPosition = position;
        gameObject.transform.localRotation = rotation;

        var label = gameObject.AddComponent<TextMeshPro>();
        label.text = text;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        label.color = color;
        label.fontStyle = FontStyles.Bold | FontStyles.Italic;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.rectTransform.sizeDelta = new Vector2(18f, 2f);
    }

    private sealed class TrackMaterials
    {
        public Material Grass;
        public Material Asphalt;
        public Material Concrete;
        public Material DarkMetal;
        public Material Carbon;
        public Material Glass;
        public Material White;
        public Material Red;
        public Material Blue;
        public Material Tire;
        public Material Foliage;
        public Material FoliageLight;
        public Material Bark;
        public Material WarmLight;
        public Material CoolLight;
        public Material Screen;
    }
}
