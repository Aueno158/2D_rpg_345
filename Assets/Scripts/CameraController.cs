using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField]
    private Camera cam;

    [SerializeField]
    private Transform target;

    public static CameraController instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        cam = Camera.main;
        target = MapManager.instance.Player.transform;
    }

    
    void Update()
    {
        
    }

    void LateUpdate()
    {
        cam.transform.position = new Vector3(target.position.x, 
                                             target.position.y, 
                                             cam.transform.position.z);
    }
}
