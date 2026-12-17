#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using SizzleStreet.Core;
using UnityEngine;

namespace SizzleStreet.Game
{
    /// <summary>
    /// Plays the sounds in Assets/Resources/Sounds (made by audio/build.mjs) and remembers the on/off choices.
    /// A missing sound is only a warning: the game must stay playable without any.
    /// </summary>
    internal sealed class Sounds
    {
        private const string SoundKey = "sound", MusicKey = "music";
        private const float MusicVolume = 0.35f, SizzleVolume = 0.4f;

        private readonly Dictionary<string, AudioClip?> _clips = new Dictionary<string, AudioClip?>();
        private readonly AudioSource _effects, _sizzle, _music;
        private StationState[] _stations = Array.Empty<StationState>();
        private int _lastSecond;

        public Sounds(GameObject owner)
        {
            if (UnityEngine.Object.FindAnyObjectByType<AudioListener>() == null) owner.AddComponent<AudioListener>();
            _effects = owner.AddComponent<AudioSource>();
            _effects.playOnAwake = false;
            _sizzle = Loop(owner, "sizzle", 0);
            _music = Loop(owner, "music", MusicVolume);
            SoundOn = PlayerPrefs.GetInt(SoundKey, 1) == 1;
            MusicOn = PlayerPrefs.GetInt(MusicKey, 1) == 1;
            if (MusicOn) _music.Play();
        }

        public bool SoundOn { get; private set; }
        public bool MusicOn { get; private set; }

        public void ToggleSound()
        {
            SoundOn = !SoundOn;
            Remember(SoundKey, SoundOn);
            if (SoundOn) Play("tap");
            else _effects.Stop();
        }

        public void ToggleMusic()
        {
            MusicOn = !MusicOn;
            Remember(MusicKey, MusicOn);
            if (MusicOn) _music.Play();
            else _music.Pause();
        }

        public void Play(string name)
        {
            if (!SoundOn) return;
            var clip = Get(name);
            if (clip != null) _effects.PlayOneShot(clip);
        }

        /// <summary>Call every frame in the kitchen: sizzles while food cooks, and rings when it is ready or burnt.</summary>
        public void Cooking(IReadOnlyList<CookingStation> stations, float deltaSeconds)
        {
            if (_stations.Length != stations.Count) _stations = new StationState[stations.Count];
            for (var i = 0; i < stations.Count; i++)
            {
                var state = stations[i].State;
                if (state != _stations[i] && state == StationState.Ready) Play("ready");
                if (state != _stations[i] && state == StationState.Burnt) Play("burnt");
                _stations[i] = state;
            }

            var cooking = SoundOn && stations.Any(s => s.Id != "blender" && (s.State == StationState.Cooking || s.State == StationState.Ready));
            _sizzle.volume = Mathf.MoveTowards(_sizzle.volume, cooking ? SizzleVolume : 0, deltaSeconds * 2);
            if (_sizzle.volume > 0 && !_sizzle.isPlaying) _sizzle.Play();
            if (_sizzle.volume <= 0 && _sizzle.isPlaying) _sizzle.Stop();
        }

        /// <summary>Ticks once a second when the shift is nearly over.</summary>
        public void Countdown(double secondsLeft)
        {
            var second = (int)Math.Ceiling(secondsLeft);
            if (second != _lastSecond && second > 0 && second <= 10) Play("tick");
            _lastSecond = second;
        }

        /// <summary>Call when leaving the kitchen.</summary>
        public void StopCooking()
        {
            _sizzle.Stop();
            _sizzle.volume = 0;
            _stations = Array.Empty<StationState>();
        }

        private AudioSource Loop(GameObject owner, string name, float volume)
        {
            var source = owner.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = Get(name);
            source.loop = true;
            source.volume = volume;
            return source;
        }

        private AudioClip? Get(string name)
        {
            if (_clips.TryGetValue(name, out var clip)) return clip;
            clip = Resources.Load<AudioClip>("Sounds/" + name);
            if (clip == null) Debug.LogWarning("Sound not found: Resources/Sounds/" + name);
            _clips.Add(name, clip);
            return clip;
        }

        private static void Remember(string key, bool on)
        {
            PlayerPrefs.SetInt(key, on ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
