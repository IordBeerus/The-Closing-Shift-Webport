// Browser-only performance settings for the WebGL build (no effect in the Editor or other platforms).
// - Lighter shadow/LOD quality settings.
// - Overlay cameras (UI, icons, inventory) render forward without HDR; the main camera is unchanged.
// - Disables HBAO and the VHS effect, whose shaders in this project are pass-throughs (cost, no visible result).
// - Small UI text that is scaled up by its transform is re-generated at its displayed size, so the
//   letters are rasterized sharply instead of being stretched from tiny glyphs.
// - F2 toggles an FPS counter (also shown when the page URL contains "fps").
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WebGLPerformance : MonoBehaviour
{
    private bool showFps;
    private int frames;
    private float elapsed;
    private float fps;
    private GUIStyle style;
    private static readonly HashSet<int> sharpenedTexts = new HashSet<int>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        var go = new GameObject("WebGLPerformance");
        DontDestroyOnLoad(go);
        go.AddComponent<WebGLPerformance>();
    }

    private void Awake()
    {
        ApplyQuality();
        // FPS counter: press F2, or open the page with "?fps" in the URL.
        showFps = Application.absoluteURL != null && Application.absoluteURL.ToLowerInvariant().Contains("fps");
        SceneManager.sceneLoaded += OnSceneLoaded;
        StartCoroutine(SharpenTextLoop());
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private static void ApplyQuality()
    {
        QualitySettings.shadows = ShadowQuality.HardOnly;
        QualitySettings.shadowCascades = 2;
        QualitySettings.shadowDistance = 40f;
        QualitySettings.softParticles = false;
        QualitySettings.lodBias = 1f;
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
        QualitySettings.skinWeights = SkinWeights.TwoBones;
        QualitySettings.realtimeReflectionProbes = false;
        QualitySettings.antiAliasing = 0;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(OptimizeCamerasSoon());
    }

    private IEnumerator OptimizeCamerasSoon()
    {
        // Once right after load and again after other scripts' Start() has run.
        OptimizeCameras();
        yield return null;
        yield return new WaitForSeconds(1f);
        OptimizeCameras();
    }

    private static void OptimizeCameras()
    {
        foreach (Camera cam in Object.FindObjectsOfType<Camera>(true))
        {
            // The game's 3D view cameras are named "MainCamera" / "MainCamera (1)"; leave those as they are.
            bool isMain = cam.targetTexture == null && cam.name.StartsWith("MainCamera");
            if (!isMain)
            {
                cam.renderingPath = RenderingPath.Forward;
                cam.allowHDR = false;
                cam.allowMSAA = false;
            }
            foreach (MonoBehaviour mb in cam.GetComponents<MonoBehaviour>())
            {
                if (mb == null) continue;
                string n = mb.GetType().Name;
                if (n == "HBAO" || n == "postVHSPro")
                {
                    mb.enabled = false;
                }
            }
        }
    }

    // UI text in this game often uses a tiny font size (7-10) blown up by the transform scale, so
    // Unity rasterizes ~8 px letters and stretches them. Move that scale into the font size instead:
    // same on-screen size, letters drawn at full resolution.
    private IEnumerator SharpenTextLoop()
    {
        var wait = new WaitForSeconds(2f);
        while (true)
        {
            SharpenSmallText();
            yield return wait;
        }
    }

    private static void SharpenSmallText()
    {
        foreach (Text text in Resources.FindObjectsOfTypeAll<Text>())
        {
            if (text == null || !text.gameObject.scene.IsValid()) continue;
            if (!sharpenedTexts.Add(text.GetInstanceID())) continue;

            RectTransform rt = text.rectTransform;
            Canvas[] canvases = text.GetComponentsInParent<Canvas>(true);
            if (canvases.Length == 0) continue;
            Transform canvasTransform = canvases[0].transform;

            // Scale relative to the canvas, and skip anything an animation or layout could resize.
            float sx = 1f, sy = 1f;
            bool risky = false;
            for (Transform tr = rt; tr != null && tr != canvasTransform; tr = tr.parent)
            {
                sx *= Mathf.Abs(tr.localScale.x);
                sy *= Mathf.Abs(tr.localScale.y);
                if (tr.GetComponent<Animator>() != null || tr.GetComponent<Animation>() != null) risky = true;
            }
            if (rt.parent != null && rt.parent.GetComponent<LayoutGroup>() != null) risky = true;
            if (text.GetComponent<ContentSizeFitter>() != null || text.GetComponent<LayoutElement>() != null) risky = true;
            float s = Mathf.Min(sx, sy);
            if (risky || s < 1.3f || text.fontSize <= 0 || text.fontSize * s > 300f) continue;

            Vector2 size = rt.rect.size;
            text.fontSize = Mathf.RoundToInt(text.fontSize * s);
            if (text.resizeTextForBestFit)
            {
                text.resizeTextMinSize = Mathf.RoundToInt(text.resizeTextMinSize * s);
                text.resizeTextMaxSize = Mathf.RoundToInt(text.resizeTextMaxSize * s);
            }
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x * s);
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y * s);
            Vector3 ls = rt.localScale;
            rt.localScale = new Vector3(ls.x / s, ls.y / s, ls.z);
            foreach (Shadow effect in text.GetComponents<Shadow>())
            {
                effect.effectDistance *= s;
            }
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F2)) showFps = !showFps;
        frames++;
        elapsed += Time.unscaledDeltaTime;
        if (elapsed >= 0.5f)
        {
            fps = frames / elapsed;
            frames = 0;
            elapsed = 0f;
        }
    }

    private void OnGUI()
    {
        if (!showFps) return;
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label) { fontSize = 18 };
            style.normal.textColor = Color.yellow;
        }
        GUI.depth = -1000;
        GUI.Label(new Rect(10, 10, 400, 30), Mathf.RoundToInt(fps) + " FPS   " + Screen.width + "x" + Screen.height, style);
    }
}
#endif
