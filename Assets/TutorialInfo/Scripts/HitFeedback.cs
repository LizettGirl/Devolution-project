using System.Collections;
using UnityEngine;

public class HitFeedback : MonoBehaviour
{
    [Header("Visual")]
    public Renderer[] renderers;
    public Transform visual;

    [Header("Flash")]
    public Color hitColor = new Color(1f, 0.35f, 0.35f);
    public float flashDuration = 0.12f;

    [Header("Shake")]
    public float shakeAngle = 8f;
    public float shakeDuration = 0.18f;

    private MaterialPropertyBlock block;
    private Coroutine hitRoutine;
    private Quaternion originalRotation;

    private static readonly int BaseColor =
        Shader.PropertyToID("_BaseColor");

    private static readonly int ColorProperty =
        Shader.PropertyToID("_Color");

    void Awake()
    {
        block = new MaterialPropertyBlock();

        if (visual == null)
            visual = transform;

        if (renderers == null || renderers.Length == 0)
            renderers = GetComponentsInChildren<Renderer>();

        originalRotation = visual.localRotation;
    }

    public void PlayHit()
    {
        if (hitRoutine != null)
            StopCoroutine(hitRoutine);

        hitRoutine = StartCoroutine(HitRoutine());
    }

    IEnumerator HitRoutine()
    {
        float elapsed = 0f;
        float duration = Mathf.Max(flashDuration, shakeDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float flashProgress = Mathf.Clamp01(
                elapsed / Mathf.Max(flashDuration, 0.01f)
            );

            float shakeProgress = Mathf.Clamp01(
                elapsed / Mathf.Max(shakeDuration, 0.01f)
            );

            // Вспышка
            float flash = 1f - flashProgress;

            foreach (Renderer rend in renderers)
            {
                if (rend == null)
                    continue;

                rend.GetPropertyBlock(block);
                Color color = Color.Lerp(
                    Color.white,
                    hitColor,
                    flash
                );

                block.SetColor(BaseColor, color);
                block.SetColor(ColorProperty, color);
                rend.SetPropertyBlock(block);
            }

            // Лёгкое покачивание модели вокруг оси Z
            float angle = Mathf.Sin(
                elapsed * 35f
            ) * shakeAngle * (1f - shakeProgress);

            visual.localRotation =
                originalRotation * Quaternion.Euler(0f, 0f, angle);

            yield return null;
        }

        foreach (Renderer rend in renderers)
        {
            if (rend != null)
                rend.SetPropertyBlock(null);
        }

        visual.localRotation = originalRotation;
        hitRoutine = null;
    }

    void OnDisable()
    {
        if (hitRoutine != null)
            StopCoroutine(hitRoutine);

        hitRoutine = null;

        if (renderers != null)
        {
            foreach (Renderer rend in renderers)
            {
                if (rend != null)
                    rend.SetPropertyBlock(null);
            }
        }

        if (visual != null)
            visual.localRotation = originalRotation;
    }
}