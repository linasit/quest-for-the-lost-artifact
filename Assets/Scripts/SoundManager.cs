using System.Collections.Generic;
using UnityEngine;

public static class SoundManager
{
    private static readonly Dictionary<string, AudioClip> Clips = new Dictionary<string, AudioClip>();
    private static AudioSource source;

    public static void Play(string soundName)
    {
        EnsureSource();
        AudioClip clip;

        if (!Clips.TryGetValue(soundName, out clip))
        {
            clip = CreateClip(soundName);
            Clips[soundName] = clip;
        }

        if (clip != null)
        {
            source.PlayOneShot(clip);
        }
    }

    private static void EnsureSource()
    {
        if (source != null)
        {
            return;
        }

        GameObject soundObject = new GameObject("SoundManager");
        source = soundObject.AddComponent<AudioSource>();
        UnityEngine.Object.DontDestroyOnLoad(soundObject);
    }

    private static AudioClip CreateClip(string soundName)
    {
        const int sampleRate = 22050;
        float duration = 0.15f;
        float startFrequency = 440f;
        float endFrequency = 440f;
        float volume = 0.25f;

        switch (soundName)
        {
            case "attack":
                duration = 0.08f;
                startFrequency = 700f;
                endFrequency = 300f;
                volume = 0.2f;
                break;
            case "special":
                duration = 0.25f;
                startFrequency = 300f;
                endFrequency = 900f;
                volume = 0.25f;
                break;
            case "hit":
                duration = 0.1f;
                startFrequency = 180f;
                endFrequency = 90f;
                volume = 0.3f;
                break;
            case "pickup":
                duration = 0.18f;
                startFrequency = 800f;
                endFrequency = 1200f;
                volume = 0.2f;
                break;
            case "levelup":
                duration = 0.45f;
                startFrequency = 523f;
                endFrequency = 1046f;
                volume = 0.25f;
                break;
            case "quest":
                duration = 0.35f;
                startFrequency = 440f;
                endFrequency = 880f;
                volume = 0.25f;
                break;
        }

        int sampleCount = Mathf.Max(1, Mathf.RoundToInt(duration * sampleRate));
        float[] samples = new float[sampleCount];
        float phase = 0f;

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleCount;
            float frequency = Mathf.Lerp(startFrequency, endFrequency, t);
            phase += 2f * Mathf.PI * frequency / sampleRate;
            samples[i] = Mathf.Sin(phase) * volume * (1f - t);
        }

        AudioClip clip = AudioClip.Create(soundName, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
