using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class MonsterHitEffects : MonoBehaviour
{
    private AudioSource speaker;
    private AudioClip generatedScream;
    private AudioClip generatedVictory;

    private Texture2D bloodTexture;
    private Material bloodMaterial;

    private readonly Vector2[] positions =
    {
        new Vector2(0.04f, 0.15f),
        new Vector2(0.18f, 0.03f),
        new Vector2(0.80f, 0.04f),
        new Vector2(0.96f, 0.27f),
        new Vector2(0.05f, 0.78f),
        new Vector2(0.29f, 0.96f),
        new Vector2(0.87f, 0.89f)
    };

    private readonly float[] angles = new float[7];
    private readonly float[] sizes = new float[7];

    private float bloodStart;
    private float bloodDuration;
    private float bloodStrength;

    private void Awake()
    {
        speaker = gameObject.AddComponent<AudioSource>();
        speaker.playOnAwake = false;
        speaker.loop = false;
        speaker.spatialBlend = 0f;
        speaker.ignoreListenerPause = true;

        bloodTexture = MakeBloodTexture();
        generatedScream = MakeSound(true);
        generatedVictory = MakeSound(false);

        Shader shader =
            Shader.Find("Universal Render Pipeline/Particles/Unlit");

        if (shader != null && shader.isSupported)
        {
            bloodMaterial = new Material(shader);
            bloodMaterial.SetTexture("_BaseMap", bloodTexture);
            bloodMaterial.SetColor("_BaseColor", Color.white);
            bloodMaterial.SetFloat("_Surface", 1f);
            bloodMaterial.SetFloat("_Blend", 0f);
            bloodMaterial.SetFloat("_ZWrite", 0f);
            bloodMaterial.SetFloat("_Cull", (float)CullMode.Off);

            bloodMaterial.SetFloat(
                "_SrcBlend", (float)BlendMode.SrcAlpha);

            bloodMaterial.SetFloat(
                "_DstBlend", (float)BlendMode.OneMinusSrcAlpha);

            bloodMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            bloodMaterial.DisableKeyword("_ALPHATEST_ON");
            bloodMaterial.SetOverrideTag("RenderType", "Transparent");
            bloodMaterial.renderQueue = (int)RenderQueue.Transparent;
        }
    }

    public void PlayCaught(
        Camera camera,
        AudioClip customSound,
        float volume,
        float duration,
        float strength)
    {
        PlaySound(customSound != null ? customSound : generatedScream, volume);

        bloodStart = Time.unscaledTime;
        bloodDuration = Mathf.Max(0.2f, duration);
        bloodStrength = Mathf.Clamp01(strength);

        for (int i = 0; i < positions.Length; i++)
        {
            angles[i] = Random.Range(-180f, 180f);
            sizes[i] = Random.Range(0.22f, 0.38f);
        }

        if (camera != null && bloodStrength > 0f)
            EmitBlood(camera);
    }

    public void PlayVictory(AudioClip customSound, float volume)
    {
        bloodDuration = 0f;

        PlaySound(
            customSound != null ? customSound : generatedVictory,
            volume);
    }

    private void PlaySound(AudioClip clip, float volume)
    {
        speaker.Stop();
        speaker.clip = clip;
        speaker.volume = Mathf.Clamp01(volume);
        speaker.Play();
    }

    private void EmitBlood(Camera camera)
    {
        if (bloodMaterial == null)
            return;

        GameObject effect = new GameObject("Caught Blood Particles");
        effect.layer = camera.gameObject.layer;
        effect.transform.SetParent(camera.transform, false);

        effect.transform.localPosition =
            new Vector3(0f, 0f, camera.nearClipPlane + 0.3f);

        ParticleSystem particles =
            effect.AddComponent<ParticleSystem>();

        particles.Stop(
            true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = particles.main;
        main.loop = false;
        main.playOnAwake = false;
        main.duration = 0.1f;
        main.useUnscaledTime = true;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 50;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.7f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.008f, 0.026f);
        main.startColor = new Color(0.48f, 0.012f, 0.02f, bloodStrength);
        main.gravityModifier = 0.15f;

        var emission = particles.emission;
        emission.enabled = false;

        var shape = particles.shape;
        shape.enabled = false;

        Gradient fade = new Gradient();

        fade.SetKeys(
            new[]
            {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(Color.white, 1f)
            },
            new[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0.8f, 0.5f),
                new GradientAlphaKey(0f, 1f)
            });

        var color = particles.colorOverLifetime;
        color.enabled = true;
        color.color = new ParticleSystem.MinMaxGradient(fade);

        ParticleSystemRenderer renderer =
            particles.GetComponent<ParticleSystemRenderer>();

        renderer.sharedMaterial = bloodMaterial;
        renderer.renderMode = ParticleSystemRenderMode.Stretch;
        renderer.lengthScale = 1.2f;
        renderer.velocityScale = 0.025f;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        particles.Play();

        for (int i = 0; i < 35; i++)
        {
            ParticleSystem.EmitParams particle =
                new ParticleSystem.EmitParams();

            particle.position = new Vector3(
                Random.Range(-0.035f, 0.035f),
                Random.Range(-0.025f, 0.035f),
                0f);

            particle.velocity = new Vector3(
                Random.Range(-0.4f, 0.4f),
                Random.Range(-0.15f, 0.4f),
                Random.Range(0.02f, 0.25f));

            particles.Emit(particle, 1);
        }

        StartCoroutine(RemoveParticles(effect));
    }

    private IEnumerator RemoveParticles(GameObject effect)
    {
        yield return new WaitForSecondsRealtime(1.2f);

        if (effect != null)
            Destroy(effect);
    }

    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint ||
            bloodTexture == null ||
            bloodDuration <= 0f ||
            bloodStrength <= 0f)
            return;

        float age = Time.unscaledTime - bloodStart;

        if (age < 0f || age >= bloodDuration)
            return;

        float progress = age / bloodDuration;
        float fadeIn = Mathf.Clamp01(age / 0.05f);

        float fadeOut = 1f - Mathf.SmoothStep(
            0f, 1f, Mathf.InverseLerp(0.4f, 1f, progress));

        Color previousColor = GUI.color;
        Matrix4x4 previousMatrix = GUI.matrix;
        int previousDepth = GUI.depth;

        GUI.depth = -10000;
        GUI.color = new Color(
            0.45f, 0.008f, 0.015f,
            bloodStrength * fadeIn * fadeOut);

        for (int i = 0; i < positions.Length; i++)
        {
            float size = Screen.height * sizes[i];

            Vector2 center = new Vector2(
                Screen.width * positions[i].x,
                Screen.height * positions[i].y + age * (5f + i));

            GUI.matrix = previousMatrix;
            GUIUtility.RotateAroundPivot(angles[i], center);

            GUI.DrawTexture(
                new Rect(
                    center.x - size * 0.5f,
                    center.y - size * 0.5f,
                    size, size),
                bloodTexture,
                ScaleMode.StretchToFill,
                true);
        }

        GUI.matrix = previousMatrix;
        GUI.color = previousColor;
        GUI.depth = previousDepth;
    }

    private Texture2D MakeBloodTexture()
    {
        const int size = 128;

        Texture2D texture = new Texture2D(
            size, size, TextureFormat.RGBA32, false);

        texture.name = "Soft Irregular Blood Splatter";
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        Color[] pixels = new Color[size * size];

        Vector2[] droplets = new Vector2[24];
        float[] radii = new float[24];

        System.Random random = new System.Random(7392);

        for (int i = 0; i < droplets.Length; i++)
        {
            float angle = (float)random.NextDouble() * Mathf.PI * 2f;
            float distance = 0.35f + (float)random.NextDouble() * 0.42f;

            droplets[i] = new Vector2(
                Mathf.Cos(angle), Mathf.Sin(angle)) * distance;

            radii[i] = 0.018f + (float)random.NextDouble() * 0.065f;
        }

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 point = new Vector2(
                    (x + 0.5f) / size * 2f - 1f,
                    (y + 0.5f) / size * 2f - 1f);

                float angle = Mathf.Atan2(point.y, point.x);

                float radius = 0.31f +
                    0.045f * Mathf.Sin(angle * 7f) +
                    0.035f * Mathf.Sin(angle * 13f + 1f);

                float alpha = Mathf.SmoothStep(
                    0f, 1f,
                    Mathf.Clamp01((radius - point.magnitude) / 0.025f));

                for (int i = 0; i < droplets.Length; i++)
                {
                    float distance = Vector2.Distance(point, droplets[i]);

                    float drop = Mathf.SmoothStep(
                        0f, 1f,
                        Mathf.Clamp01((radii[i] - distance) / 0.012f));

                    alpha = Mathf.Max(alpha, drop);
                }

                // Thin trails extending from the main splatter.
                for (int i = 0; i < 4; i++)
                {
                    float length = 0.36f + i * 0.08f;
                    float along = point.y + 0.15f;

                    if (along < 0f || along > length)
                        continue;

                    float centerX = (i - 1.5f) * 0.09f +
                        Mathf.Sin(along * 7f + i) * 0.025f;

                    float width = Mathf.Lerp(
                        0.023f, 0.004f, along / length);

                    float trail = Mathf.Clamp01(
                        (width - Mathf.Abs(point.x - centerX)) / 0.008f);

                    alpha = Mathf.Max(alpha, trail);
                }

                float textureNoise = Mathf.Lerp(
                    0.8f, 1f,
                    Mathf.PerlinNoise(x * 0.14f, y * 0.14f));

                pixels[y * size + x] =
                    new Color(1f, 1f, 1f, alpha * textureNoise);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply(false, true);
        return texture;
    }

    private AudioClip MakeSound(bool scream)
    {
        const int sampleRate = 22050;
        float duration = scream ? 1.1f : 2.2f;

        float[] samples = new float[
            Mathf.CeilToInt(sampleRate * duration)];

        float[] notes = { 220f, 261.63f, 329.63f, 440f };
        System.Random noise = new System.Random(42);

        double phase = 0.0;
        float peak = 0.001f;

        for (int i = 0; i < samples.Length; i++)
        {
            float time = i / (float)sampleRate;
            float value = 0f;

            if (scream)
            {
                float frequency = 320f +
                    240f * Mathf.Sin(time / duration * Mathf.PI) +
                    16f * Mathf.Sin(time * 45f);

                phase += frequency * 2.0 * System.Math.PI / sampleRate;

                value =
                    Mathf.Sin((float)phase) * 0.42f +
                    Mathf.Sin((float)phase * 2f) * 0.25f +
                    Mathf.Sin((float)phase * 3f) * 0.16f +
                    ((float)noise.NextDouble() * 2f - 1f) * 0.12f;

                value *= Mathf.Clamp01(time / 0.025f) *
                    Mathf.Clamp01((duration - time) / 0.35f);
            }
            else
            {
                for (int note = 0; note < notes.Length; note++)
                {
                    float age = time - note * 0.14f;

                    if (age < 0f)
                        continue;

                    value += (
                        Mathf.Sin(age * notes[note] * Mathf.PI * 2f) +
                        0.2f * Mathf.Sin(
                            age * notes[note] * 2.01f * Mathf.PI * 2f)
                    ) * Mathf.Exp(-age * 2.8f) *
                        Mathf.Clamp01(age / 0.008f) * 0.3f;
                }

                value *= Mathf.Clamp01((duration - time) / 0.3f);
            }

            samples[i] = value;
            peak = Mathf.Max(peak, Mathf.Abs(value));
        }

        for (int i = 0; i < samples.Length; i++)
            samples[i] = samples[i] / peak * 0.75f;

        AudioClip clip = AudioClip.Create(
            scream ? "Generated Catch Scream" : "Generated Victory",
            samples.Length, 1, sampleRate, false);

        clip.SetData(samples, 0);
        return clip;
    }

    private void OnDestroy()
    {
        if (bloodMaterial != null)
            Destroy(bloodMaterial);

        if (bloodTexture != null)
            Destroy(bloodTexture);

        if (generatedScream != null)
            Destroy(generatedScream);

        if (generatedVictory != null)
            Destroy(generatedVictory);
    }
}