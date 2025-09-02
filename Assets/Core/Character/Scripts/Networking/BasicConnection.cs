using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Systems.Computer;
using Core.Systems.SceneManagement;
using Fusion;
using Fusion.Photon.Realtime;
using Fusion.Sockets;
using Tools.SessionManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Core.Networking
{
    public class BasicConnection : MonoBehaviour, INetworkRunnerCallbacks, IService
    {
        [Header("Game sessions")] [SerializeField]
        private SessionConfig _sessionConfig;

        public SessionConfig SessionConfig => _sessionConfig;
        public NetworkObject userPrefab;

        [Header("Fusion settings")] public GameObject networkRunnerPrefab;

        [Header("Events")] public UnityEvent OnConnect = new();
        public UnityEvent<PlayerRef> OnLocalPlayerJoin = new();
        public UnityEvent<PlayerRef> OnLocalPlayerLeave = new();
        public UnityEvent<PlayerRef> OnAnyPlayerJoin = new();
        public UnityEvent<PlayerRef> OnAnyPlayerLeave = new();
        public UnityEvent<NetworkRunner, List<SessionInfo>> OnSessionListUpdatedEvent = new();
        public UnityEvent OnDisconnectAndShutdown = new();

        [Header("Info (ReadOnly)")] public NetworkRunner initializedRunner;
        public BasicConnectionStatus currConnectionStatus;
        public string currSessionName;

        [Header("Connection Settings")] [SerializeField]
        private float connectionTimeout = 10f;

        [SerializeField] private int maxConnectionAttempts = 3;
        private int currentConnectionAttempt = 0;
        private float connectionStartTime;

        public bool IsConnecting => currConnectionStatus == BasicConnectionStatus.Connecting;
        public bool IsPrivateSession => initializedRunner == null || !initializedRunner.SessionInfo.IsVisible;
        private List<SessionInfo> sessionList = new List<SessionInfo>();
        public SessionInfo CurrSessionInfo => initializedRunner != null ? initializedRunner.SessionInfo : null;

        private INetworkSceneManager _initalizedSceneManager;

        public string currentSessionName;

        private void Awake()
        {
            GameServiceManager.RegisterService(this);
        }

        private void OnDestroy()
        {
#if UNITY_EDITOR
            _sessionConfig.isRandomSessionSwitchActive = false;
#elif UNITY_ANDROID
    _sessionConfig.isRandomSessionSwitchActive = true;
#endif

            GameServiceManager.UnregisterService(this);
        }

        private void Start()
        {
            StartConnect();
        }

        #region Lobby

        private async Task<bool> RefreshLobby()
        {
            await DisconnectAndShutdown(); // Ensure any existing session is shut down

            if (!CheckRunner()) return false;

            var result = await initializedRunner.JoinSessionLobby(SessionLobby.Shared);

            if (result.Ok)
            {
                return true;
            }
            else
            {
                Debug.LogError($"Failed to Start: {result.ShutdownReason}, Message: {result.ErrorMessage}");
                return false;
            }
        }

        #endregion

        #region Connect

        private async void StartConnect()
        {
            // Always start with public lobby unless explicitly joining a private session
            if (LocalPlayerData.isPrivateSession && !string.IsNullOrEmpty(LocalPlayerData.LastSessionName))
            {
                await JoinSession(LocalPlayerData.LastSessionName);
                LocalPlayerData.isPrivateSession = false;
                LocalPlayerData.LastSessionName = ""; // Clear the last session name after joining
            }
            else
            {
                // Reset any private session flags
                LocalPlayerData.isPrivateSession = false;
                LocalPlayerData.LastSessionName = "";

#if UNITY_EDITOR
                _sessionConfig.isRandomSessionSwitchActive = false;
                await TryConnectPublic();
#elif UNITY_ANDROID
        _sessionConfig.isRandomSessionSwitchActive = true;
        await JoinRandomSession();
#else
        await TryConnectPublic();
#endif
            }
        }

        public async Task TryConnectPublic()
            {
                if (IsAlreadyConnecting()) return;

                currConnectionStatus = BasicConnectionStatus.Connecting;

                if (!await RefreshLobby()) return;

                await DisconnectAndShutdown(); // Ensure any existing session is shut down

                if (!CheckRunner()) return;

                await Connect();

                Debug.Log("Finished TryConnect");
            }

            private async Task Connect()
            {
                var args = GetArgs();

                var result = await initializedRunner.StartGame(args);

                if (!result.Ok)
                {
                    Debug.LogError($"Failed to Start: {result.ShutdownReason}, Message: {result.ErrorMessage}");
                }

                OnConnect.Invoke();
            }

            private StartGameArgs GetArgs()
            {
                int sceneBuildIndex = SceneUtility.GetBuildIndexByScenePath(_sessionConfig.sceneName);
                if (sceneBuildIndex == -1)
                {
                    Debug.LogError($"Scene '{_sessionConfig.sceneName}' not found in build settings.");
                }

                SceneRef sceneRef = default;
                sceneRef.RawValue = (uint)(sceneBuildIndex + 1);

                var sceneInfo = new NetworkSceneInfo();
                if (sceneRef.IsValid)
                {
                    sceneInfo.AddSceneRef(sceneRef, LoadSceneMode.Single);
                }

                var args = new StartGameArgs()
                {
                    GameMode = GameMode.Shared,
                    SceneManager = _initalizedSceneManager,
                    PlayerCount = _sessionConfig.playerCount,
                    Scene = sceneInfo,
                    MatchmakingMode = MatchmakingMode.FillRoom,
                    IsVisible = true,
                };

                if (_sessionConfig.sessionName == "")
                {
                    _sessionConfig.sessionName = "DefaultSession";
                }

                if (_sessionConfig.isRandomSessionSwitchActive)
                {
                    //Random match making
                    args.SessionName = "";
                }
                else
                {
                    var availableSessions = sessionList.FindAll(s =>
                        s.PlayerCount < s.MaxPlayers && s.Name.Contains(_sessionConfig.sessionName));
                    int sessionNumber = availableSessions.Count + 1;
                    args.SessionName = _sessionConfig.sessionName + " " + sessionNumber;
                }

                return args;
            }

            private StartGameArgs GetArgs_PrivateSession(string sessionName)
            {
                int sceneBuildIndex = SceneUtility.GetBuildIndexByScenePath(_sessionConfig.sceneName);
                if (sceneBuildIndex == -1)
                {
                    Debug.LogError($"Scene '{_sessionConfig.sceneName}' not found in build settings.");
                }

                SceneRef sceneRef = default;
                sceneRef.RawValue = (uint)(sceneBuildIndex + 1);

                var sceneInfo = new NetworkSceneInfo();
                if (sceneRef.IsValid)
                {
                    sceneInfo.AddSceneRef(sceneRef, LoadSceneMode.Single);
                }

                var args = new StartGameArgs()
                {
                    GameMode = GameMode.Shared,
                    SceneManager = _initalizedSceneManager,
                    PlayerCount = _sessionConfig.playerCount,
                    Scene = sceneInfo,
                    MatchmakingMode = MatchmakingMode.FillRoom,
                    IsVisible = false,
                };

                args.SessionName = sessionName;

                return args;
            }

            #endregion

            #region Player spawn

            public void OnPlayerJoinedSharedMode(NetworkRunner runner, PlayerRef playerRef)
            {
                if (playerRef == runner.LocalPlayer && userPrefab != null)
                {
                    // Spawn the user prefab for the local user
                    NetworkObject networkPlayerObject =
                        runner.Spawn(userPrefab, transform.position, transform.rotation, playerRef);
                    runner.SetPlayerObject(playerRef, networkPlayerObject);

                    if (runner.IsSinglePlayer)
                        Debug.Log("On LOCAL PlayerJoined SinglePlayer mode");
                    else
                    {
                        currentSessionName = runner.SessionInfo.Name;
                        LocalPlayerData.LastSessionName = currentSessionName;
                        OnLocalPlayerJoin.Invoke(playerRef);
                        Debug.Log(
                            $"On LOCAL PlayerJoined. session name: {runner.SessionInfo.Name} | region: {runner.SessionInfo.Region}");
                    }
                }

                OnAnyPlayerJoin.Invoke(playerRef);

                #endregion
            }

            #region INetworkRunnerCallbacks

            public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
            {
                Debug.Log("OnPlayerJoined - Topology: " + runner.Topology);
                if (runner.Topology == Topologies.Shared || runner.IsSinglePlayer)
                    OnPlayerJoinedSharedMode(runner, player);
            }


            public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
            {
                if (!runner.IsSinglePlayer)
                {
                    if (player == runner.LocalPlayer)
                        OnLocalPlayerLeave.Invoke(player);

                    OnAnyPlayerLeave.Invoke(player);
                    Debug.LogWarning(
                        $"OnPlayerLeft. session name: {runner.SessionInfo.Name} | region: {runner.SessionInfo.Region}");
                }
            }

            public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
            {
                Debug.Log($"OnSessionListUpdated");
                this.sessionList = sessionList;
                OnSessionListUpdatedEvent.Invoke(runner, sessionList);

                foreach (var session in sessionList)
                {
                    Debug.Log($"Session: {session.Name} | Players: {session.PlayerCount}/{session.MaxPlayers}");
                }
            }

#pragma warning disable UNT0006 // Incorrect message signature
            public void OnConnectedToServer(NetworkRunner runner)
#pragma warning restore UNT0006 // Incorrect message signature
            {
                currSessionName = runner.SessionInfo.Name;
                currConnectionStatus = BasicConnectionStatus.Connected;
                currentConnectionAttempt = 0; // Reset connection attempts on success

                Debug.Log($"OnConnectedToServer - Session: {runner.SessionInfo.Name}");

                //Update Computer Console
                if (GameServiceManager.TryGetService(out ComputerService computerService))
                {
                    computerService.UpdateCurrentSessionCode(runner.SessionInfo.Name);
                }
            }

            public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
            {
                Debug.Log($"OnDisconnectedFromServer: {reason}");
                currConnectionStatus = BasicConnectionStatus.Offline;
                OnDisconnectAndShutdown.Invoke();
            }

            public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
            {
                Debug.LogError($"OnConnectFailed: {reason}");
                currConnectionStatus = BasicConnectionStatus.Offline;

                if (reason == NetConnectFailedReason.ServerFull)
                {
                    Debug.LogError(
                        $"This room is full {runner.SessionInfo.PlayerCount}/{runner.SessionInfo.MaxPlayers}. Retrying with auto region.");
                }
                else if (reason == NetConnectFailedReason.Timeout)
                {
                    Debug.LogError("Connection timed out. Retrying...");
                }
            }

            #endregion

            #region INetworkRunnerCallbacks (debug log only)

            public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
            {
                Debug.Log("Shutdown: " + shutdownReason);
            }

            #endregion

            #region Helpers

            private bool IsAlreadyConnecting()
            {
                if (IsConnecting)
                {
                    Debug.LogWarning("Connection already in progress.");
                    return true;
                }

                return false;
            }

            private async Task DisconnectAndShutdown()
            {
                if (initializedRunner != null && initializedRunner.IsRunning)
                {
                    await initializedRunner.Shutdown();
                    Destroy(initializedRunner.gameObject);
                    initializedRunner = null;

                    OnDisconnectAndShutdown.Invoke();
                }
            }

            private bool CheckRunner()
            {
                if (initializedRunner == null)
                {
                    if (networkRunnerPrefab == null)
                    {
                        Debug.LogError("NetworkRunner prefab is not assigned.");
                        return false;
                    }

                    GameObject runnerObject = Instantiate(networkRunnerPrefab);
                    initializedRunner = runnerObject.GetComponent<NetworkRunner>();
                    if (initializedRunner == null)
                    {
                        Debug.LogError("The prefab does not contain a NetworkRunner component.");
                        Destroy(runnerObject);
                        return false;
                    }

                    initializedRunner.ProvideInput = true;
                    initializedRunner.AddCallbacks(this);
                }

                if (_initalizedSceneManager == null)
                    _initalizedSceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>();

                return true;
            }

            #endregion

            #region Unused INetworkRunnerCallbacks

            public void OnInput(NetworkRunner runner, NetworkInput input)
            {
            }

            public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input)
            {
            }

            public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request,
                byte[] token)
            {
            }

            public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message)
            {
            }

            public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data)
            {
            }

            public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken)
            {
            }

            public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey reliableKey,
                ArraySegment<byte> data)
            {
            }

            public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey reliableKey,
                float progress)
            {
            }

            public void OnSceneLoadDone(NetworkRunner runner)
            {
            }

            public void OnSceneLoadStart(NetworkRunner runner)
            {
            }

            public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
            {
            }

            public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
            {
            }

            #endregion

            #region Public Connection Methods

            public async Task<bool> JoinSession(string sessionCode)
            {
                if (IsAlreadyConnecting()) return false;

                _sessionConfig.isRandomSessionSwitchActive = false;
                LocalPlayerData.isPrivateSession = true;
                LocalPlayerData.LastSessionName = sessionCode;

                return await TryConnectWithRetry();
            }

            public async void LoadLoadingScene(string sessionCode)
            {
                await DisconnectAndShutdown();

                await SceneLoadHelper.Instance.ReLoadGameScene();
            }

            public async Task<bool> CreateSession(string sessionCode)
            {
                if (IsAlreadyConnecting()) return false;

                _sessionConfig.sessionName = sessionCode;
                _sessionConfig.isRandomSessionSwitchActive = false;

                return await TryConnectWithRetry();
            }

            public async Task JoinRandomSession()
            {
                if (IsAlreadyConnecting()) return;

                // Reset private session flags
                LocalPlayerData.isPrivateSession = false;
                LocalPlayerData.LastSessionName = "";

                _sessionConfig.isRandomSessionSwitchActive = true;
                _sessionConfig.sessionName = "";

                await TryConnectPublic();
            }

            public async Task Disconnect()
            {
                await DisconnectAndShutdown();
                currConnectionStatus = BasicConnectionStatus.Offline;
            }

            #endregion

            #region Connection Retry Logic

            private async Task<bool> TryConnectWithRetry()
            {
                currentConnectionAttempt = 0;
                connectionStartTime = Time.time;

                while (currentConnectionAttempt < maxConnectionAttempts)
                {
                    if (Time.time - connectionStartTime > connectionTimeout)
                    {
                        Debug.LogError("Connection attempt timed out");
                        return false;
                    }

                    currentConnectionAttempt++;
                    Debug.Log($"Connection attempt {currentConnectionAttempt}/{maxConnectionAttempts}");

                    if (await TryConnectInternal())
                    {
                        return true;
                    }

                    if (currentConnectionAttempt < maxConnectionAttempts)
                    {
                        await Task.Delay(1000); // Wait 1 second before retrying
                    }
                }

                return false;
            }

            private async Task<bool> TryConnectInternal()
            {
                currConnectionStatus = BasicConnectionStatus.Connecting;

                if (!await RefreshLobby()) return false;
                await DisconnectAndShutdown(); // Ensure any existing session is shut down
                if (!CheckRunner()) return false;

                var args = GetArgs_PrivateSession(LocalPlayerData.LastSessionName);
                var result = await initializedRunner.StartGame(args);

                if (!result.Ok)
                {
                    Debug.LogError($"Failed to Start: {result.ShutdownReason}, Message: {result.ErrorMessage}");
                    return false;
                }

                OnConnect.Invoke();
                currConnectionStatus = BasicConnectionStatus.Connected;

                return true;
            }

            #endregion

            #region Scene Management

            private void HandleSceneChange()
            {
                if (initializedRunner == null) return;

                // If we're changing scenes, we need to handle networked objects
                if (_initalizedSceneManager != null)
                {
                    // The NetworkSceneManagerDefault will handle scene loading
                    // and networked object spawning automatically
                    Debug.Log("Using NetworkSceneManagerDefault for scene transition");
                }
                else
                {
                    Debug.LogWarning(
                        "No NetworkSceneManager found. Scene transition might not handle networked objects correctly.");
                }
            }

            #endregion
        }

        public enum BasicConnectionStatus
        {
            Offline,
            Connecting,
            Connected
        }
    }