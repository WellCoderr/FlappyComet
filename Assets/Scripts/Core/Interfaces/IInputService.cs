using System;

namespace FlappyComet.Core.Interfaces
{
    public interface IInputService
    {
        event Action OnFlyStarted;
        event Action OnFlyStopped;
        event Action OnPauseInput;

        void Enable();
        void Disable();
    }
}
