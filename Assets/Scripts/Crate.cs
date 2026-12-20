using UnityEngine;

// Ящик с ингредиентами: E с пустыми руками - взять предмет
public class Crate : Interactable
{
    public Item prefab;

    public override void Interact(PlayerController p)
    {
        if (p.held) return;
        p.Take(Instantiate(prefab));
    }
}
