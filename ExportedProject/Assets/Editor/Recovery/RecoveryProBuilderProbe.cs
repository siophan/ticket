using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Check for the rebuilt "ProBuilder6/Standard Vertex Color" shader. No game mesh uses it, so this builds
// a throwaway scene: a cube with one vertex colour per face, a white cube (texture only) and a floor
// for shadows, all with Resources/materials/ProBuilderDefault.mat, and renders it to a PNG.
//   Unity -batchmode -quit -projectPath ExportedProject -executeMethod RecoveryProBuilderProbe.Run
static class RecoveryProBuilderProbe
{
    const string MatPath = "Assets/Resources/materials/ProBuilderDefault.mat";
    static string OutDir => Path.GetFullPath(Path.Combine(Application.dataPath, "../../Recovery/probe"));

    public static void Run()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(MatPath);
        var shader = mat.shader;
        var errors = ShaderUtil.GetShaderMessages(shader)
            .Where(m => m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error)
            .Select(m => $"{m.message} ({m.file}:{m.line})").ToArray();
        Debug.Log($"[pbvc] shader {shader.name} supported={shader.isSupported} hasError={ShaderUtil.ShaderHasError(shader)} passes={shader.passCount} errors={errors.Length}");
        foreach (var e in errors) Debug.Log($"[pbvc] error: {e}");
        for (int i = 0; i < shader.GetPassCountInSubshader(0); i++)
            Debug.Log($"[pbvc] pass {i}: {shader.FindPassTagValue(0, i, new ShaderTagId("LightMode")).name}");

        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.45f, 0.5f, 0.6f);
        RenderSettings.ambientEquatorColor = new Color(0.35f, 0.35f, 0.35f);
        RenderSettings.ambientGroundColor = new Color(0.2f, 0.2f, 0.2f);

        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.2f;
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(50, -35, 0);

        var faceColors = new[] { Color.red, Color.green, Color.blue, Color.yellow, Color.cyan, Color.magenta };
        Spawn("ColourCube", CubeMesh(faceColors), mat, new Vector3(-1.1f, 0.6f, 0), Vector3.one, 25);
        Spawn("WhiteCube", CubeMesh(Enumerable.Repeat(Color.white, 6).ToArray()), mat, new Vector3(1.1f, 0.6f, 0), Vector3.one, -20);
        Spawn("Floor", CubeMesh(Enumerable.Repeat(new Color(0.8f, 0.8f, 0.8f), 6).ToArray()), mat, new Vector3(0, -0.05f, 0), new Vector3(8, 0.1f, 6), 0);

        var cam = new GameObject("Camera").AddComponent<Camera>();
        cam.transform.position = new Vector3(0, 2.6f, -4.6f);
        cam.transform.LookAt(new Vector3(0, 0.4f, 0));
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.12f, 0.13f, 0.16f);
        cam.gameObject.AddComponent<UniversalAdditionalCameraData>();

        Debug.Log($"[pbvc] capture {Capture(cam, "probuilder-vertexcolor.png")}");
    }

    static void Spawn(string name, Mesh mesh, Material mat, Vector3 pos, Vector3 scale, float yaw)
    {
        var go = new GameObject(name);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
        go.transform.localScale = scale;
    }

    // Unit cube with 4 vertices per face so each face gets its own colour (ProBuilder meshes are built the same way).
    static Mesh CubeMesh(Color[] faceColors)
    {
        var normals = new[] { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
        var v = new System.Collections.Generic.List<Vector3>();
        var n = new System.Collections.Generic.List<Vector3>();
        var c = new System.Collections.Generic.List<Color>();
        var uv = new System.Collections.Generic.List<Vector2>();
        var tris = new System.Collections.Generic.List<int>();
        for (int f = 0; f < 6; f++)
        {
            var normal = normals[f];
            var up = Mathf.Abs(normal.y) > 0.5f ? Vector3.forward : Vector3.up;
            var right = Vector3.Cross(up, normal);
            int b = v.Count;
            foreach (var (x, y) in new[] { (-1, -1), (1, -1), (1, 1), (-1, 1) })
            {
                v.Add((normal + right * x + up * y) * 0.5f);
                n.Add(normal);
                c.Add(faceColors[f]);
                uv.Add(new Vector2((x + 1) * 0.5f, (y + 1) * 0.5f));
            }
            tris.AddRange(new[] { b, b + 1, b + 2, b, b + 2, b + 3 });
        }
        var mesh = new Mesh();
        mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetColors(c); mesh.SetUVs(0, uv); mesh.SetTriangles(tris, 0);
        mesh.RecalculateTangents(); mesh.RecalculateBounds();
        return mesh;
    }

    static string Capture(Camera cam, string fileName)
    {
        ShaderUtil.allowAsyncCompilation = false;
        var rt = new RenderTexture(1200, 700, 24, RenderTextureFormat.ARGB32);
        rt.Create();
        var old = RenderTexture.active;
        try
        {
            var request = new UniversalRenderPipeline.SingleCameraRequest { destination = rt };
            for (int i = 0; i < 2; i++) // first frame after scene setup can miss shadows
            {
                if (RenderPipeline.SupportsRenderRequest(cam, request)) RenderPipeline.SubmitRenderRequest(cam, request);
                else { cam.targetTexture = rt; cam.Render(); cam.targetTexture = null; }
            }
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            Directory.CreateDirectory(OutDir);
            var file = Path.Combine(OutDir, fileName);
            File.WriteAllBytes(file, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            return file;
        }
        finally
        {
            RenderTexture.active = old;
            rt.Release();
            Object.DestroyImmediate(rt);
        }
    }
}
