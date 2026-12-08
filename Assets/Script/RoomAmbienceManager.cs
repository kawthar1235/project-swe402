using System.Collections.Generic;
using UnityEngine;

public class RoomAmbienceManager : MonoBehaviour
{
    public enum Area
    {
        FirstRoom,
        Corridor,
        TVRoom
    }

    [Header("Background clips")]
    public AudioClip firstRoomSound;
    public AudioClip corridorSound;
    public AudioClip tvRoomSound;

    [Header("Volumes")]
    [Range(0f, 1f)]
    public float firstRoomVolume = 0.18f;

    [Range(0f, 1f)]
    public float corridorVolume = 0.18f;

    [Range(0f, 1f)]
    public float tvRoomVolume = 0.2f;

    [Range(0f, 1f)]
    public float masterVolume = 1f;

    [Header("Transitions")]
    public float fadeSeconds = 2f;
    public Area initialArea = Area.FirstRoom;

    private readonly AudioSource[] sources =
        new AudioSource[3];

    private readonly float[] weights = new float[3];
    private readonly float[] fromWeights = new float[3];
    private readonly float[] targetWeights = new float[3];

    private readonly List<RoomAmbienceZone> zones =
        new List<RoomAmbienceZone>();

    private Area currentArea;
    private double transitionStart;
    private float transitionDuration;

    private bool hasEnteredZone;
    private bool monsterDefeated;

    private Transform playerRoot;

    private void Awake()
    {
        playerRoot = ChestPuzzleTools.Player(
            ChestPuzzleTools.ResolveCamera(null));

        for (int i = 0; i < sources.Length; i++)
        {
            AudioSource source =
                gameObject.AddComponent<AudioSource>();

            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.loop = true;
            source.volume = 0f;

            sources[i] = source;
        }

        sources[(int)Area.FirstRoom].clip = firstRoomSound;
        sources[(int)Area.Corridor].clip = corridorSound;
        sources[(int)Area.TVRoom].clip = tvRoomSound;
    }

    private void OnEnable()
    {
        monsterDefeated = false;
        hasEnteredZone = false;

        for (int i = 0; i < sources.Length; i++)
        {
            weights[i] = 0f;
            fromWeights[i] = 0f;
            targetWeights[i] = 0f;

            AudioSource source = sources[i];

            if (source == null)
                continue;

            source.Stop();
            source.volume = 0f;
            source.loop = true;

            // Normal backgrounds remain ready at zero volume.
            if (i != (int)Area.TVRoom && source.clip != null)
                source.Play();
        }

        BeginTransition(initialArea, 0f);
    }

    public void RegisterZone(RoomAmbienceZone zone)
    {
        if (zone == null)
            return;

        hasEnteredZone = true;

        if (!zones.Contains(zone))
            zones.Add(zone);
    }

    public void UnregisterZone(RoomAmbienceZone zone)
    {
        zones.Remove(zone);
    }

    private bool PlayerActuallyInside(RoomAmbienceZone zone)
    {
        if (playerRoot == null)
            return true;

        Collider zoneCollider = zone.GetComponent<Collider>();

        if (zoneCollider == null)
            return true;

        if (!zoneCollider.enabled ||
            !zoneCollider.gameObject.activeInHierarchy)
            return false;

        // Verify the player's current position.
        // This also rejects stale trigger membership after a teleport.
        Vector3 position = playerRoot.position;
        Vector3 closest = zoneCollider.ClosestPoint(position);

        return (closest - position).sqrMagnitude <= 0.0001f;
    }

    private Area GetPlayerArea()
    {
        Area result = hasEnteredZone
            ? Area.Corridor
            : initialArea;

        int highestPriority = int.MinValue;

        foreach (RoomAmbienceZone zone in zones)
        {
            if (zone == null ||
                !zone.isActiveAndEnabled ||
                !zone.IsPlayerInside ||
                !PlayerActuallyInside(zone))
                continue;

            if (zone.priority >= highestPriority)
            {
                highestPriority = zone.priority;
                result = zone.area;
            }
        }

        return result;
    }

    private Area GetDesiredArea()
    {
        Area area = GetPlayerArea();

        if (area == Area.TVRoom && monsterDefeated)
            return Area.Corridor;

        return area;
    }

    // Retained for compatibility with existing gameplay scripts.
    // It cannot start TV ambience while the player is elsewhere.
    public void BeginTVChallenge()
    {
        if (monsterDefeated ||
            GetPlayerArea() != Area.TVRoom ||
            currentArea == Area.TVRoom)
            return;

        EvaluateTransition();
        BeginTransition(Area.TVRoom, fadeSeconds);
    }

    public void OnMonsterDefeated()
    {
        if (monsterDefeated)
            return;

        monsterDefeated = true;

        EvaluateTransition();

        Area desired = GetDesiredArea();

        if (desired != currentArea)
            BeginTransition(desired, fadeSeconds);
    }

    private void Update()
    {
        EvaluateTransition();

        Area desired = GetDesiredArea();

        if (desired != currentArea)
            BeginTransition(desired, fadeSeconds);

        // Apply zero-duration transitions immediately.
        EvaluateTransition();

        for (int i = 0; i < sources.Length; i++)
        {
            float areaVolume = i == (int)Area.FirstRoom
                ? firstRoomVolume
                : i == (int)Area.Corridor
                    ? corridorVolume
                    : tvRoomVolume;

            if (sources[i] != null)
            {
                sources[i].volume =
                    weights[i] *
                    Mathf.Clamp01(areaVolume) *
                    Mathf.Clamp01(masterVolume);
            }
        }

        AudioSource tvSource = sources[(int)Area.TVRoom];

        // Stop and rewind TV ambience once its exit fade ends.
        if (currentArea != Area.TVRoom &&
            TransitionProgress() >= 1f &&
            tvSource != null &&
            tvSource.isPlaying)
        {
            tvSource.Stop();
        }
    }

    private float TransitionProgress()
    {
        if (transitionDuration <= 0f)
            return 1f;

        return Mathf.Clamp01(
            (float)(AudioSettings.dspTime - transitionStart) /
            transitionDuration);
    }

    private void EvaluateTransition()
    {
        float t = Mathf.SmoothStep(
            0f, 1f, TransitionProgress());

        for (int i = 0; i < weights.Length; i++)
        {
            weights[i] = Mathf.Lerp(
                fromWeights[i],
                targetWeights[i],
                t);
        }
    }

    private void BeginTransition(Area area, float duration)
    {
        currentArea = area;
        transitionStart = AudioSettings.dspTime;
        transitionDuration = Mathf.Max(0f, duration);

        for (int i = 0; i < sources.Length; i++)
        {
            fromWeights[i] = weights[i];
            targetWeights[i] = i == (int)area ? 1f : 0f;
        }

        if (area == Area.TVRoom)
        {
            AudioSource tvSource = sources[(int)Area.TVRoom];

            if (tvSource != null && tvSource.clip != null)
            {
                tvSource.Stop();
                tvSource.volume = 0f;
                tvSource.loop = true;
                tvSource.timeSamples = 0;
                tvSource.Play();
            }
        }
    }

    private void OnDisable()
    {
        foreach (AudioSource source in sources)
        {
            if (source != null)
                source.Stop();
        }
    }

    private void OnDestroy()
    {
        foreach (AudioSource source in sources)
        {
            if (source != null)
                Destroy(source);
        }
    }
}