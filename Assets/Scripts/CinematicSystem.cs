using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles cinematic sequences between and during missions.
/// Supports scripted camera movements, dialogue, and transition effects.
/// </summary>
public class CinematicSystem : MonoBehaviour
{
    [Header("Cinematic Settings")]
    [Tooltip("Default cinematic camera duration in seconds")]
    public float cinematicDuration = 5f;

    [Tooltip("Whether to pause gameplay during cinematics")]
    public bool pauseGameplay = true;

    [Tooltip("Camera field of view during cinematics")]
    public float cinematicFOV = 60f;

    [Tooltip("Blend time between normal and cinematic camera")]
    public float cameraBlendTime = 0.5f;

    // Cinematic sequences
    [System.Serializable]
    public class CinematicSequence
    {
        public string cinematicName;
        public bool isOpening = false;
        public bool isMissionBriefing = false;
        public bool isMissionEnd = false;
        public bool isMissionFailure = false;

        [Tooltip("Camera positions (empty gameobjects in scene)")]
        public Transform[] cameraPositions;

        [Tooltip("Duration at each camera position")]
        public float[] positionDurations;

        [Tooltip("UI panels to show/hide")]
        public GameObject[] uiPanels;

        [Tooltip("Audio clips to play")]
        public AudioClip[] audioClips;

        [Tooltip("Text dialogue lines")]
        public string[] dialogueLines;

        [Tooltip("Actions to perform at start/end")]
        public System.Action onStart;
        public System.Action onEnd;
    }

    public CinematicSequence currentCinematic;
    private int currentPositionIndex = 0;
    private Camera mainCamera;
    private bool isCinematicPlaying = false;
    private float timer = 0f;

    void Awake()
    {
        mainCamera = Camera.main;
        if (mainCamera != null)
        {
            mainCamera.fieldOfView = cinematicFOV;
        }
    }

    /// <summary>
    /// Play a cinematic by name
    /// </summary>
    public void PlayCinematic(string cinematicName)
    {
        if (isCinematicPlaying) return;

        // Find the cinematic sequence
        currentCinematic = FindCinematic(cinematicName);
        if (currentCinematic == null)
        {
            Debug.LogWarning($"Cinematic '{cinematicName}' not found");
            return;
        }

        isCinematicPlaying = true;
        timer = 0f;
        currentPositionIndex = 0;

        // Execute onStart action
        currentCinematic.onStart?.Invoke();

        // Disable gameplay if configured
        if (pauseGameplay)
        {
            Time.timeScale = 0f; // Pause the game
        }

        // Start coroutine to play the cinematic
        StartCoroutine(PlayCinematicCoroutine());
    }

    /// <summary>
    /// Find cinematic sequence by name
    /// </summary>
    private CinematicSequence FindCinematic(string name)
    {
        // In a full project, this would search a database or Resources folder
        // For now, return null to indicate it needs to be implemented
        return null;
    }

    /// <summary>
    /// Coroutine to play the cinematic sequence
    /// </summary>
    private IEnumerator PlayCinematicCoroutine()
    {
        while (isCinematicPlaying && currentPositionIndex < currentCinematic.cameraPositions.Length)
        {
            // Update camera position
            if (currentCinematic.cameraPositions[currentPositionIndex] != null)
            {
                // Smoothly transition to camera position
                float startFOV = mainCamera.fieldOfView;
                float targetFOV = currentCinematic.positionDurations.Length > currentPositionIndex ?
                    cinematicFOV : startFOV;

                // Interpolate camera position and rotation
                float elapsed = 0f;
                float duration = (currentPositionIndex < currentCinematic.positionDurations.Length) ?
                    currentCinematic.positionDurations[currentPositionIndex] : cinematicDuration;

                while (elapsed < duration && isCinematicPlaying)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float t = Mathf.Clamp01(elapsed / duration);

                    // Smooth interpolation
                    mainCamera.transform.position = Vector3.Lerp(
                        mainCamera.transform.position,
                        currentCinematic.cameraPositions[currentPositionIndex].position,
                        t);

                    mainCamera.transform.rotation = Quaternion.Slerp(
                        mainCamera.transform.rotation,
                        currentCinematic.cameraPositions[currentPositionIndex].rotation,
                        t);

                    mainCamera.fieldOfView = Mathf.Lerp(startFOV, targetFOV, t);
                    yield return null;
                }
            }

            // Play audio if available
            if (currentCinematic.audioClips != null && currentCinematic.audioClips.Length > 0)
            {
                foreach (var clip in currentCinematic.audioClips)
                {
                    if (clip != null)
                    {
                        AudioSource.PlayClipAtPoint(clip, mainCamera.transform.position);
                    }
                }
            }

            // Display dialogue if available
            if (currentCinematic.dialogueLines != null && currentCinematic.dialogueLines.Length > 0)
            {
                // In full implementation, would display dialogue UI
                for (int i = 0; i < currentCinematic.dialogueLines.Length; i++)
                {
                    Debug.Log($"Cinematic Dialogue {i + 1}: {currentCinematic.dialogueLines[i]}");
                }
            }

            currentPositionIndex++;
        }

        // Cinematic complete
        isCinematicPlaying = false;

        // Re-enable gameplay
        if (pauseGameplay)
        {
            Time.timeScale = 1f;
        }

        // Execute onEnd action
        currentCinematic.onEnd?.Invoke();

        // Load next scene or continue
        // In full implementation, would handle scene transitions
        Debug.Log($"Cinematic '{currentCinematic.cinematicName}' complete");
    }

    /// <summary>
    /// Skip the current cinematic
    /// </summary>
    public void SkipCinematic()
    {
        isCinematicPlaying = false;
        Time.timeScale = 1f;
        currentPositionIndex = currentCinematic.cameraPositions.Length;
        Debug.Log("Cinematic skipped");
    }

    /// <summary>
    /// Pause the cinematic at current position
    /// </summary>
    public void PauseCinematic()
    {
        // Implementation for pausing cinematics
    }

    /// <summary>
    /// Resume the cinematic from paused position
    /// </summary>
    public void ResumeCinematic()
    {
        // Implementation for resuming cinematics
    }

    void OnDisable()
    {
        // Ensure gameplay is resumed
        if (isCinematicPlaying && pauseGameplay)
        {
            Time.timeScale = 1f;
        }
    }
}