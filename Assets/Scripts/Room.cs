using UnityEngine;
public class Room : MonoBehaviour
{
    public RoomData roomData;
    
    void Start()
    {   
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = roomData.roomColor;
        }

        if (roomData.ambientSound != null)
        {
            AudioSource audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = roomData.ambientSound;
            audioSource.loop = true;
            audioSource.Play();
        }
        Debug.Log("Entering : " + roomData.roomName);
    }
}