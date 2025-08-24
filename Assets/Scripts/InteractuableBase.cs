using UnityEngine;

// Clase base abstracta para objetos interactuables
public abstract class InteractuableBase : MonoBehaviour, IInteractable
{
    [SerializeField] protected InteractuableType tipo;

    public InteractuableType GetInteractuableType() => tipo;

    public void SetInteractuableType(InteractuableType nuevoTipo)
    {
        tipo = nuevoTipo;
    }

    public virtual void Interact()
    {
        Debug.Log("Interacted with: " + tipo);
    }

    protected virtual void ShowName()
    {
        Debug.Log("Showing name: " + tipo);
        // UIManager.Instance.ShowObjectName(nombre);
    }

    protected virtual void HideName()
    {
        Debug.Log("Hiding name: " + tipo);
        // UIManager.Instance.HideObjectName();
    }

    void OnMouseOver()
    {
        ShowName();
    }

    void OnMouseExit()
    {
        HideName();
    }
}
