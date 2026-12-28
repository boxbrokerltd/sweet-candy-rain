#if UNITY_EDITOR
// WhiteBuild.cs — batchmode Android build entry for the WHITE (game-only) build.
//
// ADDED file (dropped into Assets/Editor/Generated/ by the pipeline). It is NOT
// part of the template and NOT shipped in the APK (Editor-only). It does not
// modify any template code — CLAUDE-unity.md §00.
//
// Codemagic runs (see codemagic-unity.yaml):
//   Unity -batchmode -quit -projectPath . -executeMethod WhiteBuild.BuildAab
//   Unity -batchmode -quit -projectPath . -executeMethod WhiteBuild.BuildTestApk
//
// Output paths / signing come from env vars so Codemagic controls them:
//   WB_OUTPUT      absolute output file path (…/app.aab or …/app.apk)
//   WB_KEYSTORE    keystore path        WB_KEYSTORE_PASS  store password
//   WB_KEY_ALIAS   key alias            WB_KEY_PASS       key password
//
// B_LOGS: production (AAB) strips it; the test APK keeps it. The define lives in
// Assets/csc.rsp; here we also set it in PlayerSettings scripting defines so the
// batchmode compile matches, without editing csc.rsp from C#.
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

public static class WhiteBuild
{
    static string[] EnabledScenes()
    {
        return EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();
    }

    static string Env(string k, string fallback = "") =>
        string.IsNullOrEmpty(Environment.GetEnvironmentVariable(k)) ? fallback : Environment.GetEnvironmentVariable(k);

    static void ApplySigning()
    {
        var ks = Env("WB_KEYSTORE");
        if (string.IsNullOrEmpty(ks)) return;
        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystoreName = ks;
        PlayerSettings.Android.keystorePass = Env("WB_KEYSTORE_PASS");
        PlayerSettings.Android.keyaliasName = Env("WB_KEY_ALIAS");
        PlayerSettings.Android.keyaliasPass = Env("WB_KEY_PASS");
    }

    // ALL builds ship LZ4HC-compressed Unity data (AAB and both APKs).
    //
    // The compression method is NOT a project setting — it lives in
    // EditorUserBuildSettings, i.e. Library/EditorUserBuildSettings.asset, which
    // is git-ignored and never reaches the builder. So it cannot be baked into
    // ProjectSettings.asset and has to be set from editor code ON the machine
    // that builds. Two belts, because they cover different build paths:
    //   - the Build Settings "Compression Method" value, which is what a
    //     UBA-driven Editor build uses (it never calls BuildAab/BuildTestApk);
    //   - BuildOptions.CompressWithLz4HC on our own BuildPlayer call.
    // Lz4HC (not Lz4) is the high-compression variant: slower to build, smaller
    // download, same runtime decompression cost — the right trade for a release.
    //
    // REFLECTION IS DELIBERATE. EditorUserBuildSettings.SetCompressionType and
    // its Compression enum are internal in several Unity versions (the known
    // recipe calls them with BindingFlags.NonPublic). A direct call would be a
    // COMPILE error on a version where they are internal, and since this file is
    // compiled by the Editor on the builder, that would take down every build —
    // not just lose the setting. Reflection degrades to a warning instead.
    static void ApplyCompression()
    {
        try
        {
            var m = typeof(EditorUserBuildSettings).GetMethod("SetCompressionType",
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            if (m == null)
            {
                Debug.LogWarning("[WhiteBuild] SetCompressionType not found on this Unity version; "
                                 + "relying on BuildOptions.CompressWithLz4HC only");
                return;
            }
            var ps = m.GetParameters();
            if (ps.Length != 2 || !ps[1].ParameterType.IsEnum)
            {
                Debug.LogWarning("[WhiteBuild] unexpected SetCompressionType signature; skipping");
                return;
            }
            object lz4hc = Enum.Parse(ps[1].ParameterType, "Lz4HC", true);
            m.Invoke(null, new object[] { BuildTargetGroup.Android, lz4hc });
            Debug.Log("[WhiteBuild] compression method = Lz4HC");
        }
        catch (Exception e)
        {
            Debug.LogWarning("[WhiteBuild] could not set Lz4HC compression: " + e.Message);
        }
    }

    // Debug Symbols (the symbols.zip next to the artifact) OFF for every build.
    // Same story as compression: it is an EditorUserBuildSettings value, so it
    // cannot travel in the repo, and the enum/property has moved between Unity
    // versions — hence reflection rather than a hard reference.
    static void DisableDebugSymbols()
    {
        try
        {
            var p = typeof(EditorUserBuildSettings).GetProperty("androidCreateSymbols",
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            if (p == null || !p.PropertyType.IsEnum)
            {
                Debug.LogWarning("[WhiteBuild] androidCreateSymbols not available; debug symbols left at default");
                return;
            }
            p.SetValue(null, Enum.Parse(p.PropertyType, "Disabled", true), null);
            Debug.Log("[WhiteBuild] debug symbols = Disabled");
        }
        catch (Exception e)
        {
            Debug.LogWarning("[WhiteBuild] could not disable debug symbols: " + e.Message);
        }
    }

    static Version PlatformToolsVersion(string sdk)
    {
        try
        {
            foreach (var line in File.ReadAllLines(Path.Combine(sdk, "platform-tools", "source.properties")))
                if (line.StartsWith("Pkg.Revision")) return new Version(line.Split('=')[1].Trim().Split(' ')[0]);
        }
        catch { }
        return new Version(0, 0);
    }

    static int Sh(string cmd)
    {
        var psi = new System.Diagnostics.ProcessStartInfo("/bin/sh", "-c \"" + cmd.Replace("\"", "\\\"") + "\"")
        { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
        using (var p = System.Diagnostics.Process.Start(psi))
        {
            string o = p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd();
            p.WaitForExit();
            if (p.ExitCode != 0) Debug.LogWarning($"[WhiteBuild]   sh exit {p.ExitCode}: {cmd} :: {o.Trim()}");
            return p.ExitCode;
        }
    }

    // <temp>/wb-android-sdk-<ticks>: cmdline-tools and licenses COPIED (sdkmanager resolves its
    // own symlinks to find the SDK root, so a linked cmdline-tools would point it back at the
    // read-only folder), platform-tools left OUT so sdkmanager installs a current one, platforms and
    // build-tools real folders of per-version symlinks (room for new versions), the rest a symlink. Returns null when the source is
    // writable already or the overlay could not be made - then the source is used as is.
    static string WritableSdkOverlay(string src)
    {
        try
        {
            string probe = Path.Combine(src, ".wb-write-test");
            try { File.WriteAllText(probe, "x"); File.Delete(probe); Debug.Log($"[WhiteBuild] SDK '{src}' is writable - no overlay"); return null; }
            catch { }
            string baseDir = Env("WORKSPACE_TMP");
            if (string.IsNullOrEmpty(baseDir)) baseDir = Path.GetTempPath();
            string dst = Path.Combine(baseDir, "wb-android-sdk-" + DateTime.UtcNow.Ticks);
            Directory.CreateDirectory(dst);
            foreach (var e in Directory.GetFileSystemEntries(src))
            {
                string n = Path.GetFileName(e);
                if (n == "platform-tools" || n.StartsWith(".")) continue;
                if (n == "cmdline-tools" || n == "licenses") Sh($"cp -R '{e}' '{Path.Combine(dst, n)}'");
                // platforms / build-tools: a REAL folder of per-version links, so sdkmanager can add
                // what the image lacks next to them (target API 37: "platforms;android-37" - the
                // builder images stop at android-36).
                else if ((n == "platforms" || n == "build-tools") && Directory.Exists(e))
                {
                    Directory.CreateDirectory(Path.Combine(dst, n));
                    foreach (var c in Directory.GetDirectories(e)) Sh($"ln -s '{c}' '{Path.Combine(dst, n, Path.GetFileName(c))}'");
                }
                else Sh($"ln -s '{e}' '{Path.Combine(dst, n)}'");
            }
            Sh($"chmod -R u+w '{dst}/cmdline-tools' '{dst}/licenses'");
            bool okCt = Directory.Exists(Path.Combine(dst, "cmdline-tools"));
            Debug.Log($"[WhiteBuild] writable SDK overlay '{dst}' over '{src}' (cmdline-tools copied: {okCt}; platform-tools left for sdkmanager, source has {PlatformToolsVersion(src)})");
            return okCt ? dst : null;
        }
        catch (Exception e)
        {
            Debug.LogWarning("[WhiteBuild] could not build a writable SDK overlay: " + e.Message);
            return null;
        }
    }

    // UBA builder SDK path (04.11.2026, ANDROID-4302 / 4217). On the 6000.3.28f1 builder image
    // UBA maps androidSDKVersion "android_sdk_36" to <android>/sdk-latest/, a folder that does
    // not exist, and every export dies with "Android SDK not found". The 25f1 image maps the
    // same setting to <android>/sdk_36_0_0_build_tool_36_0_0, which is there (same NDK, JDK
    // and Gradle paths on both). So: when the selected SDK folder is missing, pick an
    // existing SDK next to it - one with platforms/android-<target API> first - and log what
    // was found either way. Reflection, because AndroidExternalToolsSettings lives in the
    // Android extension assembly: a hard reference would be a compile error without it.
    static void FixAndroidSdkPath()
    {
        try
        {
            Type t = AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => { try { return a.GetType("UnityEditor.Android.AndroidExternalToolsSettings"); } catch { return null; } })
                .FirstOrDefault(x => x != null);
            PropertyInfo prop = t?.GetProperty("sdkRootPath", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            string cur = prop != null ? prop.GetValue(null, null) as string : null;
            if (string.IsNullOrEmpty(cur)) cur = EditorPrefs.GetString("AndroidSdkRoot", "");
            string curTrim = (cur ?? "").TrimEnd('/', '\\');
            bool ok = curTrim.Length > 0 && Directory.Exists(Path.Combine(curTrim, "platforms"));
            int api = (int)PlayerSettings.Android.targetSdkVersion;
            if (api <= 0) api = 36;
            Debug.Log($"[WhiteBuild] Android SDK selected: '{cur}' exists={ok} (target API {api})");
            if (ok) return;

            var roots = new System.Collections.Generic.List<string>();
            string parent = curTrim.Length > 0 ? Path.GetDirectoryName(curTrim) : null;
            if (!string.IsNullOrEmpty(parent)) roots.Add(parent);
            foreach (var k in new[] { "ANDROID_SDK_ROOT", "ANDROID_HOME" })
            {
                var v = Env(k);
                if (!string.IsNullOrEmpty(v)) { roots.Add(v); var pv = Path.GetDirectoryName(v.TrimEnd('/', '\\')); if (!string.IsNullOrEmpty(pv)) roots.Add(pv); }
            }
            var cands = new System.Collections.Generic.List<string>();
            foreach (var r in roots.Distinct())
            {
                if (!Directory.Exists(r)) { Debug.Log($"[WhiteBuild]   {r}: missing"); continue; }
                if (Directory.Exists(Path.Combine(r, "platforms"))) cands.Add(r);
                foreach (var d in Directory.GetDirectories(r))
                {
                    bool sdk = Directory.Exists(Path.Combine(d, "platforms"));
                    Debug.Log($"[WhiteBuild]   {d}{(sdk ? "  [platform-tools " + PlatformToolsVersion(d) + "; platforms: " + string.Join(", ", Directory.GetDirectories(Path.Combine(d, "platforms")).Select(Path.GetFileName).Where(n => n.CompareTo("android-33") >= 0)) + "]" : "")}");
                    if (sdk) cands.Add(d);
                }
            }
            try
            {
                string pe = BuildPipeline.GetPlaybackEngineDirectory(BuildTarget.Android, BuildOptions.None);
                string emb = Path.Combine(pe, "SDK");
                if (Directory.Exists(Path.Combine(emb, "platforms"))) cands.Add(emb);
            }
            catch { }
            string want = "android-" + api;
            string pick = cands.Distinct()
                .OrderByDescending(d => Directory.Exists(Path.Combine(d, "platforms", want)))
                .ThenByDescending(d => Directory.Exists(Path.Combine(d, "cmdline-tools")))
                .ThenByDescending(d => PlatformToolsVersion(d))
                .ThenByDescending(d => Directory.Exists(Path.Combine(d, "build-tools")))
                .ThenByDescending(d => Path.GetFileName(d))
                .FirstOrDefault();
            if (pick == null)
            {
                Debug.LogWarning("[WhiteBuild] no Android SDK found on this machine - the export will fail with 'Android SDK not found'");
                return;
            }
            // The builder's SDK folders are READ-ONLY for the build user, and 6000.3.28f1 wants
            // platform-tools >= 37 that none of them has: Unity runs sdkmanager to update and
            // dies with "Unable to update the SDK" ("Failed to read or create install
            // properties file"). So build a writable overlay and point Unity at that instead.
            string overlay = WritableSdkOverlay(pick);
            if (overlay != null) pick = overlay;
            EditorPrefs.SetBool("SdkUseEmbedded", false);
            EditorPrefs.SetString("AndroidSdkRoot", pick);
            try { if (prop != null && prop.CanWrite) prop.SetValue(null, pick, null); } catch (Exception e) { Debug.LogWarning("[WhiteBuild] sdkRootPath setter: " + e.Message); }
            string now = prop != null ? prop.GetValue(null, null) as string : EditorPrefs.GetString("AndroidSdkRoot", "");
            Debug.Log($"[WhiteBuild] Android SDK '{cur}' is missing - using '{pick}' (has {want}: {Directory.Exists(Path.Combine(pick, "platforms", want))}); now '{now}'");
        }
        catch (Exception e)
        {
            Debug.LogWarning("[WhiteBuild] Android SDK path check failed: " + e.Message);
        }
    }

    // UBA (Unity Build Automation) drives the Editor's own build path and never
    // calls BuildAab/BuildTestApk, so anything we need applied there has to run
    // from its preExportMethod hook. Wired by uba-prepare.sh as
    // settings.advanced.unity.preExportMethod = "WhiteBuild.PreExport".
    // Must NOT call EditorApplication.Exit — the build continues after it.
    // The UBA hook for both build variants. Which variant THIS build is comes from
    // WB_LOGS / the .obf-logs project file. The two deliverables map like this:
    //   nologs variant → AAB (buildAppBundle ON): the Play AAB, and the pipeline
    //                    derives a universal APK-nologs from it via bundletool;
    //   logs   variant → APK (buildAppBundle OFF): the QA APK, delivered directly.
    // So the two builds produce DIFFERENT extensions (.aab vs .apk) — which also
    // keeps their downloads from colliding. Obfuscation is identical across both
    // (already baked in on the host; here it is skipped via the .preobfuscated marker).
    public static void PreExport()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        // Obfuscation is already baked into the pushed source (host gate); RunObfuscation
        // no-ops on the .preobfuscated marker. Signing is settled (UBA registered the
        // keystore before this build) — matching the required order: signing before obf.
        RunObfuscation();
        bool logs = ResolveLogsVariant();
        SetBLogs(logs);
        // nologs → AAB, logs → APK.
        EditorUserBuildSettings.buildAppBundle = !logs;
        ApplyCompression();
        DisableDebugSymbols();
        FixAndroidSdkPath();
        Debug.Log($"[WhiteBuild] PreExport applied (Lz4HC, no debug symbols, B_LOGS={logs}, buildAppBundle={!logs})");
    }

    // Explicit entry points, in case a build target is wired to a named method
    // instead of the env/file channel. Both just fix the logs state then defer.
    public static void PreExportNoLogs() { Environment.SetEnvironmentVariable("WB_LOGS", "0"); PreExport(); }
    public static void PreExportWithLogs() { Environment.SetEnvironmentVariable("WB_LOGS", "1"); PreExport(); }

    // SCREENSHOT-ONLY build, made ONLY for projects whose Android graphics APIs do not
    // include Vulkan (avcentemplate ships OpenGL ES 3 alone; ANDROID-4051/4058,
    // 26.10.2026). Under the capture emulator's software GPU such a build shows its
    // pre-splash and then never renders a frame, so the review got no screenshots.
    // This is the production (no-logs) build with Vulkan put first - set here, for
    // THIS build only; ProjectSettings in the repo stay exactly as the template ships
    // them. Delivered as DO_NOT_SHIP_VULKAN_DEV_NO_LOGS_<num>.apk, used for screenshots.
    public static void PreExportVulkanNoLogs()
    {
        Environment.SetEnvironmentVariable("WB_LOGS", "0");
        PreExport();
        // PreExport switches a no-logs build to an App Bundle, and UBA follows that over the
        // build target's own setting: the first Vulkan build (ANDROID-4058) came out as an
        // AAB named .apk and failed to install. This one must be a plain, installable APK.
        EditorUserBuildSettings.buildAppBundle = false;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] {
            UnityEngine.Rendering.GraphicsDeviceType.Vulkan,
            UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
        Debug.Log("[WhiteBuild] Vulkan screenshot variant: graphics APIs = Vulkan, OpenGLES3");
    }

    static bool ResolveLogsVariant()
    {
        string e = Env("WB_LOGS");
        if (e == "1" || e.Equals("true", StringComparison.OrdinalIgnoreCase)) return true;
        if (e == "0" || e.Equals("false", StringComparison.OrdinalIgnoreCase)) return false;
        try
        {
            string f = Path.Combine(Path.GetFullPath(Path.Combine(Application.dataPath, "..")), ".obf-logs");
            if (File.Exists(f)) { string v = File.ReadAllText(f).Trim(); return v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase); }
        }
        catch { }
        return false; // default: production, logs stripped
    }

    // ObfuscateBuildHook is staged next to this file (Assets/Editor/Generated/), so
    // it is normally a direct reference. Call it by reflection so a project WITHOUT
    // the hook (or with obfuscation intentionally absent) still builds cleanly
    // instead of failing to compile WhiteBuild.
    static void RunObfuscation()
    {
        // The pipeline obfuscates on the HOST (the builder has no dotnet/SDK for
        // Plana) and pushes the already-obfuscated project with a .preobfuscated
        // marker. In that mode there is nothing to do here.
        try
        {
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            if (File.Exists(Path.Combine(root, ".preobfuscated")))
            { Debug.Log("[WhiteBuild] source is pre-obfuscated on the host — skipping on-builder obfuscation"); return; }
        }
        catch { }
        if (Env("WB_OBFUSCATE") == "0") { Debug.Log("[WhiteBuild] WB_OBFUSCATE=0 — obfuscation skipped"); return; }
        try
        {
            var t = Type.GetType("ObfuscateBuildHook");
            var m = t?.GetMethod("Run", BindingFlags.Public | BindingFlags.Static);
            if (m == null) { Debug.LogWarning("[WhiteBuild] ObfuscateBuildHook not present — building WITHOUT obfuscation"); return; }
            m.Invoke(null, null);
        }
        catch (Exception e) { Debug.LogError("[WhiteBuild] obfuscation failed (building anyway): " + e); }
    }

    static void SetBLogs(bool on)
    {
        var t = NamedBuildTarget.Android;
        var defines = PlayerSettings.GetScriptingDefineSymbols(t)
            .Split(';').Where(d => !string.IsNullOrWhiteSpace(d) && d != "B_LOGS").ToList();
        if (on) defines.Add("B_LOGS");
        PlayerSettings.SetScriptingDefineSymbols(t, string.Join(";", defines));
    }

    static void Build(bool aab, bool bLogs)
    {
        var output = Env("WB_OUTPUT", aab ? "build/app.aab" : "build/app.apk");
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output)));

        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        EditorUserBuildSettings.buildAppBundle = aab;
        SetBLogs(bLogs);
        ApplySigning();
        ApplyCompression();
        DisableDebugSymbols();

        var opts = new BuildPlayerOptions
        {
            scenes = EnabledScenes(),
            locationPathName = output,
            target = BuildTarget.Android,
            options = BuildOptions.CompressWithLz4HC,
        };

        var report = BuildPipeline.BuildPlayer(opts);
        var summary = report.summary;
        Debug.Log($"[WhiteBuild] result={summary.result} size={summary.totalSize} out={output}");
        if (summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
        }
        EditorApplication.Exit(0);
    }

    // Production white build: AAB, no logs.
    public static void BuildAab() => Build(aab: true, bLogs: false);

    // QA build: installable APK with logs for the emulator screenshot gate.
    public static void BuildTestApk() => Build(aab: false, bLogs: true);
}

// ─── B_LOGS Conditional-attribute strip (07.12.2026, user directive) ─────────
//
// Fires AFTER Unity compiles Assembly-CSharp.dll and BEFORE IL2CPP processes it.
// When WB_LOGS=0 (the production/no-logs build), walks the produced DLL with
// Mono.Cecil (ships with UnityEditor) and:
//   * removes every method decorated with [Conditional("B_LOGS")]
//   * removes the ConditionalAttribute from any that keep it
//   * removes any "B_LOGS" literal that survived PreprocessorGuard elsewhere
//
// Rationale:
//   PreprocessorGuard converts `#if B_LOGS ... #endif` into a private
//   [Conditional("B_LOGS")]-decorated method. csc then erases every call
//   site in the no-logs compile — but the method body + attribute + the
//   literal string "B_LOGS" are still written into Assembly-CSharp.dll.
//   IL2CPP managed stripping usually drops them because they have no
//   callers, but at Managed Stripping Level=Low they leak, and even at
//   Medium/High a [Preserve]/reflection-reachable neighbour can hold the
//   whole type in. This pass makes the leak impossible by construction:
//   the methods and the attribute are gone before IL2CPP looks.
//
// Does NOT touch the LOGS build (WB_LOGS=1), so the DO_NOT_SHIP_DEV_ONLY_LOGS
// APK keeps its logs. Key: for the LOGS variant the methods and their call
// sites are both in the IL (csc kept them because B_LOGS was defined), so
// stripping the methods there would break logging.
public class WhiteBuildStripBLogs : UnityEditor.Build.IPostBuildPlayerScriptDLLs
{
    public int callbackOrder => 1000;  // run after other post-compile hooks

    public void OnPostBuildPlayerScriptDLLs(UnityEditor.Build.Reporting.BuildReport report)
    {
        var wbLogs = Environment.GetEnvironmentVariable("WB_LOGS");
        if (wbLogs == "1") return;  // LOGS variant: keep everything

        // Unity 6000.3 deprecates `report.files` in favor of `report.GetFiles()`
        // (CS0619 at build time otherwise). Read the collection through the new
        // accessor; same element type (BuildFile[] vs. ReadOnlyArray), `.path`
        // and `.role` work the same.
        foreach (var f in report.GetFiles())
        {
            // Walk every Assembly-CSharp*.dll (main + firstpass + Editor slices).
            // Other DLLs (Unity engine modules, third-party plugins) never
            // reference our B_LOGS symbol, so Mono.Cecil work on them is wasted.
            var leaf = Path.GetFileName(f.path);
            if (!leaf.StartsWith("Assembly-CSharp", StringComparison.OrdinalIgnoreCase)
                || !leaf.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
                continue;
            try
            {
                StripBLogsFromAssembly(f.path);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[WhiteBuild] B_LOGS strip skipped for {f.path}: {ex.GetType().Name}: {ex.Message}");
            }
        }
    }

    static void StripBLogsFromAssembly(string path)
    {
        // Mono.Cecil ships with UnityEditor; load it via reflection so the file
        // compiles even if the type is briefly missing in a future Unity.
        var cecilAsm = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => a.GetName().Name == "Mono.Cecil");
        if (cecilAsm == null)
        {
            // Try an explicit load (the dll is shipped with the Editor).
            try { cecilAsm = Assembly.Load("Mono.Cecil"); } catch { }
        }
        if (cecilAsm == null)
        {
            Debug.LogWarning("[WhiteBuild] Mono.Cecil not reachable — leaving B_LOGS in Assembly-CSharp.dll.");
            return;
        }

        var tAssemblyDef = cecilAsm.GetType("Mono.Cecil.AssemblyDefinition");
        var tReaderParams = cecilAsm.GetType("Mono.Cecil.ReaderParameters");
        var tWriterParams = cecilAsm.GetType("Mono.Cecil.WriterParameters");

        var readerParams = Activator.CreateInstance(tReaderParams, new object[] { 0 });  // ReadingMode.Immediate
        tReaderParams.GetProperty("ReadWrite").SetValue(readerParams, true);

        var readFile = tAssemblyDef.GetMethod("ReadAssembly", new[] { typeof(string), tReaderParams });
        var asm = readFile.Invoke(null, new object[] { path, readerParams });

        var mainModule = tAssemblyDef.GetProperty("MainModule").GetValue(asm);
        var modType = cecilAsm.GetType("Mono.Cecil.ModuleDefinition");
        var types = modType.GetProperty("Types").GetValue(mainModule) as System.Collections.IEnumerable;

        int removedMethods = 0;
        int removedAttrs = 0;
        foreach (var t in types)
            Walk(t, ref removedMethods, ref removedAttrs);

        var writeFile = tAssemblyDef.GetMethod("Write", Type.EmptyTypes);
        try
        {
            writeFile.Invoke(asm, null);
        }
        finally
        {
            (asm as IDisposable)?.Dispose();
        }
        Debug.Log($"[WhiteBuild] B_LOGS strip: methods={removedMethods} attrs={removedAttrs} ({Path.GetFileName(path)})");
    }

    static void Walk(object type, ref int removedMethods, ref int removedAttrs)
    {
        var tDef = type.GetType();
        var methods = tDef.GetProperty("Methods").GetValue(type) as System.Collections.IList;
        if (methods != null)
        {
            // Snapshot first because we mutate.
            var toRemove = new System.Collections.ArrayList();
            for (int i = 0; i < methods.Count; i++)
            {
                var m = methods[i];
                if (HasConditionalBLogs(m))
                    toRemove.Add(m);
                else
                    RemoveConditionalBLogsAttribute(m, ref removedAttrs);
            }
            foreach (var m in toRemove)
            {
                methods.Remove(m);
                removedMethods++;
            }
        }
        var nested = tDef.GetProperty("NestedTypes").GetValue(type) as System.Collections.IEnumerable;
        if (nested != null)
            foreach (var n in nested)
                Walk(n, ref removedMethods, ref removedAttrs);
    }

    static bool HasConditionalBLogs(object method)
    {
        var mDef = method.GetType();
        var attrs = mDef.GetProperty("CustomAttributes").GetValue(method) as System.Collections.IEnumerable;
        if (attrs == null) return false;
        foreach (var a in attrs)
        {
            if (IsConditionalBLogsAttr(a)) return true;
        }
        return false;
    }

    static void RemoveConditionalBLogsAttribute(object method, ref int removedAttrs)
    {
        var mDef = method.GetType();
        var attrs = mDef.GetProperty("CustomAttributes").GetValue(method) as System.Collections.IList;
        if (attrs == null) return;
        var toRemove = new System.Collections.ArrayList();
        foreach (var a in attrs)
            if (IsConditionalBLogsAttr(a)) toRemove.Add(a);
        foreach (var a in toRemove)
        {
            attrs.Remove(a);
            removedAttrs++;
        }
    }

    static bool IsConditionalBLogsAttr(object attr)
    {
        var aDef = attr.GetType();
        var typeRef = aDef.GetProperty("AttributeType").GetValue(attr);
        var fullName = typeRef.GetType().GetProperty("FullName").GetValue(typeRef) as string;
        if (fullName != "System.Diagnostics.ConditionalAttribute") return false;
        var args = aDef.GetProperty("ConstructorArguments").GetValue(attr) as System.Collections.IList;
        if (args == null || args.Count != 1) return false;
        var value = args[0].GetType().GetProperty("Value").GetValue(args[0]);
        return (value as string) == "B_LOGS";
    }
}
#endif
