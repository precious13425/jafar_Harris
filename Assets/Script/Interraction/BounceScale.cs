using System.Collections;
using UnityEngine;

/// <summary>
/// Simple bounce/punch scale. Works on UI (RectTransform) and world objects.
/// Add it to any object, then call Play() from code, a UnityEvent, or a Button OnClick.
/// </summary>
[DisallowMultipleComponent]
public class BounceScale : MonoBehaviour
{
    public enum ScaleSpace { Local, World }

    [Header("Target")]
    [Tooltip("Leave empty to use this object's transform.")]
    [SerializeField] private Transform target;
    [SerializeField] private ScaleSpace space = ScaleSpace.Local;

    [Header("Bounce")]
    [Tooltip("How much the scale changes at the peak. 0.2 = +20%.")]
    [SerializeField] private float amount = 0.2f;
    [SerializeField] private float duration = 0.4f;
    [Tooltip("Applied per axis. Use (1,1,0) to skip Z on UI/2D, or (0,1,0) for a vertical-only bounce.")]
    [SerializeField] private Vector3 axisMask = Vector3.one;
    [Tooltip("0 -> 1 over the duration. Value is the bounce strength (1 = full 'amount', can go negative for squash).")]
    [SerializeField] private AnimationCurve curve = DefaultCurve();

    [Header("Behaviour")]
    [SerializeField] private bool playOnEnable = false;
    [SerializeField] private bool useUnscaledTime = true; // good for UI while paused

    private Vector3 baseScale;
    private Coroutine routine;
    private bool isPlaying;

    private Transform T => target != null ? target : transform;

    private void Reset()
    {
        curve = DefaultCurve();
    }

    private void OnEnable()
    {
        if (playOnEnable) Play();
    }

    private void OnDisable()
    {
        // Make sure we never leave the object stuck mid-bounce.
        Stop(true);
    }

    /// <summary>Play the bounce using the inspector settings.</summary>
    public void Play()
    {
        Play(amount, duration);
    }

    /// <summary>Play with a custom amount/duration (e.g. stronger bounce on a crit).</summary>
    public void Play(float customAmount, float customDuration)
    {
        if (!gameObject.activeInHierarchy) return;

        // Restore first so a retrigger mid-bounce never drifts the base scale.
        if (isPlaying) Stop(true);

        baseScale = GetScale();
        routine = StartCoroutine(Run(customAmount, Mathf.Max(0.01f, customDuration)));
    }

    /// <summary>Stop the bounce. If restore is true, snaps back to the original scale.</summary>
    public void Stop(bool restore = true)
    {
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
        }

        if (isPlaying && restore) SetScale(baseScale);
        isPlaying = false;
    }

    private IEnumerator Run(float punch, float time)
    {
        isPlaying = true;
        float elapsed = 0f;

        while (elapsed < time)
        {
            elapsed += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            float strength = curve.Evaluate(Mathf.Clamp01(elapsed / time)) * punch;

            Vector3 mult = new Vector3(
                1f + strength * axisMask.x,
                1f + strength * axisMask.y,
                1f + strength * axisMask.z);

            SetScale(Vector3.Scale(baseScale, mult));
            yield return null;
        }

        SetScale(baseScale);
        isPlaying = false;
        routine = null;
    }

    private Vector3 GetScale()
    {
        return space == ScaleSpace.Local ? T.localScale : T.lossyScale;
    }

    private void SetScale(Vector3 scale)
    {
        if (space == ScaleSpace.Local)
        {
            T.localScale = scale;
            return;
        }

        // lossyScale is read-only, so convert the desired world scale into a local scale.
        Transform parent = T.parent;
        if (parent == null)
        {
            T.localScale = scale;
            return;
        }

        Vector3 p = parent.lossyScale;
        T.localScale = new Vector3(
            p.x != 0f ? scale.x / p.x : scale.x,
            p.y != 0f ? scale.y / p.y : scale.y,
            p.z != 0f ? scale.z / p.z : scale.z);
    }

    // Quick overshoot, small undershoot, settle at rest.
    private static AnimationCurve DefaultCurve()
    {
        return new AnimationCurve(
            new Keyframe(0f, 0f),
            new Keyframe(0.3f, 1f),
            new Keyframe(0.6f, -0.3f),
            new Keyframe(0.85f, 0.1f),
            new Keyframe(1f, 0f));
    }
}
