using TMPro;
using UnityEngine;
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
}