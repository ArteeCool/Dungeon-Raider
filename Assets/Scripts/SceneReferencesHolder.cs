using MapGeneration;
using MapGeneration.Placers;
using Projectiles;
using Room;
using UnityEngine;

public class SceneReferencesHolder : MonoBehaviour
{
    public static SceneReferencesHolder Instance { get; private set; }
    
    public Camera Camera => _camera;
    [SerializeField] private Camera _camera;

    public MapGenerator MapGenerator => _mapGenerator;
    [SerializeField] private MapGenerator _mapGenerator;
    
    public DoorsPlacer DoorsPlacer => _doorsPlacer;
    [SerializeField] private DoorsPlacer _doorsPlacer;
    
    public ProjectileSystem ProjectileSystem => _projectileSystem;
    [SerializeField] private ProjectileSystem _projectileSystem;
    
    public RoomLogicFactory RoomLogicFactory => _roomLogicFactory;
    [SerializeField] private RoomLogicFactory _roomLogicFactory;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
