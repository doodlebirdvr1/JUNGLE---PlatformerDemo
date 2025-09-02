using Core.Locomotion;
using Interactions;
using Inventories;
using SequencerSystem;
using System.Collections;
using System.Collections.Generic;
using Teleportation;
using Tools;
using UnityEngine;
using Vehicle;

namespace PlayerServices.Players
{
    public class PlayerController : MonoBehaviour
    {
        public Player locomotion;
        public PlayerTeleportationHandler teleportationHandler;
        public new Rigidbody rigidbody;
        public PlayerScreenController playerScreenController;
        public DrugEffectHandler drugConsumptionHandler;
        public PlayerSpeedMultiplicationHandler speedMultiplicationHandler;
        [SerializeField]
        private ItemDatabase _itemDatabase;
        [Header("Temporary sequence")]
        [SerializeField]
        private Sequencer sequencer;
        [SerializeField]
        private Effect _bustedEffect;

        private PlayerService _playerService;
        private PlayerControllable _controllable;

        public delegate void PlayerStateChangedHandler();
        public event PlayerStateChangedHandler OnPlayerCaught;
        public event PlayerStateChangedHandler OnPlayerReleased;
        public PlayerInventory inventory { get; private set; } = new PlayerInventory();

        public void Start()
        {
            if (GameServiceManager.TryGetService(out _playerService, OnServiceFound))
            {
                OnServiceFound(_playerService);
            }

            if (GameServiceManager.TryGetService(out PlayfabService playfabService, OnServiceFound))
            {
                OnServiceFound(playfabService);
            }
        }

        private void OnDestroy()
        {
            if (_playerService != null)
            {
                _playerService.UnregisterPlayerController(this);
            }
        }

        private void OnServiceFound(IService service)
        {
            if (service is PlayerService player)
            {
                _playerService = service as PlayerService;
                _playerService.RegisterPlayerController(this);
            }


            if (service is PlayfabService playfabService)
            {
                inventory.Initalize(_itemDatabase);
            }
        }

        //TODO:make a template sequence as this generates a lot of garabage
        public void CatchPlayer(Vector3 teleportPosition, float multiplier)
        {
            List<SequenceData> sequence = new List<SequenceData>();
            OnPlayerCaught?.Invoke();

            sequence.Add(new SequenceData()
            {
                waitBeforeTriggering = 0,
                action = () =>
                {
                    locomotion.DisableGorillaMovement(true);

                    if (_playerService.TryGetLocalPlayerControllable(out PlayerControllable controllable))
                    {
                        foreach (Grabber grabber in controllable.handGrabbers)
                        {
                            grabber.Disable();
                        }
                    }
                }
            });

            sequence.Add(new SequenceData()
            {
                waitBeforeTriggering = 0,
                action = () =>
                {
                    locomotion.DisableGorillaMovement(true);
                }
            });


            sequence.Add(new SequenceData()
            {
                waitBeforeTriggering = 1.6f,
                action = () =>
                {
                    if (GameServiceManager.TryGetService(out CameraFader fader))
                    {
                        fader.FadeOutCamera(0.3f);
                    }
                }
            });


            sequence.Add(new SequenceData()
            {
                waitBeforeTriggering = 1f,
                action = () =>
                {
                    playerScreenController.ShowScreen(PlayerScreenID.Busted);
                    _bustedEffect.Initialize();
                }
            });

            sequence.Add(new SequenceData()
            {
                waitBeforeTriggering = 3,
                action = () =>
                {
                    locomotion.DisableGorillaMovement(false);
                }
            });

            sequence.Add(new SequenceData()
            {
                waitBeforeTriggering = 0f,
                action = () =>
                {
                    teleportationHandler.Teleport(teleportPosition);
                }
            });



            sequence.Add(new SequenceData()
            {
                waitBeforeTriggering = 0f,
                action = () =>
                {
                    playerScreenController.Hide(PlayerScreenID.Busted);
                }
            });

            sequence.Add(new SequenceData()
            {
                waitBeforeTriggering = 0.4f,
                action = () =>
                {
                    if (playerScreenController.TryGetScreen(PlayerScreenID.LoseMoney, out PlayerScreen screen))
                    {
                        if (screen is TextPlayerScreen textPlayerScreen)
                        {
                            textPlayerScreen.UpdateText((100 * multiplier).ToString() + "%");
                        }
                        playerScreenController.ShowScreen(PlayerScreenID.LoseMoney);
                    }
                }
            });

            sequence.Add(new SequenceData()
            {
                waitBeforeTriggering = 2f,
                action = () =>
                {
                    playerScreenController.Hide(PlayerScreenID.LoseMoney);
                }
            });

            sequence.Add(new SequenceData()
            {
                waitBeforeTriggering = 0.4f,
                action = () =>
                {
                    if (GameServiceManager.TryGetService(out CameraFader fader))
                    {
                        fader.FadeInCamera(0.2f);
                    }
                }
            });
            sequence.Add(new SequenceData()
            {
                waitBeforeTriggering = 0.2f,
                action = () =>
                {
                    if (_playerService.TryGetLocalPlayerControllable(out _controllable))
                    {
                        _controllable.FreePlayer();
                        foreach (Grabber grabber in _controllable.handGrabbers)
                        {
                            grabber.Initialize();
                        }
                    }

                    OnPlayerReleased?.Invoke();
                }
            });
            sequencer.RunSequence(sequence);
        }
    }
}