using System;
using DG.Tweening;
using UnityEngine;

namespace UI.Lib.Animation
{
    [CreateAssetMenu(menuName = "UniFoundation/UI/Data")]
    public abstract class AnimateBase : ScriptableObject
    {
        [SerializeField] private float duration = 1.0f;
        [SerializeField] private Ease ease = Ease.Linear;
        
        public Sequence GetAnimation(Sequence sq)
        {
            var tween = Motion();

            return sq.Append(tween);
        }
        
        /// <summary>
        /// 해당 메서드에 모션을 정의합니다.
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public abstract Tween Motion(GameObject target = null);
    }
}
