using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    void Start()
    {

    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
            RaycastHit hit;
            Debug.DrawRay(ray.origin, ray.direction * 3f, Color.red);

            if (Physics.Raycast(ray, out hit, 3f))
            {
                IInteractable interactable = hit.collider.GetComponent<IInteractable>();
                if (interactable != null)
                {
                    interactable.Interact();
                }
            }
        }
    }
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Player entered a trigger: " + other.name);
        if (other.transform.parent.GetComponent<Room>() != null)
        {
            Room room = other.transform.parent.GetComponent<Room>();
            UIManager.Instance.ShowRoomInfo(room.roomData.roomName);
            Debug.Log("Player entered a room" + room);

        }
    }

}
