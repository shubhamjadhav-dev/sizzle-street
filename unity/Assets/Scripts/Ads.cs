#if ADS_AND_SHOP // switched off for now, see D-015 in DECISIONS.md
#nullable enable
using System;
using System.Collections.Concurrent;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using UnityEngine;

namespace SizzleStreet.Game
{
    /// <summary>
    /// Rewarded ads from Google AdMob, and only those. Nothing here contacts Google before the player agreed (UC-8 E3).
    /// </summary>
    internal sealed class Ads
    {
        private const string AgreedKey = "ads_agreed";
        private const float LongestWait = 20, GraceAfterClosing = 1;
        private static readonly TimeSpan AdsExpireAfter = TimeSpan.FromMinutes(55); // Google: one hour

        // AdMob may answer on another thread; everything is handled in Tick, on Unity's own.
        private readonly ConcurrentQueue<Action> _answers = new ConcurrentQueue<Action>();
        private RewardedAd? _ad;
        private DateTime _loadedAt;
        private Action<AdOutcome>? _done;
        private bool _starting, _started, _loading, _playing;
        private float _deadline = float.MaxValue;

        public bool Agreed => PlayerPrefs.GetInt(AgreedKey, 0) == 1;

        /// <summary>True from the tap on an ad button until the outcome is known.</summary>
        public bool Busy => _done != null;

        public void SetAgreed(bool agreed)
        {
            PlayerPrefs.SetInt(AgreedKey, agreed ? 1 : 0);
            PlayerPrefs.Save();
            if (!agreed) Drop();
        }

        /// <summary>Loads an ad ahead of time, so the player does not have to wait. Does nothing unless they agreed before.</summary>
        public void Prepare()
        {
            if (Agreed && !Ready) Start(mayShowForm: false);
        }

        /// <summary>Plays an ad, loading it first if needed. Calls back exactly once.</summary>
        public void Show(Action<AdOutcome> done)
        {
            if (Busy || !Agreed) return;
            _done = done;
            if (Ready)
            {
                Play();
                return;
            }
            _deadline = Time.unscaledTime + LongestWait;
            Start(mayShowForm: true);
        }

        /// <summary>In some countries players must be able to change their privacy choice at any time.</summary>
        public void ShowPrivacyOptions()
        {
            if (_started && ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required)
                ConsentForm.ShowPrivacyOptionsForm(error => Warn("Privacy form", error?.Message));
        }

        /// <summary>Call every frame.</summary>
        public void Tick()
        {
            while (_answers.TryDequeue(out var answer)) answer();
            if (Time.unscaledTime >= _deadline) Finish(_playing ? AdOutcome.ClosedEarly : AdOutcome.NotAvailable);
        }

        private bool Ready => _ad != null && _ad.CanShowAd() && DateTime.UtcNow - _loadedAt < AdsExpireAfter;

        private void Start(bool mayShowForm)
        {
            if (_started)
            {
                Load();
                return;
            }
            if (_starting) return;
            _starting = true;
            ConsentInformation.Update(new ConsentRequestParameters(), error => Later(() =>
            {
                Warn("Consent check", error?.Message);
                if (!mayShowForm && _done == null)
                {
                    AfterConsent();
                    return;
                }
                _deadline = float.MaxValue; // the player may take their time to read the form
                ConsentForm.LoadAndShowConsentFormIfRequired(formError => Later(() =>
                {
                    Warn("Consent form", formError?.Message);
                    if (_done != null) _deadline = Time.unscaledTime + LongestWait;
                    AfterConsent();
                }));
            }));
        }

        private void AfterConsent()
        {
            _starting = false;
            // Google's test app has no consent message set up, so with test ids its answer says nothing.
            if (!ConsentInformation.CanRequestAds() && !AdIds.AreTestIds)
            {
                if (_done != null) Finish(AdOutcome.NotAvailable);
                return;
            }
            MobileAds.SetRequestConfiguration(new RequestConfiguration { MaxAdContentRating = MaxAdContentRating.PG });
            MobileAds.Initialize(_ => Later(() =>
            {
                _started = true;
                Load();
            }));
        }

        private void Load()
        {
            if (_loading) return;
            _loading = true;
            Drop();
            var id = Application.platform == RuntimePlatform.IPhonePlayer ? AdIds.IosRewarded : AdIds.AndroidRewarded;
            RewardedAd.Load(id, new AdRequest(), (ad, error) => Later(() =>
            {
                _loading = false;
                if (ad == null || error != null || !Agreed)
                {
                    Warn("Loading an ad", error?.GetMessage());
                    ad?.Destroy();
                    if (_done != null && !_playing) Finish(AdOutcome.NotAvailable);
                    return;
                }
                _ad = ad;
                _loadedAt = DateTime.UtcNow;
                if (_done != null && !_playing) Play();
            }));
        }

        private void Play()
        {
            _playing = true;
            _deadline = float.MaxValue;
            _ad!.OnAdFullScreenContentClosed += () => Later(() =>
            {
                // "Earned" can arrive just after "closed", so wait a moment before deciding there is no reward.
                if (_playing) _deadline = Time.unscaledTime + GraceAfterClosing;
                else Prepare();
            });
            _ad.OnAdFullScreenContentFailed += error => Later(() =>
            {
                Warn("Showing an ad", error.GetMessage());
                Finish(AdOutcome.NotAvailable);
            });
            _ad.Show(_ => Later(() => Finish(AdOutcome.Earned)));
        }

        private void Finish(AdOutcome outcome)
        {
            _deadline = float.MaxValue;
            _playing = false;
            var done = _done;
            _done = null;
            done?.Invoke(outcome);
        }

        private void Drop()
        {
            _ad?.Destroy();
            _ad = null;
        }

        private void Later(Action action) => _answers.Enqueue(action);

        private static void Warn(string step, string? problem)
        {
            if (!string.IsNullOrEmpty(problem)) Debug.LogWarning(step + ": " + problem);
        }
    }
}
#endif
