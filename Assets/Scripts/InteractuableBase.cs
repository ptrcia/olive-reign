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
        UIManager.Instance.ShowInterctiableText("Interact with: " + tipo.ToString());
    }

    protected virtual void HideName()
    {
        UIManager.Instance.HideInterctiableText();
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
