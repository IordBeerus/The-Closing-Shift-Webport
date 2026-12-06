// After a WebGL build, patches index.html:
//  - The game fills the whole browser window (no page around it); the custom fullscreen button sits in the corner.
//  - Adaptive render size: starts at a pixel budget (default 650,000 px, override with ?pixels=N), then
//    lowers the resolution below 42 FPS and raises it (up to the screen's real pixel density) above 56 FPS.
//    Starts again from the budget whenever the window size changes or fullscreen is toggled.
//  - Custom loading bar, no Unity logo/footer/title bar, and the tab title/icon of the game.
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class WebGLPagePatch : IPostprocessBuildWithReport
{
    public int callbackOrder { get { return 100; } }

    private const string Marker = "// WebGLPagePatch: adaptive render size";

    private const string Anchor = "var container = document.querySelector(\"#unity-container\");";

    private const string PointerLockMarker = "// WebGLPagePatch: pointer lock shim";

    // Chrome rate-limits requestPointerLock and rejects requests made too soon after the previous one
    // (switching in and out of the window, or clicking the canvas twice quickly). Unity 2020 does not
    // handle that rejection: it reaches the JS error handler and shows the fatal "An error occurred
    // running the Unity content on this page" overlay, which stops the game. Debounce the request and
    // swallow the rejection, so losing pointer lock is just a lost nicety and never a crash.
    private const string PointerLockSnippet =
@"      " + PointerLockMarker + @"
      // Chrome rate-limits requestPointerLock and rejects requests made too soon after the last one.
      // Unity 2020 does not handle that rejection and escalates it to a fatal ""error occurred
      // running the Unity content"" overlay, so the request is debounced and made non-fatal here.
      (function () {
        var proto = window.Element && Element.prototype;
        if (!proto || !proto.requestPointerLock) return;
        var original = proto.requestPointerLock, last = 0;
        proto.requestPointerLock = function () {
          if (document.pointerLockElement === this) return Promise.resolve();
          var now = performance.now();
          if (now - last < 1200) return Promise.resolve();
          last = now;
          try {
            var result = original.apply(this, arguments);
            if (result && typeof result.catch === 'function') result.catch(function () { });
            return result;
          } catch (e) {
            return Promise.resolve();
          }
        };
      })();

";

    private const string Snippet =
@"      " + Marker + @"
      var csNative = window.devicePixelRatio || 1;
      var csPixelBudget = 650000;
      (function () { var m = /[?&]pixels=(\d+)/.exec(location.search); if (m) csPixelBudget = parseInt(m[1], 10); })();
      var csScale = csNative, csKey = """", csLow = 0, csHigh = 0, csFrames = 0, csLast = performance.now();
      function csBudgetScale(w, h) { return Math.min(csNative, Math.sqrt(csPixelBudget / Math.max(1, w * h))); }
      config.devicePixelRatio = csBudgetScale(window.innerWidth, window.innerHeight);
      function csApply() {
        var inst = window.closingShiftInstance;
        if (inst && inst.Module) inst.Module.devicePixelRatio = csScale;
      }
      function csCountFrame() { csFrames++; requestAnimationFrame(csCountFrame); }
      requestAnimationFrame(csCountFrame);
      setInterval(function () {
        var now = performance.now(), fps = csFrames * 1000 / (now - csLast);
        csFrames = 0; csLast = now;
        if (document.hidden || !window.closingShiftInstance) return;
        var w = canvas.clientWidth || window.innerWidth, h = canvas.clientHeight || window.innerHeight, key = w + ""x"" + h;
        if (key !== csKey) { // first run, window resized, or fullscreen toggled: start again from the pixel budget
          csKey = key; csLow = 0; csHigh = 0;
          csScale = csBudgetScale(w, h);
          csApply();
          return;
        }
        if (fps < 10) return; // loading hitch, not a steady frame rate
        if (fps < 42) { csLow++; csHigh = 0; } else if (fps > 56) { csHigh++; csLow = 0; } else { csLow = 0; csHigh = 0; }
        if (csLow >= 2 && csScale > 0.6) { csScale = Math.max(0.6, csScale * 0.9); csLow = 0; csApply(); }
        else if (csHigh >= 3 && csScale < csNative) { csScale = Math.min(csNative, csScale * 1.05); csHigh = 0; csApply(); }
      }, 1000);

";

    private const string PageStyle = @"
    <style> /* WebGLPagePatch: page style */
      html, body { margin: 0; padding: 0; width: 100%; height: 100%; overflow: hidden; background: #000; }
      #unity-container, #unity-container.unity-desktop { position: fixed; left: 0; top: 0; width: 100%; height: 100%; transform: none; }
      #unity-canvas { display: block; width: 100%; height: 100%; background: #000; }
      #unity-footer, #unity-logo { display: none !important; }
      #unity-loading-bar { position: absolute; left: 50%; top: 50%; transform: translate(-50%, -50%); }
      #unity-loading-bar::before { content: ""LOADING""; display: block; text-align: center; color: #c9c0b6;
        font: 12px/1 Georgia, 'Times New Roman', serif; letter-spacing: 0.5em; margin-bottom: 14px; padding-left: 0.5em; }
      #unity-progress-bar-empty { width: 240px; height: 3px; margin: 0; background: rgba(255, 255, 255, 0.12); }
      #unity-progress-bar-full { height: 3px; margin: 0; background: #a8222b; box-shadow: 0 0 8px rgba(200, 30, 40, 0.8); }
      #cs-fullscreen { position: absolute; right: 12px; bottom: 12px; width: 42px; height: 42px; display: none;
        align-items: center; justify-content: center; color: #e6e0d8; cursor: pointer; border-radius: 6px;
        background: rgba(10, 8, 8, 0.55); border: 1px solid rgba(255, 255, 255, 0.18); opacity: 0.6;
        transition: opacity 0.2s, background 0.2s, border-color 0.2s, box-shadow 0.2s; }
      #cs-fullscreen:hover { opacity: 1; color: #fff; background: rgba(140, 18, 28, 0.8);
        border-color: rgba(255, 90, 90, 0.6); box-shadow: 0 0 14px rgba(200, 30, 40, 0.6); }
      #cs-fullscreen svg { width: 20px; height: 20px; }
    </style>
";

    private const string FullscreenButton =
        @"<div id=""cs-fullscreen"" title=""Fullscreen""><svg viewBox=""0 0 24 24"" fill=""none"" stroke=""currentColor"" stroke-width=""2"" stroke-linecap=""round"" stroke-linejoin=""round""><path d=""M4 9V4h5M20 9V4h-5M4 15v5h5M20 15v5h-5""/></svg></div>";

    private const string Favicon =
        @"<link rel=""icon"" href=""data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 64 64'%3E%3Crect width='64' height='64' rx='10' fill='%23000'/%3E%3Ctext x='32' y='47' font-size='42' text-anchor='middle' fill='%23b3202b' font-family='serif'%3E%E9%96%89%3C/text%3E%3C/svg%3E"">";

    public void OnPostprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.WebGL) return;
        string index = Path.Combine(report.summary.outputPath, "index.html");
        if (!File.Exists(index)) return;
        string html = File.ReadAllText(index).Replace("\r\n", "\n");
        if (html.Contains(Marker))
        {
            // Patched by an earlier run: only make sure the pointer-lock shim is there as well.
            if (!html.Contains(PointerLockMarker) && html.Contains(Anchor))
            {
                html = html.Replace(Anchor, PointerLockSnippet + Anchor);
                File.WriteAllText(index, html);
                Debug.Log("WebGLPagePatch: pointer lock shim added to " + index);
            }
            return;
        }

        const string mobileCheck = "      if (/iPhone|iPad|iPod|Android/i.test(navigator.userAgent)) {";
        const string thenLine = "        }).then((unityInstance) => {\n";
        if (!html.Contains(mobileCheck) || !html.Contains(thenLine))
        {
            Debug.LogWarning("WebGLPagePatch: page layout not recognised, index.html left unchanged.");
            return;
        }
        html = html.Replace(mobileCheck, Snippet + mobileCheck);
        html = html.Replace(thenLine, thenLine + "          window.closingShiftInstance = unityInstance;\n          csApply();\n");

        // Page look: dark background, no Unity branding/footer, custom fullscreen button, tab title/icon.
        html = Regex.Replace(html, @"<title>.*?</title>", "<title>The Closing Shift</title>");
        html = Regex.Replace(html, @"<link rel=""shortcut icon""[^>]*>", Favicon);
        html = html.Replace("</head>", PageStyle + "  </head>");
        html = Regex.Replace(html, @"\s*<div id=""unity-footer"">.*?</div>\s*</div>", "", RegexOptions.Singleline);
        html = Regex.Replace(html, @"\s*<div id=""unity-logo""></div>", "");
        html = Regex.Replace(html, @"(<canvas id=""unity-canvas""[^>]*></canvas>)", "$1\n      " + FullscreenButton);
        html = html.Replace("document.querySelector(\"#unity-fullscreen-button\")", "document.querySelector(\"#cs-fullscreen\")");
        html = html.Replace("canvas.style.width = \"960px\";", "canvas.style.width = \"100%\";");
        html = html.Replace("canvas.style.height = \"600px\";", "canvas.style.height = \"100%\";");
        html = html.Replace("          loadingBar.style.display = \"none\";\n",
            "          loadingBar.style.display = \"none\";\n          fullscreenButton.style.display = \"flex\";\n");
        html = html.Replace(Anchor, PointerLockSnippet + Anchor);
        File.WriteAllText(index, html);
        Debug.Log("WebGLPagePatch: adaptive render size added to " + index);
    }
}
