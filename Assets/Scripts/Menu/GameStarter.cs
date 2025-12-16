using Fusion;
using Networking;
using UnityEngine;

namespace Menu
{
    public class GameStarter : MonoBehaviour
    {
        public void StartSingle() => FusionStartup.Instance.StartGame(GameMode.Single);
        public void StartAuto() => FusionStartup.Instance.StartGame(GameMode.AutoHostOrClient);
    }
}