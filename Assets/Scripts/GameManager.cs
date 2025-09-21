using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] EventSystem eventSystem;

    [Header("Player Controls")]
    [SerializeField] FirstPersonController playerMovementScript;
    [SerializeField] Button firstSelectedButton;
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
    private void Start()
    {
        if (eventSystem != null)
        {
             Debug.Log("EventSystem creado automáticamente.");
        }
        EnablePlayerControls();
        DesactivateUIControls();
    }
    #region Room Selector State
    public void DisablePlayerControls()
    {
        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = false;
        }
    }
    
    public void EnablePlayerControls()
    {
        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = true;
        }
    }
    
    public void ActivateUIControls()
    {
        if (eventSystem != null)
        {
            if (firstSelectedButton != null)
            {
                eventSystem.SetSelectedGameObject(firstSelectedButton.gameObject);
            }
        }
    }
    
    public void DesactivateUIControls()
    {
        if (eventSystem != null)
        {
            eventSystem.SetSelectedGameObject(null);
        }
    }
    #endregion
}
