// Wrapper for InputSystem_Actions.inputactions
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputSystem_Actions : IDisposable
{
    public InputActionAsset asset { get; }

    public InputSystem_Actions()
    {
        asset = InputActionAsset.FromJson(@"{
            ""name"": ""InputSystem_Actions"",
            ""maps"": [
                {
                    ""name"": ""Player"",
                    ""id"": ""df70fa95-8a34-4494-b137-73ab6b9c7d37"",
                    ""actions"": [
                        {
                            ""name"": ""Attack"",
                            ""type"": ""Button"",
                            ""id"": ""6c2ab1b8-8984-453a-af3d-a3c78ae1679a"",
                            ""expectedControlType"": ""Button"",
                            ""processors"": """",
                            ""interactions"": """",
                            ""initialStateCheck"": false
                        }
                    ],
                    ""bindings"": [
                        {
                            ""name"": """",
                            ""id"": ""05f6913d-c316-48b2-a6bb-e225f14c7960"",
                            ""path"": ""<Mouse>/leftButton"",
                            ""interactions"": """",
                            ""processors"": """",
                            ""groups"": ""Keyboard&Mouse"",
                            ""action"": ""Attack"",
                            ""isComposite"": false,
                            ""isPartOfComposite"": false
                        },
                        {
                            ""name"": """",
                            ""id"": ""886e731e-7071-4ae4-95c0-e61739dad6fd"",
                            ""path"": ""<Touchscreen>/primaryTouch/tap"",
                            ""interactions"": """",
                            ""processors"": """",
                            ""groups"": ""Touch"",
                            ""action"": ""Attack"",
                            ""isComposite"": false,
                            ""isPartOfComposite"": false
                        },
                        {
                            ""name"": """",
                            ""id"": ""b3c1c7f0-bd20-4ee7-a0f1-899b24bca6d7"",
                            ""path"": ""<Keyboard>/space"",
                            ""interactions"": """",
                            ""processors"": """",
                            ""groups"": ""Keyboard&Mouse"",
                            ""action"": ""Attack"",
                            ""isComposite"": false,
                            ""isPartOfComposite"": false
                        },
                        {
                            ""name"": """",
                            ""id"": ""143bb1cd-cc10-4eca-a2f0-a3664166fe91"",
                            ""path"": ""<Gamepad>/buttonSouth"",
                            ""interactions"": """",
                            ""processors"": """",
                            ""groups"": ""Gamepad"",
                            ""action"": ""Attack"",
                            ""isComposite"": false,
                            ""isPartOfComposite"": false
                        }
                    ]
                },
                {
                    ""name"": ""UI"",
                    ""id"": ""272f6d14-89ba-496f-b7ff-215263d3219f"",
                    ""actions"": [
                        {
                            ""name"": ""Cancel"",
                            ""type"": ""Button"",
                            ""id"": ""15cef263-9014-4fd5-94d9-4e4a6234a6ef"",
                            ""expectedControlType"": ""Button"",
                            ""processors"": """",
                            ""interactions"": """",
                            ""initialStateCheck"": false
                        }
                    ],
                    ""bindings"": [
                        {
                            ""name"": """",
                            ""id"": ""82627dcc-3b13-4ba9-841d-e4b746d6553e"",
                            ""path"": ""*/{Cancel}"",
                            ""interactions"": """",
                            ""processors"": """",
                            ""groups"": ""Keyboard&Mouse;Gamepad;Touch;Joystick;XR"",
                            ""action"": ""Cancel"",
                            ""isComposite"": false,
                            ""isPartOfComposite"": false
                        }
                    ]
                }
            ],
            ""controlSchemes"": []
        }");

        _Player = new PlayerActions(this);
        _UI = new UIActions(this);
    }

    public void Dispose()
    {
        UnityEngine.Object.Destroy(asset);
    }

    public void Enable() => asset.Enable();
    public void Disable() => asset.Disable();

    // Player
    private readonly PlayerActions _Player;
    public PlayerActions Player => _Player;

    public struct PlayerActions
    {
        private InputSystem_Actions _wrapper;

        public PlayerActions(InputSystem_Actions wrapper) { _wrapper = wrapper; }

        public InputAction Attack => _wrapper.asset.FindAction("Player/Attack", false);

        public InputActionMap Get() => _wrapper.asset.FindActionMap("Player", false);
        public void Enable() => Get().Enable();
        public void Disable() => Get().Disable();
    }

    // UI
    private readonly UIActions _UI;
    public UIActions UI => _UI;

    public struct UIActions
    {
        private InputSystem_Actions _wrapper;

        public UIActions(InputSystem_Actions wrapper) { _wrapper = wrapper; }

        public InputAction Cancel => _wrapper.asset.FindAction("UI/Cancel", false);

        public InputActionMap Get() => _wrapper.asset.FindActionMap("UI", false);
        public void Enable() => Get().Enable();
        public void Disable() => Get().Disable();
    }
}
