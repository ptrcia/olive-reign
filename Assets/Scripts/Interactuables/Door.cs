using UnityEngine;

// Clase concreta: Puerta
public class Door : InteractuableBase
{
    private bool isOpen = false;
    private GameObject doorObject;

    private void Awake()
    {
        SetInteractuableType(InteractuableType.Door);
        doorObject = transform.parent.gameObject;
    }

    public override void Interact()
    {
        isOpen = !isOpen;

        if (isOpen)
        {
            Debug.Log("La puerta está abierta.");
            doorObject.transform.Rotate(0, -90, 0);
            // Animación, sonido, etc.
        }
        else
        {
            Debug.Log("La puerta está cerrada.");
            doorObject.transform.Rotate(0, 90, 0);
            // Animación, sonido, etc.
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
