using UnityEngine;
using UnityEngine.InputSystem;
public class Player : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rb;

    [SerializeField]
    private InputAction moveAction;

    [SerializeField]
    private Vector2 moveValue;

    [SerializeField]
    private int moveSpeed;

    [SerializeField]
    private Animator anim;

    public static Player instance;

    [SerializeField]
    private bool canMove;
    public bool CanMove { get { return canMove; } set { canMove = value; } }

    void Awake()
    {
        instance = this;
        canMove = true;
    }

    void Start()
    {
        DontDestroyOnLoad(gameObject);

        rb = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");

        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    private void Move()
    {
        if (!canMove)
            return;

        moveValue = moveAction.ReadValue<Vector2>();
        rb.linearVelocity = moveValue * moveSpeed;

        anim.SetFloat("MoveX", moveValue.x);
        anim.SetFloat("MoveY", moveValue.y);

        if (moveValue.x == -1f || moveValue.x == 1f || moveValue.y == -1f || moveValue.y == 1f)
        {
            anim.SetFloat("LastMoveX", moveValue.x);
            anim.SetFloat("LastMoveY", moveValue.y);
        }
        ClampPosition();
    }

    private void ClampPosition()
    {
        Debug.Log(MapManager.instance);
        Debug.Log(MapManager.instance.TheMap);
        Vector3 downLeft = MapManager.instance.TheMap.localBounds.min;
        Vector3 upRight = MapManager.instance.TheMap.localBounds.max;

        float clampX = Mathf.Clamp(transform.position.x, downLeft.x, upRight.x);
        float clampY = Mathf.Clamp(transform.position.y, downLeft.y, upRight.y);

        transform.position = new Vector3(clampX, clampY, 0f);
    }
}
