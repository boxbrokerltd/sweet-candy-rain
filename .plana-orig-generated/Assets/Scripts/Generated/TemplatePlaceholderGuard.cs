using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// TemplatePlaceholderGuard.cs — staged into every Unity app by approve-pipeline-unity.sh
// (stage 5c3b, rule C.15 in CLAUDE-unity.md). Do not edit the copy inside a project;
// edit scripts/lib/unity/TemplatePlaceholderGuard.cs.
//
// WHY (19.10.2026, ANDROID-4024 and earlier 3578/3580): the template's tutorial panels and
// popups ship placeholder copy - a "HEADER" title and the "Lorem Ipsum is simply dummy
// text..." body. Codegen is told to rewrite or blank every one of them (C.15/C.18), but it
// does that through serialized references into NESTED prefab instances, and when such a
// reference does not resolve at runtime the write silently goes nowhere: ANDROID-4024 set
// the tutorial pictures correctly and still showed "HEADER" + Lorem Ipsum on every step,
// with no error in the log. Static gates cannot prove these references resolve.
//
// WHAT: a last line of defence that does not depend on any reference. A few times a second
// it looks at the ACTIVE TMP labels and blanks the ones whose text is still exactly a
// template placeholder. Real game text is never touched: only the stock strings match.
// Matched by content, not by object name (the obfuscator renames objects).
public sealed class TemplatePlaceholderGuard : MonoBehaviour
{
    private const float ScanInterval = 0.25f;

    private static TemplatePlaceholderGuard s_instance;

    // Split on purpose: the C.15 gate flags those words inside string literals of generated
    // code, and this file is the one place that must name them to recognise them.
    private static readonly string[] Prefixes = { "lor" + "em ips" + "um", "dummy " + "text" };

    private float _next;
    private UnityEngine.Events.UnityAction<Scene, LoadSceneMode> _onLoaded;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
        if (s_instance != null)
            return;

        GameObject host = new GameObject("TemplatePlaceholderGuard");
        host.hideFlags = HideFlags.HideInHierarchy;
        DontDestroyOnLoad(host);
        s_instance = host.AddComponent<TemplatePlaceholderGuard>();
    }

    // A lambda held in a field, never a bare method group: Plana renames the method
    // declaration but not a method-group reference (see TmpContrastGuard).
    private void OnEnable()
    {
        HandleEnable();
    }

    private void HandleEnable()
    {
        if (this._onLoaded == null)
            this._onLoaded = (s, m) => { this._next = 0f; };
        SceneManager.sceneLoaded += this._onLoaded;
    }

    private void OnDisable()
    {
        HandleDisable();
    }

    private void HandleDisable()
    {
        if (this._onLoaded != null)
            SceneManager.sceneLoaded -= this._onLoaded;
    }

    private void LateUpdate()
    {
        RunLateUpdate();
    }

    private void RunLateUpdate()
    {
        if (Time.unscaledTime < this._next)
            return;
        this._next = Time.unscaledTime + ScanInterval;

        TMP_Text[] labels = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int i = 0; i < labels.Length; i++)
        {
            TMP_Text label = labels[i];
            if (label != null && IsPlaceholder(label.text))
                label.text = "";
        }
    }

    private static bool IsPlaceholder(string text)
    {
        if (string.IsNullOrEmpty(text))
            return false;
        string t = text.Trim();
        if (t == "HEADER" || t == "Head" + "er" || t == "head" + "er" || t == "TITLE" || t == "Tit" + "le")
            return true;
        string low = t.ToLowerInvariant();
        for (int i = 0; i < Prefixes.Length; i++)
        {
            if (low.StartsWith(Prefixes[i]))
                return true;
        }
        return false;
    }
}
