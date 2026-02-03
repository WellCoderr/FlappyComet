using System;
using FlappyComet.Core.Interfaces;
using UnityEngine.InputSystem;

namespace FlappyComet.Core.Services
{
    public class InputService : IInputService, IDisposable
    {
        private readonly InputSystem_Actions _actions;
        private bool _isEnabled;

        public event Action OnFlyStarted;
        public event Action OnFlyStopped;
        public event Action OnPauseInput;

        public InputService()
        {
            _actions = new InputSystem_Actions();

            _actions.Player.Attack.performed += OnAttackPerformed;
            _actions.Player.Attack.canceled += OnAttackCanceled;
            _actions.UI.Cancel.performed += OnCancelPerformed;
        }

        public void Enable()
        {
            if (_isEnabled) return;

            _actions.Enable();
            _isEnabled = true;
        }

        public void Disable()
        {
            if (!_isEnabled) return;

            _actions.Disable();
            _isEnabled = false;
        }

        public void Dispose()
        {
            _actions.Player.Attack.performed -= OnAttackPerformed;
            _actions.Player.Attack.canceled -= OnAttackCanceled;
            _actions.UI.Cancel.performed -= OnCancelPerformed;
            _actions.Dispose();
        }

        private void OnAttackPerformed(InputAction.CallbackContext context)
        {
            OnFlyStarted?.Invoke();
        }

        private void OnAttackCanceled(InputAction.CallbackContext context)
        {
            OnFlyStopped?.Invoke();
        }

        private void OnCancelPerformed(InputAction.CallbackContext context)
        {
            OnPauseInput?.Invoke();
        }
    }
}
