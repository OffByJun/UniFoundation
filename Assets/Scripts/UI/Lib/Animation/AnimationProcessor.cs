using System;
using System.Collections.Generic;
using System.Resources;
using DG.Tweening;
using UniFoundation.Scripts.Shared;
using UnityEngine;

namespace UI.Lib.Animation
{
    public class AnimationProcessor
    {
        // 차후 구현
        public bool isLoop = false;
        public int loopAmount = 10;
        
        private Sequence sequence = null;

        public AnimationProcessor Start(List<AnimateBase> animations, Action callback = null)
        {
            if (animations == null || animations.Count == 0) return this;

            Pause();
            Stop();

            sequence = DOTween.Sequence();

            foreach (var clip in animations)
            {
                clip.GetAnimation(sequence);
            }

            sequence.Play().onComplete += () => 
                callback?.Invoke();

            return this;
        }

        public AnimationProcessor Continue(Action callback = null)
        {
            if (sequence != null) {
                sequence.Play().onComplete += () => callback?.Invoke();
            }
            return this;
        }

        public AnimationProcessor Pause()
        {
            sequence?.Pause();

            return this;
        }

        public AnimationProcessor Stop()
        {
            if (sequence == null) return this;
            
            sequence.Kill();
            sequence = null;

            return this;
        }

        public bool IsPlaying(Action callback = null) => sequence.IsPlaying();

        public AnimationProcessor OnComplete(Action callback = null)
        {
            sequence.onComplete += () => callback?.Invoke();
            
            return this;
        }
    }
}