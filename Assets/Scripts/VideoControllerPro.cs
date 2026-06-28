using TMPro; // Remove this line if you use regular Text instead of TMP
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoControllerPro : MonoBehaviour
{
    [Header("References")]
    public VideoPlayer videoPlayer;
    public Slider videoSlider;
    public Button playButton;      // Separate Play button
    public Button pauseButton;     // Separate Pause button
    public TextMeshProUGUI timeText; // Use Text if not using TMP

    [Header("Seek Settings")]
    public float skipSeconds = 5f;
    [Range(0.1f, 2f)] public float seekSensitivity = 1f;

    private bool isDragging = false;
    private bool isPlaying = true;
    private bool isInitialized = false;
    private double lastFrameTime;

    void Start()
    {
        InitializeVideoPlayer();
        SetupEventListeners();
        UpdateButtonVisibility();
    }

    void InitializeVideoPlayer()
    {
        if (videoPlayer)
        {
            videoPlayer.playOnAwake = false;
            videoPlayer.audioOutputMode = VideoAudioOutputMode.Direct;
            videoPlayer.prepareCompleted += OnVideoPrepared;
            videoPlayer.seekCompleted += OnSeekCompleted;
            videoPlayer.errorReceived += OnVideoError;

        }
    }

    void SetupEventListeners()
    {
        // Add listeners for buttons
        if (playButton)
            playButton.onClick.AddListener(PlayVideo);
        if (pauseButton)
            pauseButton.onClick.AddListener(PauseVideo);

        // Add slider event listeners
        if (videoSlider)
        {
            videoSlider.onValueChanged.AddListener(OnSliderValueChanged);

            // Create trigger for drag events if not present
            var trigger = videoSlider.GetComponent<EventTrigger>();
            if (trigger == null)
                trigger = videoSlider.gameObject.AddComponent<EventTrigger>();

            // Add pointer down event
            var pointerDown = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            pointerDown.callback.AddListener((data) => OnSliderPointerDown());
            trigger.triggers.Add(pointerDown);

            // Add pointer up event
            var pointerUp = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            pointerUp.callback.AddListener((data) => OnSliderPointerUp());
            trigger.triggers.Add(pointerUp);
        }
    }

    void Update()
    {
        if (videoPlayer != null && videoPlayer.isPrepared && videoPlayer.frameCount > 0)
        {
            // Only update slider when user is not dragging and video is playing
            if (!isDragging && videoPlayer.isPlaying)
            {
                float progress = (float)(videoPlayer.time / videoPlayer.length);
                videoSlider.value = Mathf.Lerp(videoSlider.value, progress, Time.deltaTime * 10f);
            }

            // Update displayed time
            UpdateTimeDisplay();
        }
    }

    // --- Video Player Events ---
    private void OnVideoPrepared(VideoPlayer source)
    {
        isInitialized = true;
        videoSlider.interactable = true;
        videoSlider.value = 0f;
        UpdateTimeDisplay();
    }

    private void OnSeekCompleted(VideoPlayer source)
    {
        // Small delay to ensure smooth transition after seeking
        if (isPlaying && !videoPlayer.isPlaying)
        {
            videoPlayer.Play();
        }
    }

    private void OnVideoError(VideoPlayer source, string message)
    {
        Debug.LogError($"Video Player Error: {message}");
    }

    // --- Play/Pause Controls ---
    public void PlayVideo()
    {
        if (videoPlayer == null) return;

        if (!isInitialized)
        {
            videoPlayer.Prepare();
            return;
        }

        videoPlayer.Play();

        isPlaying = true;
        UpdateButtonVisibility();
    }

    public void PauseVideo()
    {
        if (videoPlayer == null) return;

        videoPlayer.Pause();

        isPlaying = false;
        UpdateButtonVisibility();
    }

    public void TogglePlayPause()
    {
        if (isPlaying)
            PauseVideo();
        else
            PlayVideo();
    }

    // --- Slider Controls ---
    private void OnSliderPointerDown()
    {
        isDragging = true;
        if (videoPlayer.isPlaying)
        {
            videoPlayer.Pause();
        }
    }

    private void OnSliderPointerUp()
    {
        if (isDragging)
        {
            SeekToSliderValue();
            isDragging = false;
        }
    }

    private void OnSliderValueChanged(float value)
    {
        if (isDragging && videoPlayer != null && videoPlayer.isPrepared)
        {
            double targetTime = videoPlayer.length * value;
            if (timeText)
                timeText.text = $"{FormatTime(targetTime)} / {FormatTime(videoPlayer.length)}";
        }
    }

    private void SeekToSliderValue()
    {
        if (videoPlayer == null || !videoPlayer.isPrepared) return;

        double targetTime = videoPlayer.length * videoSlider.value;

        // Use frame-accurate seeking for better precision
        videoPlayer.time = targetTime;

        // Resume playing if it was playing before dragging
        if (isPlaying)
        {
            videoPlayer.Play();
        }

        UpdateTimeDisplay();
    }

    // --- Skip Controls ---
    public void SkipForward()
    {
        if (videoPlayer == null || !videoPlayer.isPrepared) return;

        double newTime = Mathf.Min((float)(videoPlayer.time + skipSeconds), (float)videoPlayer.length);
        videoPlayer.time = newTime;
        videoSlider.value = (float)(newTime / videoPlayer.length);
        UpdateTimeDisplay();
    }

    public void SkipBackward()
    {
        if (videoPlayer == null || !videoPlayer.isPrepared) return;

        double newTime = Mathf.Max((float)(videoPlayer.time - skipSeconds), 0f);
        videoPlayer.time = newTime;
        videoSlider.value = (float)(newTime / videoPlayer.length);
        UpdateTimeDisplay();
    }

    // --- Time Display ---
    private void UpdateTimeDisplay()
    {
        if (videoPlayer == null || !videoPlayer.isPrepared) return;

        double currentTime = isDragging ? videoPlayer.length * videoSlider.value : videoPlayer.time;
        double totalTime = videoPlayer.length;

        if (timeText)
            timeText.text = $"{FormatTime(currentTime)} / {FormatTime(totalTime)}";
    }

    private string FormatTime(double seconds)
    {
        int minutes = Mathf.FloorToInt((float)seconds / 60f);
        int secs = Mathf.FloorToInt((float)seconds % 60f);
        return $"{minutes:00}:{secs:00}";
    }

    // --- UI Management ---
    private void UpdateButtonVisibility()
    {
        if (playButton) playButton.gameObject.SetActive(!isPlaying);
        if (pauseButton) pauseButton.gameObject.SetActive(isPlaying);
    }

    // --- Cleanup ---
    void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.prepareCompleted -= OnVideoPrepared;
            videoPlayer.seekCompleted -= OnSeekCompleted;
            videoPlayer.errorReceived -= OnVideoError;
        }

        if (videoSlider)
        {
            videoSlider.onValueChanged.RemoveListener(OnSliderValueChanged);
        }
    }
}