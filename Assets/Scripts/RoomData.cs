using UnityEngine;
[CreateAssetMenu(fileName = "NewRoomData", menuName = "Room Data")]
public class RoomData: ScriptableObject
{
    public string roomName;
    public string description;
    public int stepsToEnter; // Número de pasos necesarios para entrar en la habitación
    public int moneyCost; // Costo en dinero para entrar en la habitación
    public Color roomColor; // Color para representar la habitación en el minimapa o editor
    public AudioClip ambientSound; // Sonido ambiental de la habitación
    // Otros datos relevantes para la habitación
}