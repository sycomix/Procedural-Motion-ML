using UnityEngine;

namespace ProcMo.Runtime.Audio
{
    [RequireComponent(typeof(AudioSource))]
    [RequireComponent(typeof(Animator))]
    public class AudioDanceController : MonoBehaviour
    {
        public AudioSource source;
        [Range(64, 8192)] public int spectrumSize = 512;
        public FFTWindow fftWindow = FFTWindow.BlackmanHarris;
        private float[] spectrum;
        private Animator animator;

        [Header("Dance mapping")]
        [Tooltip("Animator float parameter name that will receive dance energy (0..1)")]
        public string danceParameter = "DanceIntensity";

        [Header("Beat detection")]
        [Tooltip("Simple beat detection smoothing time (seconds)")]
        public float beatSmoothTime = 0.1f;
        private float beatSmooth;

        private void Awake()
        {
            if (source == null) source = GetComponent<AudioSource>();
            animator = GetComponent<Animator>();
            spectrum = new float[spectrumSize];
        }

        private void Update()
        {
            if (source == null || !source.isPlaying) return;
            source.GetSpectrumData(spectrum, 0, fftWindow);

            // compute energy in low frequency band
            int lowBand = Mathf.Clamp(spectrumSize / 8, 1, spectrumSize);
            float energy = 0f;
            for (int i = 0; i < lowBand; i++) energy += spectrum[i];
            energy /= lowBand; // average

            // simple dynamic range compression and smoothing for animator input
            float mapped = Mathf.Clamp01(energy * 50f); // 50 empirically maps energy to a useful range
            beatSmooth = Mathf.Lerp(beatSmooth, mapped, 1f - Mathf.Exp(-beatSmoothTime / Mathf.Max(Time.deltaTime, 0.0001f)));

            if (animator != null && !string.IsNullOrEmpty(danceParameter))
            {
                animator.SetFloat(danceParameter, beatSmooth);
            }
        }
    }
}