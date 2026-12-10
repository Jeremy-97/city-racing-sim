using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class NorthHarborGrayboxBuilder
{
    private const string ScenePath = "Assets/Scenes/NorthHarborGraybox.unity";
    private const float TrackScale = 5f;

    [MenuItem("City Racing/Build North Harbor Graybox")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateTrack(scene);
        LapTimingGate timingGate = CreateTimingGate(scene);
        NorthHarborVehicleController car = CreateCar(scene);
        CreateCamera(scene, car.transform);
        CreateHud(scene, car, timingGate);
        CreateLighting();

        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = car.gameObject;
        Debug.Log("North Harbor graybox created. Track dimensions and handling still require in-editor measurement.");
    }

    private static void CreateTrack(Scene scene)
    {
        // Deliberately rough closed 12-corner loop; final route length is measured after grayboxing.
        Vector3[] points = {
            new(-180, 0, -100), new(-40, 0, -100), new(10, 0, -85), new(45, 0, -55),
            new(80, 0, -20), new(145, 0, 10), new(165, 0, 55), new(155, 0, 90),
            new(105, 0, 115), new(40, 0, 115), new(5, 0, 90), new(-35, 0, 75),
            new(-95, 0, 85), new(-145, 0, 60), new(-165, 0, 15), new(-150, 0, -35)
        };
        for (int i = 0; i < points.Length; i++)
            points[i] *= TrackScale;
        float halfWidth = 5f;
        Vector3[] vertices = new Vector3[points.Length * 2];
        int[] triangles = new int[points.Length * 6];
        for (int i = 0; i < points.Length; i++)
        {
            Vector3 tangent = (points[(i + 1) % points.Length] - points[(i - 1 + points.Length) % points.Length]).normalized;
            Vector3 side = Vector3.Cross(Vector3.up, tangent).normalized * halfWidth;
            vertices[i * 2] = points[i] - side;
            vertices[i * 2 + 1] = points[i] + side;
            int next = (i + 1) % points.Length;
            int t = i * 6, a = i * 2, b = a + 1, c = next * 2, d = c + 1;
            triangles[t] = a; triangles[t + 1] = c; triangles[t + 2] = b;
            triangles[t + 3] = b; triangles[t + 4] = c; triangles[t + 5] = d;
        }

        Mesh mesh = new Mesh { name = "North Harbor Graybox Road" };
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        System.IO.Directory.CreateDirectory("Assets/Generated");
        const string roadMeshPath = "Assets/Generated/NorthHarborGrayboxRoad.asset";
        if (AssetDatabase.LoadAssetAtPath<Mesh>(roadMeshPath) != null)
            AssetDatabase.DeleteAsset(roadMeshPath);
        AssetDatabase.CreateAsset(mesh, roadMeshPath);

        Material roadMaterial = CreateMaterial("NorthHarborRoad.mat", new Color(.22f, .24f, .22f));
        Material groundMaterial = CreateMaterial("NorthHarborGround.mat", new Color(.17f, .21f, .18f));
        GameObject road = new GameObject("North Harbor Loop - graybox road");
        SceneManager.MoveGameObjectToScene(road, scene);
        road.AddComponent<MeshFilter>().sharedMesh = mesh;
        road.AddComponent<MeshRenderer>().sharedMaterial = roadMaterial;
        road.AddComponent<MeshCollider>().sharedMesh = mesh;

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = new Vector3(0, -.12f, 0);
        ground.transform.localScale = new Vector3(200, 1, 140);
        ground.GetComponent<Renderer>().sharedMaterial = groundMaterial;
        SceneManager.MoveGameObjectToScene(ground, scene);
    }

    private static Material CreateMaterial(string fileName, Color color)
    {
        string path = "Assets/Generated/" + fileName;
        if (AssetDatabase.LoadAssetAtPath<Material>(path) != null)
            AssetDatabase.DeleteAsset(path);
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material material = new Material(shader) { color = color };
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static NorthHarborVehicleController CreateCar(Scene scene)
    {
        GameObject car = new GameObject("Player Car - RWD Prototype");
        SceneManager.MoveGameObjectToScene(car, scene);
        car.transform.SetPositionAndRotation(new Vector3(-193f * TrackScale, 1f, -100f * TrackScale), Quaternion.Euler(0f, 90f, 0f));
        Rigidbody body = car.AddComponent<Rigidbody>();
        body.mass = 1450f;
        BoxCollider chassis = car.AddComponent<BoxCollider>();
        chassis.center = new Vector3(0, .65f, 0);
        chassis.size = new Vector3(1.8f, .9f, 4.3f);
        GameObject bodyVisual = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bodyVisual.name = "Chassis Visual";
        bodyVisual.transform.SetParent(car.transform, false);
        bodyVisual.transform.localPosition = chassis.center;
        bodyVisual.transform.localScale = chassis.size;
        Object.DestroyImmediate(bodyVisual.GetComponent<Collider>());

        WheelCollider fl = CreateWheel(car.transform, "Front Left WheelCollider", new Vector3(-.78f, .33f, 1.22f));
        WheelCollider fr = CreateWheel(car.transform, "Front Right WheelCollider", new Vector3(.78f, .33f, 1.22f));
        WheelCollider rl = CreateWheel(car.transform, "Rear Left WheelCollider", new Vector3(-.78f, .33f, -1.22f));
        WheelCollider rr = CreateWheel(car.transform, "Rear Right WheelCollider", new Vector3(.78f, .33f, -1.22f));
        Transform flv = CreateWheelVisual(car.transform, "Front Left Tire", fl.transform.localPosition);
        Transform frv = CreateWheelVisual(car.transform, "Front Right Tire", fr.transform.localPosition);
        Transform rlv = CreateWheelVisual(car.transform, "Rear Left Tire", rl.transform.localPosition);
        Transform rrv = CreateWheelVisual(car.transform, "Rear Right Tire", rr.transform.localPosition);
        NorthHarborVehicleController controller = car.AddComponent<NorthHarborVehicleController>();
        SerializedObject serialized = new SerializedObject(controller);
        Assign(serialized, "frontLeft", fl); Assign(serialized, "frontRight", fr);
        Assign(serialized, "rearLeft", rl); Assign(serialized, "rearRight", rr);
        Assign(serialized, "frontLeftVisual", flv); Assign(serialized, "frontRightVisual", frv);
        Assign(serialized, "rearLeftVisual", rlv); Assign(serialized, "rearRightVisual", rrv);
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return controller;
    }

    private static WheelCollider CreateWheel(Transform parent, string name, Vector3 position)
    {
        GameObject wheel = new GameObject(name);
        wheel.transform.SetParent(parent, false);
        wheel.transform.localPosition = position;
        WheelCollider collider = wheel.AddComponent<WheelCollider>();
        collider.radius = .33f;
        collider.suspensionDistance = .22f;
        return collider;
    }

    private static Transform CreateWheelVisual(Transform parent, string name, Vector3 position)
    {
        GameObject tire = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        tire.name = name;
        tire.transform.SetParent(parent, false);
        tire.transform.localPosition = position;
        tire.transform.localRotation = Quaternion.Euler(0, 0, 90);
        tire.transform.localScale = new Vector3(.28f, .14f, .28f);
        Object.DestroyImmediate(tire.GetComponent<Collider>());
        return tire.transform;
    }

    private static void CreateCamera(Scene scene, Transform target)
    {
        GameObject cameraObject = new GameObject("Main Camera");
        SceneManager.MoveGameObjectToScene(cameraObject, scene);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.tag = "MainCamera";
        cameraObject.AddComponent<AudioListener>();
        PrototypeChaseCamera follow = cameraObject.AddComponent<PrototypeChaseCamera>();
        follow.SetTarget(target);
    }

    private static LapTimingGate CreateTimingGate(Scene scene)
    {
        GameObject gate = new GameObject("Start Finish Timing Gate");
        SceneManager.MoveGameObjectToScene(gate, scene);
        gate.transform.position = new Vector3(-180f * TrackScale, 1f, -100f * TrackScale);
        BoxCollider trigger = gate.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(2f, 2f, 14f);
        return gate.AddComponent<LapTimingGate>();
    }

    private static void CreateHud(Scene scene, NorthHarborVehicleController car, LapTimingGate timingGate)
    {
        GameObject hud = new GameObject("Prototype HUD");
        SceneManager.MoveGameObjectToScene(hud, scene);
        hud.AddComponent<PrototypeHud>().SetReferences(car, timingGate);
    }

    private static void CreateLighting()
    {
        GameObject lightObject = new GameObject("Sun");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        lightObject.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
        RenderSettings.ambientLight = new Color(.55f, .56f, .52f);
    }

    private static void Assign(SerializedObject target, string propertyName, Object value)
    {
        target.FindProperty(propertyName).objectReferenceValue = value;
    }
}
