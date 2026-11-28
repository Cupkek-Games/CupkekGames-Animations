using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace CupkekGames.Animations
{
    /// <summary>
    /// Single kind-driven entry point for state-based character animation (idle, walk, hit, death, etc.).
    /// Kinds are designer-defined string keys; new kinds are added by registering a (kind, clip) entry
    /// on the adapter, not by editing this interface.
    /// </summary>
    public interface IAnimationStateController
    {
        /// <summary>
        /// Play a kind from this controller's catalog. The adapter resolves any
        /// authored <c>ReturnToKind</c> / <c>OnlyFromKind</c> rules per entry.
        /// Unknown kinds are silently ignored.
        /// </summary>
        void Play(string kind);

        /// <summary>
        /// Play a raw clip and return to the <see cref="AnimationKinds.Idle"/> kind on completion.
        /// Useful for one-shot animations not authored in the controller's catalog (e.g. emotes, gathering).
        /// <paramref name="speed"/> plays it faster (above 1) or slower: a quick gather plays its whole clip in its beat.
        /// </summary>
        void PlayClipWithReturnToIdle(AnimationClip clip, float fadeDuration = 0.25f, CancellationToken? cancellationToken = null, float speed = 1f);

        /// <summary>A one-shot (<see cref="PlayClipWithReturnToIdle"/>) is still playing.</summary>
        bool IsPlayingOneShot { get; }

        /// <summary>
        /// Plays <paramref name="kind"/> once the current one-shot ends (at once when none plays), measured on the
        /// clock that plays the clip: a win pose that never cuts the killing swing.
        /// </summary>
        void PlayAfterCurrent(string kind);

        /// <summary>The kinds this controller can play (its catalog, shared and its own).</summary>
        IReadOnlyCollection<string> Kinds { get; }

        /// <summary>
        /// The clip <paramref name="kind"/> plays on this controller (to time
        /// something by it, or to tell which variant a character uses); false
        /// when it has no such kind.
        /// </summary>
        bool TryGetClip(string kind, out AnimationClip clip);

        /// <summary>Transform of the controlled character — for SFX/VFX positioning, hit effects, etc.</summary>
        Transform Transform { get; }

        /// <summary>Fired whenever a clip is played through this controller.</summary>
        event Action<AnimationClip> OnAnimationPlayed;
    }
}
