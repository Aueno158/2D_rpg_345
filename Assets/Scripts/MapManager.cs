
using UnityEngine;
using UnityEngine.Tilemaps;
public class MapManager : MonoBehaviour
{
    [SerializeField]
    private Player player;
    public Player Player{ get { return player; } }

    [SerializeField]
    private Tilemap theMap;
    public Tilemap TheMap{ get { return theMap; } }

    [SerializeField]
    private GameObject playerPrefab;

    [SerializeField]
    private AreaExit[] areaExit;
    public AreaExit[] AreaExit{ get { return areaExit; } }
    public static MapManager instance;

    [SerializeField]
    private Hero[] heroes;
    public Hero[] Heroes{ get { return heroes; } set { heroes = value; } }

    void Awake ()
    {
        instance = this;

        if (Settings.isNewGame)
        {
            GenaratePlayer();
        }
        else
        player = FindPlayer();

        if (Settings.isWarping)
        {
            MovePlayerToSpawnpoint();
        }
    }

    void Start()
    {
        
    }
    void Update()
    {
        
    }

    public Player FindPlayer()
    {
       return FindAnyObjectByType<Player>();
    }

    private void GenaratePlayer()
    {
        GameObject playerObj = Instantiate(playerPrefab);
        player = playerObj.GetComponent<Player>();

        Settings.isNewGame = false;
    }

    private void MovePlayerToSpawnpoint()
    {
        int id = Settings.enterPointId;
        player.transform.position = areaExit[id].SpawnPoint.transform.position;
        Settings.isWarping = false;
    }
}
