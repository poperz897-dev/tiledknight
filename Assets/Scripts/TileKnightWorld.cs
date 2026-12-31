using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Shows the map, holds the camera at TiltedKnight's angle and draws the menu.
/// </summary>
[ExecuteAlways]
[DisallowMultipleComponent]
public sealed class TileKnightWorld : MonoBehaviour
{
    // TiltedKnight's camera: 44 degree pitch, 22 degree vertical field of view.
    const float TiltedPitch = 44f;
    const float FieldOfView = 22f;

    public bool showPaint = true;
    public bool straightDown = false;
    public bool showPlants = true;
    public bool showCharacter = false;

    bool menuOpen = true;
    float zoom = 1f;
    // Tiles the camera frames at zoom 1. Drag or use WASD to see the rest of the map.
    const float ViewTiles = 20f;
    Vector3 focus;
    GameObject tiles, paint, blades;
    Material material, tileMaterial, bladeMaterial;
    GameObject plants, clumps, character, characterShadow;
    Material paintMaterial, plantMaterial, clumpMaterial, characterMaterial;
    List<TileKnightPlants.Spot> plan;
    bool builtStraightDown;

    // Press Play in any scene, even an empty one, and the map is there.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EnsureExists()
    {
        if (FindObjectOfType<TileKnightWorld>() == null)
            new GameObject("TileKnight World").AddComponent<TileKnightWorld>();
    }

    void OnEnable()
    {
        // Remove the floor saved by the previous version of this project.
        Transform old = transform.Find("Generated Floor");
        if (old != null) Remove(old.gameObject);

        Shader shader = Resources.Load<Shader>("TileFlat");
        if (shader == null)
        {
            Debug.LogError("Assets/Resources/TileFlat.shader is missing.");
            return;
        }
        material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        Texture2D atlas = Resources.Load<Texture2D>("tile_atlas");
        tileMaterial = new Material(shader) { hideFlags = HideFlags.HideAndDontSave, mainTexture = atlas };
        // Smooth the edges of the map.
        QualitySettings.antiAliasing = 8;
        tiles = CreatePart("Tiles", TileKnightMesh.Tiles());
        paint = CreatePart("Green Paint", TileKnightMesh.Paint());
        tiles.GetComponent<MeshRenderer>().sharedMaterial = tileMaterial;
        paintMaterial = new Material(shader) { hideFlags = HideFlags.HideAndDontSave, mainTexture = Resources.Load<Texture2D>("floor_paint") };
        paint.GetComponent<MeshRenderer>().sharedMaterial = paintMaterial;

        if (Camera.main == null && Application.isPlaying)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<Camera>();
        }
        Shader bladeShader = Resources.Load<Shader>("TileBlades");
        bladeMaterial = new Material(bladeShader) { hideFlags = HideFlags.HideAndDontSave };
        bladeMaterial.mainTexture = Resources.Load<Texture2D>("grass_atlas");
        if (TileKnightSettings.PlaceGrass)
        {
            blades = CreatePart("Grass", TileKnightGrass.Mesh());
            blades.GetComponent<MeshRenderer>().sharedMaterial = bladeMaterial;
        }
        BuildPlants();
        Apply();
    }

    void BuildPlants()
    {
        if (!TileKnightSettings.PlacePlants) return;
        Shader shader = Resources.Load<Shader>("TileBlades");
        Texture2D atlas = Resources.Load<Texture2D>("floor_atlas");
        // Draw order: flat plants, then the character's shadow, clumps, character.
        plantMaterial = new Material(shader) { hideFlags = HideFlags.HideAndDontSave, mainTexture = atlas, renderQueue = 3000 };
        clumpMaterial = new Material(Resources.Load<Shader>("TileSway")) { hideFlags = HideFlags.HideAndDontSave, mainTexture = atlas, renderQueue = 3002 };
        clumpMaterial.SetFloat("_Sway", TileKnightSettings.WindSway);
        characterMaterial = new Material(shader) { hideFlags = HideFlags.HideAndDontSave, mainTexture = Resources.Load<Texture2D>("creature_berry_brute"), renderQueue = 3003 };
        TextAsset busy = Resources.Load<TextAsset>("floor_busy");
        TileKnightPlants.Busy = busy != null ? busy.bytes : null;
        plan = TileKnightPlants.Plan();
        plants = CreatePart("Plants", TileKnightPlants.Flat(plan));
        plants.GetComponent<MeshRenderer>().sharedMaterial = plantMaterial;
        characterShadow = CreatePart("Character Shadow", TileKnightPlants.CharacterShadow());
        characterShadow.GetComponent<MeshRenderer>().sharedMaterial = plantMaterial;
        BuildStanding();
    }

    // Standing sprites face the camera, so they are rebuilt when the view changes.
    void BuildStanding()
    {
        DestroyPart(clumps);
        DestroyPart(character);
        Vector3 up = Quaternion.Euler(straightDown ? 90f : TiltedPitch, 0f, 0f) * Vector3.up;
        clumps = CreatePart("Clumps", TileKnightPlants.Standing(plan, up));
        clumps.GetComponent<MeshRenderer>().sharedMaterial = clumpMaterial;
        character = CreatePart("Raspberry", TileKnightPlants.Character(up));
        character.GetComponent<MeshRenderer>().sharedMaterial = characterMaterial;
        builtStraightDown = straightDown;
    }

    void OnDisable()
    {
        DestroyPart(tiles);
        DestroyPart(paint);
        DestroyPart(blades);
        DestroyPart(plants);
        DestroyPart(clumps);
        DestroyPart(character);
        DestroyPart(characterShadow);
        foreach (Material m in new[] { paintMaterial, plantMaterial, clumpMaterial, characterMaterial })
            if (m != null) Remove(m);
        if (bladeMaterial != null) Remove(bladeMaterial);
        if (material != null) Remove(material);
        if (tileMaterial != null) Remove(tileMaterial);
    }

    void LateUpdate()
    {
        Apply();
    }

    GameObject CreatePart(string partName, TileKnightMesh.Data data)
    {
        Mesh mesh = new Mesh { name = partName, hideFlags = HideFlags.HideAndDontSave };
        // Allows more than 65,535 points, needed for bigger maps.
        mesh.indexFormat = IndexFormat.UInt32;
        mesh.SetVertices(data.Vertices);
        Color32[] colours = data.Colors.ToArray();
        // Keep the colours exact if the project is switched to Linear colour space.
        if (QualitySettings.activeColorSpace == ColorSpace.Linear)
            for (int i = 0; i < colours.Length; i++) colours[i] = ((Color)colours[i]).linear;
        mesh.colors32 = colours;
        mesh.SetUVs(0, data.Uvs);
        mesh.SetTriangles(data.Triangles, 0);
        mesh.RecalculateBounds();

        GameObject part = new GameObject(partName) { hideFlags = HideFlags.DontSave };
        part.transform.SetParent(transform, false);
        part.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer meshRenderer = part.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = material;
        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
        return part;
    }

    static void DestroyPart(GameObject part)
    {
        if (part == null) return;
        Remove(part.GetComponent<MeshFilter>().sharedMesh);
        Remove(part);
    }

    static void Remove(Object target)
    {
        if (Application.isPlaying) Destroy(target);
        else DestroyImmediate(target);
    }

    void Apply()
    {
        if (paint != null) paint.SetActive(showPaint);
        // The grass is part of the paint.
        if (blades != null) blades.SetActive(showPaint);
        if (plan != null)
        {
            if (builtStraightDown != straightDown) BuildStanding();
            plants.SetActive(showPaint && showPlants);
            clumps.SetActive(showPaint && showPlants);
            character.SetActive(showCharacter);
            characterShadow.SetActive(showCharacter);
        }

        Camera view = Camera.main;
        if (view == null) return;
        view.orthographic = false;
        view.fieldOfView = FieldOfView;
        view.clearFlags = CameraClearFlags.SolidColor;
        view.backgroundColor = Color.black;
        view.nearClipPlane = 0.1f;
        view.farClipPlane = 2000f;
        view.allowHDR = false;
        view.allowMSAA = true;

        Quaternion rotation = Quaternion.Euler(straightDown ? 90f : TiltedPitch, 0f, 0f);
        view.transform.rotation = rotation;
        view.transform.position = focus + rotation * Vector3.back * (FitDistance(rotation, view.aspect) * zoom);
    }

    // Smallest distance at which every corner of the map is on screen.
    static float FitDistance(Quaternion rotation, float aspect)
    {
        float tan = Mathf.Tan(FieldOfView * 0.5f * Mathf.Deg2Rad);
        Vector3 up = rotation * Vector3.up, forward = rotation * Vector3.forward;
        float halfX = Mathf.Min(ViewTiles, TileKnightMesh.Width) * TileKnightMesh.TileSize * 0.5f;
        float halfZ = Mathf.Min(ViewTiles, TileKnightMesh.Length) * TileKnightMesh.TileSize * 0.5f;
        float distance = 0f;

        for (int i = 0; i < 8; i++)
        {
            Vector3 corner = new Vector3(
                (i & 1) == 0 ? -halfX : halfX,
                (i & 2) == 0 ? TileKnightMesh.PaintThickness : -TileKnightMesh.Layers * TileKnightMesh.TileSize,
                (i & 4) == 0 ? -halfZ : halfZ);
            float needed = Mathf.Max(
                Mathf.Abs(corner.x) / (tan * aspect),
                Mathf.Abs(Vector3.Dot(corner, up)) / tan) - Vector3.Dot(corner, forward);
            distance = Mathf.Max(distance, needed);
        }
        return distance * 1.06f;
    }

    // Moves the view over the map, stopping at its edges.
    void Pan(float x, float z)
    {
        float halfX = TileKnightMesh.Width * 0.5f, halfZ = TileKnightMesh.Length * 0.5f;
        focus.x = Mathf.Clamp(focus.x + x, -halfX, halfX);
        focus.z = Mathf.Clamp(focus.z + z, -halfZ, halfZ);
    }

    void OnGUI()
    {
        Event e = Event.current;
        if (Application.isPlaying)
        {
            if (e.type == EventType.KeyDown)
            {
                if (e.keyCode == KeyCode.Tab) { menuOpen = !menuOpen; e.Use(); }
                else if (e.keyCode == KeyCode.P) { showPaint = !showPaint; e.Use(); }
                else if (e.keyCode == KeyCode.T) { straightDown = !straightDown; e.Use(); }
                else if (e.keyCode == KeyCode.G) { showPlants = !showPlants; e.Use(); }
                else if (e.keyCode == KeyCode.R) { showCharacter = !showCharacter; e.Use(); }
                else if (e.keyCode == KeyCode.W) { Pan(0f, zoom); e.Use(); }
                else if (e.keyCode == KeyCode.S) { Pan(0f, -zoom); e.Use(); }
                else if (e.keyCode == KeyCode.A) { Pan(-zoom, 0f); e.Use(); }
                else if (e.keyCode == KeyCode.D) { Pan(zoom, 0f); e.Use(); }
            }
            else if (e.type == EventType.MouseDrag)
            {
                float perPixel = ViewTiles * zoom * 1.3f / Screen.width;
                Pan(-e.delta.x * perPixel, e.delta.y * perPixel);
                e.Use();
            }
            else if (e.type == EventType.ScrollWheel)
            {
                zoom = Mathf.Clamp(zoom * (1f + e.delta.y * 0.03f), 0.25f, 6f);
                e.Use();
            }
        }

        float scale = Mathf.Max(1f, Screen.height / 720f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        if (!menuOpen)
        {
            if (GUI.Button(new Rect(10, 10, 90, 28), "Menu")) menuOpen = true;
            return;
        }

        GUILayout.BeginArea(new Rect(10, 10, 210, 215), GUI.skin.box);
        GUILayout.Label("Menu (Tab)");
        showPaint = GUILayout.Toggle(showPaint, " Green paint (P)");
        straightDown = GUILayout.Toggle(straightDown, " Straight top-down (T)");
        showPlants = GUILayout.Toggle(showPlants, " Plants (G)");
        showCharacter = GUILayout.Toggle(showCharacter, " Raspberry (R)");
        GUILayout.Label("Wheel: zoom, drag/WASD: move");
        if (GUILayout.Button("Reset view")) { zoom = 1f; straightDown = false; focus = Vector3.zero; }
        if (GUILayout.Button("Hide menu")) menuOpen = false;
        GUILayout.EndArea();
    }
}
