using System.Collections; 
using MapGeneration;
using Networking;
using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private MapGenerator _mapGenerator;
    [SerializeField] private Camera _camera;

    private void Start()
    {
        StartCoroutine(WaitUntilSeedReceived());
        FusionStartup.Instance.PlayerDeployer.InitializeMapGenerator();
    }
    
    private IEnumerator WaitUntilSeedReceived()
    {
        while (!_mapGenerator.IsSeedReceived)
            yield return null;
        
        _mapGenerator.GenerateMap();
    }
}