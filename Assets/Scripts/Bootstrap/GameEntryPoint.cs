using FlappyComet.Core.Interfaces;
using VContainer.Unity;

namespace FlappyComet.Bootstrap
{
    public class GameEntryPoint : IStartable
    {
        private readonly IGameStateService _gameStateService;
        private readonly IInputService _inputService;

        public GameEntryPoint(IGameStateService gameStateService, IInputService inputService)
        {
            _gameStateService = gameStateService;
            _inputService = inputService;
        }

        public void Start()
        {
            _inputService.Enable();
            _gameStateService.SetMenu();
        }
    }
}
