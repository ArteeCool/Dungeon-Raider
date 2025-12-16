using System;
using System.Collections;
using System.Collections.Generic;
using Fusion;
using Fusion.Sockets;
using UnityEngine;
using Object = System.Object;

namespace Networking
{
    public class NetworkCallbacksReceiver : MonoBehaviour, INetworkRunnerCallbacks
    {
        private static readonly List<IInputPropagator> Propagators = new();
        
        public static ReliableKey MapSeedKey = ReliableKey.FromInts(1001);
        
        public void OnInput(NetworkRunner runner, NetworkInput input)
        {
            NetworkInputData data = new();
            
            foreach (IInputPropagator propagator in Propagators)
            {
                propagator.PropagateInput(ref data);
            }

            input.Set(data);
        }
        
        public static void RemoveInputPropagator(IInputPropagator propagator)
        {
            Propagators.Remove(propagator);
        }

        public static void AddInputPropagator(IInputPropagator propagator)
        {
            Propagators.Add(propagator);
        }

        public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
        {
            if (runner.IsServer && runner.LocalPlayer == player)
            {
                Int32 seed = UnityEngine.Random.Range(Int32.MinValue, Int32.MaxValue);
            
                SceneReferencesHolder.Instance.MapGenerator.SetSeed(seed);

            }
            else
            {
                Int32 seed = SceneReferencesHolder.Instance.MapGenerator.GetSeed();
                
                Byte[] data = BitConverter.GetBytes(seed);

                runner.SendReliableDataToPlayer(player, MapSeedKey, data);
            }
        }           

        public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key,
            ArraySegment<Byte> data)
        {
            key.GetInts(out Int32 key0, out _, out _, out _);
            MapSeedKey.GetInts(out Int32 key1, out _, out _, out _);

            if (key0 != key1)
                return;

            if (data.Array != null)
            {
                Int32 seed = BitConverter.ToInt32(data.Array, data.Offset);
                
                StartCoroutine(WaitUntilSceneRefHolder(seed));
            }
        }

        private IEnumerator WaitUntilSceneRefHolder(Int32 seed)
        {
            while (SceneReferencesHolder.Instance == null)
                yield return null;

            SceneReferencesHolder.Instance.MapGenerator.SetSeed(seed);
        }
        
        public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
        public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
        public void OnPlayerLeft(NetworkRunner runner, PlayerRef player) { }
        public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason) { }
        public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }
        public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, Byte[] token) { }
        public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }
        public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
        public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, Single progress) { }
        public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
        public void OnConnectedToServer(NetworkRunner runner) { }
        public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }
        public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<String, Object> data) { }
        public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }
        public void OnSceneLoadDone(NetworkRunner runner) { }
        public void OnSceneLoadStart(NetworkRunner runner) { }
    }
}