using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
public class UIManager : MonoBehaviour
{
    [Header("Room Info UI")]
    [SerializeField] TextMeshProUGUI roomNameText;

    [Header("Player Stats UI")]
    [SerializeField] TextMeshProUGUI stepsLeftText;
    [SerializeField] TextMeshProUGUI moneyLeftText;
    [SerializeField] TextMeshProUGUI roomsTotalText;

    [Header("Interaction UI ")]
    [SerializeField] TextMeshProUGUI interctiableText;

    [Header("Room Selector UI")]
    [SerializeField] GameObject roomSelectorUI;
    public bool buttonPressed = false;
    public UnityEvent OnRoomSelected;
    //[SerializeField] Button[] buttonOptions;

    public static UIManager Instance { get; private set; }
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Evita duplicados si hay más de uno
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Opcional: si quieres que persista entre escenas
    }

    public void ShowRoomInfo(string name)
    {
        roomNameText.text = "Room Name: " + name;
    }
    public void UpdatePlayerStats(int steps, int money, int rooms)
    {
        stepsLeftText.text = "Steps Left: " + steps.ToString();
        moneyLeftText.text = "Money Left: $" + money.ToString();
        roomsTotalText.text = "Rooms: " + rooms.ToString();
    }
    public void ShowInterctiableText(string text)
    {
        interctiableText.transform.parent.gameObject.SetActive(true);
        interctiableText.text = text;
    }
    public void HideInterctiableText()
    {
        interctiableText.transform.parent.gameObject.SetActive(false);
        interctiableText.text = "";
    }
    public void ShowRoomSelector()
    {
        roomSelectorUI.SetActive(true);
    }
    public void HideRoomSelector()
    {
        roomSelectorUI.SetActive(false);
    }

    public void SelectRoom(int optionIndex)
{
    OnClickRoomOption(optionIndex);
    RoomSelected();
}

    public void RoomSelected()
    {
        OnRoomSelected.Invoke();
    }
    public bool OnClickRoomOption(int optionIndex)
    {
        Debug.Log("Room option selected: " + optionIndex);

        RoomGenerator.Instance.GenerateRoom(
            RoomGenerator.Instance.roomPrefabs[optionIndex],
            PlayerInteractor.Instance.currentDoor.GetComponent<Door>().spawnPoint);

        buttonPressed = true;
        return buttonPressed;

    }
}