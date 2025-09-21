using UnityEngine;

// Clase concreta: Puerta
public class Door : InteractuableBase
{
    private bool isOpen = false;
    private GameObject doorObject;
    public Transform spawnPoint;

    private void Awake()
    {
        SetInteractuableType(InteractuableType.Door);
        doorObject = transform.parent.gameObject;
        spawnPoint = GetComponentInChildren<Transform>();
    }
    private void Start()
    {
        UIManager.Instance.OnRoomSelected.AddListener(HandleRoomSelection);
    }
    public override void Interact()
    {
        UIManager.Instance.ShowRoomSelector();
        GameManager.Instance.DisablePlayerControls();
        GameManager.Instance.ActivateUIControls();

    }
    private void HandleRoomSelection()
{
    UIManager.Instance.HideRoomSelector();
    GameManager.Instance.DesactivateUIControls();
    GameManager.Instance.EnablePlayerControls();

    isOpen = !isOpen;

    if (isOpen)
    {
        Debug.Log("La puerta está abierta.");
        doorObject.transform.Rotate(0, -90, 0);
    }
    else
    {
        Debug.Log("La puerta está cerrada.");
        doorObject.transform.Rotate(0, 90, 0);
    }
}

    protected override void ShowName()
    {
        base.ShowName();
        // Mostrar nombre en UI
    }

    protected override void HideName()
    {
        base.HideName();
        // Ocultar nombre en UI
    }
}
