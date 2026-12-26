// SFXPoolPlayer.cs — Lightweight Round-Robin AudioSource SFX Pool (CC0)
// Written to Unity 2022 / Unity 6 AudioSource specifications.
// Recommended Import Settings: Force To Mono = ON, Load Type = Decompress On Load (UI/Combat).
using UnityEngine;

public class SFXPoolPlayer : MonoBehaviour
{
    [SerializeField] private int poolSize = 8;
    [SerializeField, Range(0f, 0.25f)] private float defaultPitchJitter = 0.06f;

    private AudioSource[] _sources;
    private int _cursor;

    private void Awake()
    {
        _sources = new AudioSource[Mathf.Max(1, poolSize)];
        for (int i = 0; i < _sources.Length; i++)
        {
            var src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            _sources[i] = src;
        }
    }

    public void PlaySFX(AudioClip clip, float volume = 0.9f, float pitchJitter = -1f)
    {
        if (clip == null || _sources == null || _sources.Length == 0) return;
        float jitter = pitchJitter < 0f ? defaultPitchJitter : pitchJitter;
        AudioSource src = _sources[_cursor];
        _cursor = (_cursor + 1) % _sources.Length;
        src.pitch = jitter > 0f ? 1f + Random.Range(-jitter, jitter) : 1f;
        src.PlayOneShot(clip, Mathf.Clamp01(volume));
    }
}
