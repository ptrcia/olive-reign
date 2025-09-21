using UnityEngine;

public class RoomGenerator : MonoBehaviour
{
    public static RoomGenerator Instance { get; private set; }
    public GameObject[] roomPrefabs;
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


    public void GenerateRoom(GameObject roomPrefab, Transform spawnPoint)
    {
        Instantiate(roomPrefab, spawnPoint.position, spawnPoint.rotation);
        Debug.Log("Nueva habitación generada en: " + spawnPoint.position);
    }
}
