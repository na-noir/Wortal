using UnityEngine;
using UnityEngine.Events;

public class PressurePlate : MonoBehaviour
{
    public UnityEvent onPressed;
    public UnityEvent onReleased;

    int objectsOnPlate = 0;

    void OnTriggerEnter(Collider other)
    {
        // Player, cube, hvad som helst
        objectsOnPlate++;

        if (objectsOnPlate == 1)
        {
            onPressed.Invoke();
            Debug.Log("Plate pressed");
        }
    }

    void OnTriggerExit(Collider other)
    {
        objectsOnPlate--;

        if (objectsOnPlate == 0)
        {
            onReleased.Invoke();
            Debug.Log("Plate released");
        }
    }
}
