using UnityEngine;

namespace CancerGame.Audio
{
    /// <summary>
    /// Calm, procedural audio manager generating soft empathetic chimes and gentle warm ambient pad.
    /// Zero external audio dependencies; never plays harsh or stressful sound effects.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private AudioSource _sfxSource;
        private AudioSource _ambientSource;
        private AudioClip _clickClip;
        private AudioClip _chimeClip;
        private AudioClip _softWarnClip;
        private AudioClip _ambientPadClip;

        private const int SampleRate = 22050;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;
            _sfxSource.volume = 0.25f;

            _ambientSource = gameObject.AddComponent<AudioSource>();
            _ambientSource.playOnAwake = false;
            _ambientSource.loop = true;
            _ambientSource.volume = 0.08f;

            _clickClip = CreateSoftToneClip("SoftClick", 523.25f, 0.08f, 0.45f);
            _chimeClip = CreateChordClip("PositiveChime", new[] { 523.25f, 659.25f, 783.99f }, 0.35f, 0.35f);
            _softWarnClip = CreateSoftToneClip("SoftWarn", 329.63f, 0.16f, 0.35f);
            _ambientPadClip = CreateAmbientPadClip("CalmAmbientPad", 6.0f);

            _ambientSource.clip = _ambientPadClip;
            _ambientSource.Play();
        }

        public void PlayClick()
        {
            if (_sfxSource != null && _clickClip != null)
                _sfxSource.PlayOneShot(_clickClip, 0.55f);
        }

        public void PlayPositiveChime()
        {
            if (_sfxSource != null && _chimeClip != null)
                _sfxSource.PlayOneShot(_chimeClip, 0.7f);
        }

        public void PlaySoftWarn()
        {
            if (_sfxSource != null && _softWarnClip != null)
                _sfxSource.PlayOneShot(_softWarnClip, 0.55f);
        }

        private static AudioClip CreateSoftToneClip(string name, float freqHz, float durationSec, float peak)
        {
            int samples = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSec));
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Sin(Mathf.PI * (i / (float)samples));
                data[i] = Mathf.Sin(2f * Mathf.PI * freqHz * t) * env * env * peak;
            }
            AudioClip clip = AudioClip.Create(name, samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateChordClip(string name, float[] freqs, float durationSec, float peak)
        {
            int samples = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSec));
            float[] data = new float[samples];
            float invCount = 1f / Mathf.Max(1, freqs.Length);
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float u = i / (float)samples;
                float attack = Mathf.Clamp01(u * 10f);
                float decay = Mathf.Pow(1f - u, 1.8f);
                float sum = 0f;
                for (int f = 0; f < freqs.Length; f++)
                {
                    sum += Mathf.Sin(2f * Mathf.PI * freqs[f] * t);
                }
                data[i] = sum * invCount * attack * decay * peak;
            }
            AudioClip clip = AudioClip.Create(name, samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateAmbientPadClip(string name, float durationSec)
        {
            int samples = Mathf.RoundToInt(SampleRate * durationSec);
            float[] data = new float[samples];
            // Soft warm Cmaj9 drone with loop-seamless exact integer cycles over 6 seconds
            float[] freqs = { 130.8333f, 196.0f, 247.0f, 293.6667f };
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float lfo = 0.85f + 0.15f * Mathf.Sin(2f * Mathf.PI * (t / durationSec));
                float sum = 0f;
                for (int f = 0; f < freqs.Length; f++)
                {
                    sum += Mathf.Sin(2f * Mathf.PI * freqs[f] * t);
                }
                data[i] = (sum / freqs.Length) * 0.25f * lfo;
            }
            AudioClip clip = AudioClip.Create(name, samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
