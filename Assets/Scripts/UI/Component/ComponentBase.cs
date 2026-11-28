using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using NUnit.Framework;
using UI.Lib.Animation;
using UniFoundation.Scripts.Shared;
using UniFoundation.Scripts.UI.Component.Interface;
using UniFoundation.Scripts.UI.Component.Type;
using Unity.VisualScripting;
using UnityEngine;

namespace UniFoundation.Scripts.UI.Component
{
    public class ComponentBase : GameBehaviour, IUIComponent
    {
        protected UIState UIState;
        protected bool isInited;
        // protected bool isInitializing;
        // 추후 비동기

        public UIState GetUIState => UIState;
        public bool EqualState(UIState state) => UIState == state;

        [SerializeField] private List<AnimateBase> showAnims = new();
        [SerializeField] private List<AnimateBase> hideAnims = new();

        private AnimationProcessor _processor;
        private UIState stateTemp = UIState.Hidden;


        #region Internal Methods

        public void Initialize()
        {
            if (isInited) return;
            
            _processor = new AnimationProcessor();
            
            Init(() => { isInited = true; });
        }

        public void OnShow()
        {
            if (EqualState(UIState.Entering) || EqualState(UIState.Visible) || !isInited) return;

            CancelAnimation();
            
            UIState = UIState.Entering;

            Open();

            var temp = Animation(showAnims, () =>
            {
                UIState = UIState.Visible;
                stateTemp = UIState.Visible;
            });
        }

        public void OnHide()
        {
            if (EqualState(UIState.Exiting) || EqualState(UIState.Hidden) || !isInited) return;

            CancelAnimation();
            
            UIState = UIState.Exiting;

            Close();

            var temp = Animation(hideAnims, () =>
            {
                UIState = UIState.Hidden;
                stateTemp = UIState.Hidden;
            });
        }

        public void Clear()
        {
            if (!isInited) return;

            CancelAnimation();
            Release();
        }
        
        public ComponentBase CancelAnimation()
        {
            _processor?.Stop();

            UIState = stateTemp;
            
            return this;
        }

        private AnimationProcessor Animation(List<AnimateBase> animClip, Action callback = null)
        {
            if (!isInited) return _processor;

            if (animClip == null || animClip.Count == 0)
            {
                callback?.Invoke();
                return _processor;
            }

            _processor?.Start(animClip, callback);

            return _processor;
        }

        #endregion

        #region APIs

        public virtual void Init(Action onComplete = null)
        {
            onComplete?.Invoke();
        }

        /// <summary>
        /// 해당 메서드를 Override하여 Open될때 동작을 정의합니다
        /// </summary>
        /// <param name="onComplete"></param>
        public virtual void Open(Action onComplete = null)
        {
        }

        /// <summary>
        /// 해당 메서드를 Override하여 Close될때 동작을 정의합니다.
        /// </summary>
        /// <param name="onComplete"></param>
        public virtual void Close(Action onComplete = null)
        {
        }

        /// <summary>
        /// 해당 메서들르 Override하여 Release될때 동작을 정의합니다.
        /// </summary>
        public virtual void Release()
        {
        }

        #endregion
    }
}