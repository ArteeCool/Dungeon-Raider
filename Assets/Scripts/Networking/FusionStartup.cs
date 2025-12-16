using System;
using Fusion;
using Fusion.Photon.Realtime;
using UnityEngine;

namespace Networking
{
    public class FusionStartup : MonoBehaviour
    {
        public static FusionStartup Instance { get; private set; }

        public PlayerDeployer PlayerDeployer => _playerDeployer;
        public NetworkCallbacksReceiver NetworkCallbacksReceiver => _networkCallbacksReceiver;
        
        [Header("References")]
        [SerializeField] private NetworkRunner _networkRunner;
        
        [SerializeField] private NetworkSceneManagerDefault _networkSceneManager;

        [SerializeField] private Int32 _sceneBuildIndex;
        
        [SerializeField] private PlayerDeployer _playerDeployer;

        [SerializeField] private NetworkCallbacksReceiver _networkCallbacksReceiver;
        
        [Header("Settings")]
        [SerializeField] private Int32 _playerCount;

        [SerializeField] private Boolean _provideInput;
        
        [Header("SessionName")]
        [SerializeField] private String _sessionName;
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void StartGame(GameMode mode)
        {
            SceneRef sceneRef = SceneRef.FromIndex(_sceneBuildIndex);
            
            _networkRunner.ProvideInput = _provideInput;
            _networkRunner.StartGame(new StartGameArgs
            {
                Scene = sceneRef,
                PlayerCount = _playerCount,
                SessionName = _sessionName,
                SceneManager = _networkSceneManager,
                GameMode = mode
            });
        }
    }
}