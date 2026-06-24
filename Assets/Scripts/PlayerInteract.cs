using UnityEngine;
using DoorScript;
using UnityEngine.InputSystem; 

public class PlayerInteract : MonoBehaviour
{
    [Header("Configuración de Interacción")]
    public float interactDistance = 3.0f;
    private Camera playerCamera;

    void Start()
    {
        playerCamera = Camera.main; 
    }

    void Update()
    {
        // Detecta si presionaste la 'E' para interactuar
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            TryInteract();
        }

        // Detecta si presionaste 'ESC' para salir del recorrido
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SalirDelJuego();
        }
    }

    void TryInteract()
    {
        RaycastHit hit;
        
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, interactDistance))
        {
            Door targetDoor = hit.collider.GetComponentInParent<Door>();
            if (targetDoor != null)
            {
                targetDoor.OpenDoor();
                return; 
            }

            ElevatorDoors targetElevator = hit.collider.GetComponentInParent<ElevatorDoors>();
            if (targetElevator != null)
            {
                targetElevator.ToggleDoors();
            }
        }
    }

    void SalirDelJuego()
    {
        // Esta línea es la única que necesita el .exe real para cerrarse
        Application.Quit();
    }
}