using UnityEngine;

[DisallowMultipleComponent]
public class MonsterChaseSound : MonoBehaviour
{
    [Header("Door that allows sound through walls")]
    public FirstDoor startDoor;

    [Header("Monster sound")]
    public AudioClip monsterSound;

    public float startSeconds = 33f;
    public float endSeconds = 230f;
    public bool loopSegment = true;

    [Range(0f, 1f)]
    public float volume = 0.15f;

    [Header("3D distance")]
    public float minimumDistance = 1f;
    public float maximumDistance = 8f;

    [Header("Wall blocking before the door opens")]
    public Camera playerCamera;
    public Transform playerRoot;
    public Transform soundPoint;

    [Tooltip("Select the layers containing walls and closed doors.")]
    public LayerMask obstructionLayers = ~0;

    public float fadeInSeconds = 0.4f;

    private readonly AudioSource[] speakers =
        new AudioSource[2];

    private bool soundPassesThroughWalls;
    private bool stopped;
    private bool playing;
    private bool loadRequested;

    private float audibleAmount;

    private int startSample;
    private int nextSpeaker;

    private double segmentDuration;
    private double nextStart;

    private void Awake()
    {
        ResolveReferences();

        for (int i = 0; i < speakers.Length; i++)
        {
            AudioSource source =
                gameObject.AddComponent<AudioSource>();

            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.dopplerLevel = 0f;
            source.pitch = 1f;
            source.volume = 0f;

            speakers[i] = source;
        }
    }

    private void ResolveReferences()
    {
        playerCamera =
            ChestPuzzleTools.ResolveCamera(playerCamera);

        if (playerRoot == null && playerCamera != null)
            playerRoot = ChestPuzzleTools.Player(playerCamera);
    }

    // Kept for compatibility with existing room scripts.
    // This does not unlock sound through walls.
    public void BeginChaseSound()
    {
        if (stopped)
            return;

        ResolveReferences();
    }

    // Call when the monster dies.
    public void StopChaseSound()
    {
        stopped = true;
        audibleAmount = 0f;
        StopSources();
    }

    public void ResetForNewAttempt()
    {
        StopSources();

        stopped = false;
        loadRequested = false;
        audibleAmount = 0f;

        // Keep the door unlock if it already happened.
    }

    private Vector3 GetSoundPosition()
    {
        if (soundPoint != null)
            return soundPoint.position;

        return transform.position + Vector3.up;
    }

    private bool HasClearPath()
    {
        if (playerCamera == null)
            return false;

        Vector3 origin = playerCamera.transform.position;
        Vector3 difference = GetSoundPosition() - origin;
        float distance = difference.magnitude;

        if (distance <= 0.01f)
            return true;

        RaycastHit[] hits = Physics.RaycastAll(
            origin,
            difference / distance,
            distance,
            obstructionLayers,
            QueryTriggerInteraction.Ignore);

        foreach (RaycastHit hit in hits)
        {
            Transform hitTransform = hit.collider.transform;

            if (hitTransform == transform ||
                hitTransform.IsChildOf(transform))
                continue;

            if (playerRoot != null &&
                (hitTransform == playerRoot ||
                 hitTransform.IsChildOf(playerRoot)))
                continue;

            if (hitTransform == playerCamera.transform ||
                hitTransform.IsChildOf(playerCamera.transform))
                continue;

            return false;
        }

        return true;
    }

    private void ApplyAudioSettings(float gain)
    {
        Vector3 position = GetSoundPosition();

        foreach (AudioSource source in speakers)
        {
            if (source == null)
                continue;

            source.volume = Mathf.Clamp01(volume) * gain;

            source.minDistance =
                Mathf.Max(0.1f, minimumDistance);

            source.maxDistance = Mathf.Max(
                source.minDistance + 0.1f,
                maximumDistance);
        }

        // Both sources are on this monster, so their 3D position
        // follows the monster automatically.
    }

    private void Update()
    {
        if (stopped)
            return;

        if (playerCamera == null)
            ResolveReferences();

        // Once this door opens, walls never block the sound again.
        if (!soundPassesThroughWalls &&
            startDoor != null &&
            startDoor.IsOpen)
        {
            soundPassesThroughWalls = true;
        }

        bool canHear =
            soundPassesThroughWalls || HasClearPath();

        if (!canHear)
        {
            audibleAmount = 0f;
        }
        else
        {
            audibleAmount = Mathf.MoveTowards(
                audibleAmount,
                1f,
                Time.unscaledDeltaTime /
                Mathf.Max(0.01f, fadeInSeconds));
        }

        ApplyAudioSettings(audibleAmount);

        if (monsterSound == null)
            return;

        if (monsterSound.loadState == AudioDataLoadState.Failed)
        {
            Debug.LogError("Monster audio failed to load.", this);
            StopChaseSound();
            return;
        }

        if (monsterSound.loadState != AudioDataLoadState.Loaded)
        {
            if (!loadRequested)
            {
                loadRequested = true;
                monsterSound.LoadAudioData();
            }

            return;
        }

        // The clip runs even while walls mute it.
        if (!playing)
        {
            StartSegment();
            return;
        }

        double now = AudioSettings.dspTime;

        if (!loopSegment)
        {
            if (now >= nextStart)
                StopChaseSound();

            return;
        }

        double lookAhead =
            System.Math.Min(0.2, segmentDuration * 0.25);

        if (now >= nextStart - lookAhead)
        {
            double scheduledTime =
                System.Math.Max(nextStart, now + 0.03);

            ScheduleSegment(nextSpeaker, scheduledTime);

            nextSpeaker = 1 - nextSpeaker;
            nextStart = scheduledTime + segmentDuration;
        }
    }

    private void StartSegment()
    {
        float start = Mathf.Max(0f, startSeconds);
        float end = Mathf.Min(endSeconds, monsterSound.length);

        if (end <= start || monsterSound.samples < 1)
        {
            Debug.LogWarning(
                "Check monster audio Start Seconds and End Seconds.",
                this);

            StopChaseSound();
            return;
        }

        startSample = Mathf.Clamp(
            Mathf.RoundToInt(start * monsterSound.frequency),
            0,
            monsterSound.samples - 1);

        int endSample = Mathf.Clamp(
            Mathf.RoundToInt(end * monsterSound.frequency),
            startSample + 1,
            monsterSound.samples);

        segmentDuration =
            (endSample - startSample) /
            (double)monsterSound.frequency;

        double firstStart = AudioSettings.dspTime + 0.05;

        ScheduleSegment(0, firstStart);

        nextSpeaker = 1;
        nextStart = firstStart + segmentDuration;
        playing = true;
    }

    private void ScheduleSegment(int index, double startTime)
    {
        AudioSource source = speakers[index];

        source.Stop();
        source.clip = monsterSound;
        source.pitch = 1f;
        source.timeSamples = startSample;
        source.PlayScheduled(startTime);
        source.SetScheduledEndTime(startTime + segmentDuration);
    }

    private void StopSources()
    {
        foreach (AudioSource source in speakers)
        {
            if (source == null)
                continue;

            source.Stop();
            source.volume = 0f;
        }

        playing = false;
    }

    private void OnDisable()
    {
        StopSources();
        audibleAmount = 0f;
    }

    private void OnDestroy()
    {
        foreach (AudioSource source in speakers)
        {
            if (source != null)
                Destroy(source);
        }
    }
}