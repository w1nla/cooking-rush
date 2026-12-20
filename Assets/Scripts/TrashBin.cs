using UnityEngine;

// Мусорка
public class TrashBin : Interactable
{
    public override void Interact(PlayerController p)
    {
        if (p.held) Destroy(p.Release().gameObject);
    }
}
