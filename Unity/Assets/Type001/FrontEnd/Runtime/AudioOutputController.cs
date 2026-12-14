using System;
using System.Threading;
using UnityEngine;

namespace SinMage.Type001.FrontEnd
{
    [DisallowMultipleComponent, RequireComponent(typeof(AudioListener))]
    public sealed class AudioOutputController : MonoBehaviour
    {
        private const string Prefix = "Type001.FrontEnd.Audio.v1.";
        [Tooltip("Optional menu soundtrack. Leave empty until the owner supplies the backtrack.")]
        [SerializeField] private AudioClip menuBacktrack;
        private StereoToneProcessor processor;
        private int sampleRate;
        private AudioSource music;
        private AudioSource speakerTest;
        private AudioClip testClip;
        private bool testing;
        private bool dirty;

        public AudioPreferences Preferences { get; private set; }
        public bool IsTesting => testing;

        private void Awake()
        {
            Preferences = new AudioPreferences(
                PlayerPrefs.GetFloat(Prefix + "Master", AudioPreferences.DefaultMaster),
                PlayerPrefs.GetFloat(Prefix + "Treble", 0f),
                PlayerPrefs.GetFloat(Prefix + "Bass", 0f),
                PlayerPrefs.GetFloat(Prefix + "Balance", 0f));
            processor = new StereoToneProcessor(Preferences);
            sampleRate = AudioSettings.outputSampleRate;
            music = CreateSource("Menu Backtrack");
            speakerTest = CreateSource("Speaker Test");
            if (menuBacktrack != null)
            {
                music.clip = menuBacktrack;
                music.loop = true;
                music.Play();
            }
            AudioSettings.OnAudioConfigurationChanged += AudioConfigurationChanged;
        }

        private AudioSource CreateSource(string objectName)
        {
            var child = new GameObject(objectName);
            child.transform.SetParent(transform, false);
            var source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            return source;
        }

        public void Apply(AudioPreferences value)
        {
            if (value == null) return;
            Preferences = value;
            processor?.SetPreferences(value);
            dirty = true;
        }

        public void Save()
        {
            if (!dirty || Preferences == null) return;
            PlayerPrefs.SetFloat(Prefix + "Master", Preferences.Master);
            PlayerPrefs.SetFloat(Prefix + "Treble", Preferences.Treble);
            PlayerPrefs.SetFloat(Prefix + "Bass", Preferences.Bass);
            PlayerPrefs.SetFloat(Prefix + "Balance", Preferences.Balance);
            PlayerPrefs.Save();
            dirty = false;
        }

        public void ToggleSpeakerTest()
        {
            if (testing) { StopSpeakerTest(); return; }
            if (testClip == null) testClip = CreateTestClip();
            music.Pause();
            speakerTest.clip = testClip;
            testing = true;
            speakerTest.Play();
        }

        public void StopSpeakerTest()
        {
            if (!testing) return;
            speakerTest.Stop();
            testing = false;
            music.UnPause();
        }

        private AudioClip CreateTestClip()
        {
            int rate = Math.Max(8000, Volatile.Read(ref sampleRate));
            int frames = (int)(rate * 3.6);
            var samples = new float[frames * 2];
            for (int i = 0; i < frames; i++)
            {
                double time = (double)i / rate;
                int segment = Math.Min(2, (int)(time / 1.2));
                double localTime = time - segment * 1.2;
                double fade = Math.Max(0.0, Math.Min(1.0, Math.Min(localTime, 1.2 - localTime) / 0.02));
                float sample = (float)(0.025 * fade * (Math.Sin(2 * Math.PI * 100 * time) +
                    Math.Sin(2 * Math.PI * 1000 * time) + Math.Sin(2 * Math.PI * 6000 * time)));
                samples[2 * i] = segment == 1 ? 0f : sample;
                samples[2 * i + 1] = segment == 0 ? 0f : sample;
            }
            var clip = AudioClip.Create("Speaker check - Left, Right, Both", frames, 2, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void Update()
        {
            if (testing && !speakerTest.isPlaying) StopSpeakerTest();
        }

        private void AudioConfigurationChanged(bool deviceChanged)
        {
            StopSpeakerTest();
            Volatile.Write(ref sampleRate, AudioSettings.outputSampleRate);
            processor?.RequestReset();
            if (testClip != null) Destroy(testClip);
            testClip = null;
        }

        private void OnAudioFilterRead(float[] data, int channels)
        {
            // Unity invokes this on its audio thread: no Unity API, IO, or allocations.
            processor?.Process(data, channels, Volatile.Read(ref sampleRate));
        }

        private void OnApplicationPause(bool paused) { if (paused) Save(); }
        private void OnApplicationQuit() => Save();
        private void OnDestroy()
        {
            AudioSettings.OnAudioConfigurationChanged -= AudioConfigurationChanged;
            Save();
            if (testClip != null) Destroy(testClip);
        }
    }
}
