using UnityEngine;

/// <summary>
/// AudioManager Singleton — menghasilkan semua SFX secara PROSEDURAL (tanpa file audio!).
/// Cukup panggil AudioManager.Instance.PlaySlice(), PlayBoom(), dll dari script manapun.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private AudioSource sfxSource;

    // Generated clips
    private AudioClip clipSlice;
    private AudioClip clipBoom;
    private AudioClip clipGameStart;
    private AudioClip clipGameOver;
    private AudioClip clipCountdownBeep;
    private AudioClip clipCountdownGo;
    private AudioClip clipGoldenSlice;
    private AudioClip[] clipComboTones; // 10 nada naik

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        // Generate semua klip secara prosedural
        clipSlice         = GenerateSlice();
        clipBoom          = GenerateBoom();
        clipGameStart     = GenerateAscendingArpeggio(new float[]{ 261f, 329f, 392f, 523f }, 0.18f, 0.5f);
        clipGameOver      = GenerateAscendingArpeggio(new float[]{ 392f, 329f, 261f, 196f }, 0.18f, 0.45f);
        clipCountdownBeep = GenerateBeep(440f, 0.12f);
        clipCountdownGo   = GenerateBeep(880f, 0.18f);
        clipGoldenSlice   = GenerateGoldenChime();

        float[] comboNotes = { 261f, 294f, 330f, 349f, 392f, 440f, 494f, 523f, 587f, 659f };
        clipComboTones = new AudioClip[comboNotes.Length];
        for (int i = 0; i < comboNotes.Length; i++)
            clipComboTones[i] = GenerateTone(comboNotes[i], 0.15f);

        Debug.Log("[AudioManager] Semua SFX prosedural berhasil di-generate!");
    }

    // ===================== PUBLIC PLAYBACK METHODS =====================

    public void PlaySlice()          => PlayClip(clipSlice, 0.65f);
    public void PlayBoom()           => PlayClip(clipBoom,  0.85f);
    public void PlayGameStart()      => PlayClip(clipGameStart, 0.7f);
    public void PlayGameOver()       => PlayClip(clipGameOver,  0.7f);
    public void PlayCountdownBeep()  => PlayClip(clipCountdownBeep, 0.8f);
    public void PlayCountdownGo()    => PlayClip(clipCountdownGo,   1.0f);
    public void PlayGoldenSlice()    => PlayClip(clipGoldenSlice,   0.9f);


    public void PlayComboTone(int comboLevel)
    {
        int idx = Mathf.Clamp(comboLevel - 1, 0, clipComboTones.Length - 1);
        PlayClip(clipComboTones[idx], Mathf.Clamp(0.4f + comboLevel * 0.06f, 0.4f, 1f));
    }

    private void PlayClip(AudioClip clip, float volume)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip, volume);
    }

    // ===================== PROCEDURAL AUDIO GENERATORS =====================

    // Whoosh: high-freq tone + broadband noise, pitch descending — efek tebasan
    private static AudioClip GenerateSlice()
    {
        int rate = 44100; float dur = 0.22f; int n = (int)(rate * dur);
        float[] s = new float[n];
        System.Random rng = new System.Random(1);
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / n;
            float env = Mathf.Pow(1f - t, 1.8f) * Mathf.Min(t * 20f, 1f);
            float freq = Mathf.Lerp(1100f, 300f, t);
            float tone  = Mathf.Sin(2f * Mathf.PI * freq * i / rate);
            float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
            s[i] = (tone * 0.35f + noise * 0.65f) * env * 0.55f;
        }
        var c = AudioClip.Create("Slice", n, 1, rate, false);
        c.SetData(s, 0); return c;
    }

    // Boom: low sub-bass + explosion noise — efek bom
    private static AudioClip GenerateBoom()
    {
        int rate = 44100; float dur = 0.6f; int n = (int)(rate * dur);
        float[] s = new float[n];
        System.Random rng = new System.Random(2);
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / n;
            float env = Mathf.Pow(1f - t, 1.4f) * Mathf.Min(t * 40f, 1f);
            float bass = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(100f, 30f, t) * i / rate);
            float sub  = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(60f, 15f, t)  * i / rate);
            float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
            s[i] = (bass * 0.35f + sub * 0.30f + noise * 0.35f) * env * 0.80f;
        }
        var c = AudioClip.Create("Boom", n, 1, rate, false);
        c.SetData(s, 0); return c;
    }

    // Arpeggio: serangkaian nada — untuk start/gameover/countdown
    private static AudioClip GenerateAscendingArpeggio(float[] notes, float noteDur, float totalDur)
    {
        int rate = 44100; int n = (int)(rate * totalDur);
        float[] s = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / rate;
            int noteIdx = Mathf.Min((int)(t / noteDur), notes.Length - 1);
            float noteT = (t - noteIdx * noteDur) / noteDur;
            float env = Mathf.Min(noteT * 12f, 1f) * Mathf.Pow(1f - noteT, 0.4f);
            float freq = notes[noteIdx];
            float tone = Mathf.Sin(2f * Mathf.PI * freq * i / rate);
            float harm = Mathf.Sin(4f * Mathf.PI * freq * i / rate) * 0.25f;
            s[i] = (tone + harm) * env * 0.5f;
        }
        var c = AudioClip.Create("Arpeggio", n, 1, rate, false);
        c.SetData(s, 0); return c;
    }

    // Single beep — untuk countdown
    private static AudioClip GenerateBeep(float freq, float dur)
    {
        int rate = 44100; int n = (int)(rate * dur);
        float[] s = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / n;
            float env = Mathf.Min(t * 20f, 1f) * Mathf.Pow(1f - t, 2f);
            float tone = Mathf.Sin(2f * Mathf.PI * freq * i / rate);
            float harm = Mathf.Sin(4f * Mathf.PI * freq * i / rate) * 0.2f;
            s[i] = (tone + harm) * env * 0.7f;
        }
        var c = AudioClip.Create("Beep", n, 1, rate, false);
        c.SetData(s, 0); return c;
    }

    // Single tone with harmonics — untuk combo feedback
    private static AudioClip GenerateTone(float freq, float dur)
    {
        int rate = 44100; int n = (int)(rate * dur);
        float[] s = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / n;
            float env = Mathf.Min(t * 15f, 1f) * Mathf.Pow(1f - t, 0.6f);
            float tone = Mathf.Sin(2f * Mathf.PI * freq * i / rate);
            float h2   = Mathf.Sin(4f * Mathf.PI * freq * i / rate) * 0.30f;
            float h3   = Mathf.Sin(6f * Mathf.PI * freq * i / rate) * 0.15f;
            s[i] = (tone + h2 + h3) * env * 0.45f;
        }
        var c = AudioClip.Create("Tone", n, 1, rate, false);
        c.SetData(s, 0); return c;
    }

    // Glistening / magical chime for Golden Fruit slice
    private static AudioClip GenerateGoldenChime()
    {
        int rate = 44100; float dur = 0.8f; int n = (int)(rate * dur);
        float[] s = new float[n];
        float[] freqs = { 523.25f, 659.25f, 783.99f, 1046.50f }; // C5, E5, G5, C6 arpeggio mixed
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / n;
            float env = Mathf.Pow(1f - t, 2.0f) * Mathf.Min(t * 30f, 1f);
            
            float mix = 0f;
            for (int k = 0; k < freqs.Length; k++)
            {
                // Delay 50ms per tone to create arpeggio roll
                float delay = k * 0.05f * rate;
                if (i >= delay)
                {
                    float toneT = (i - delay) / (rate * (dur - k * 0.05f));
                    float toneEnv = Mathf.Pow(1f - toneT, 2.5f);
                    mix += Mathf.Sin(2f * Mathf.PI * freqs[k] * (i - delay) / rate) * toneEnv * 0.25f;
                }
            }
            float tremolo = 1f + 0.3f * Mathf.Sin(2f * Mathf.PI * 18f * t);
            s[i] = mix * env * tremolo * 0.7f;
        }
        var c = AudioClip.Create("GoldenChime", n, 1, rate, false);
        c.SetData(s, 0); return c;
    }

}
