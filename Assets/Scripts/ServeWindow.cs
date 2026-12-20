using UnityEngine;

// Окно выдачи
public class ServeWindow : Interactable
{
    public Plate plate;

    public override void Interact(PlayerController p)
    {
        if (plate.items.Count == 0) return;
        OrderManager.I.Submit(plate.Types());
        plate.Clear();
    }
}
