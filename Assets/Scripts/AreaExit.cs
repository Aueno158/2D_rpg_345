using UnityEngine;
using UnityEngine.SceneManagement;
public class AreaExit : MonoBehaviour
{
   
   [SerializeField]
   private GameObject spawnPoint;
   public GameObject SpawnPoint { get { return spawnPoint; } }

   [SerializeField]
   private string newScene;

 [SerializeField]
   private int enterPointId;

private void OntriggerEnter2D(Collider2D Collision)
    {
        if (Collision.gameObject.tag == "Player")
        {
            SceneManager.LoadScene(newScene);
            Settings.enterPointId = enterPointId;
            Settings.isWarping = true;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
