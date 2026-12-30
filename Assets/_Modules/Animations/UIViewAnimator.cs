using Modules.Util.UnityUtil.Extensions;
using UnityEngine;

namespace Modules.Animations
{
    public sealed class UIViewAnimator : MonoBehaviour
    {
        private readonly int _isOpen = AnimatorParameter.IsOpen;

        private Animator _animator;

        public bool InEmptyState => _animator.InEmptyState();

        public void Open() => SetOpen(true);
        public void Close() => SetOpen(false);

        private void Awake() => _animator = GetComponent<Animator>();

        private void SetOpen(bool state) => _animator.SetBool(_isOpen, state);
    }
}