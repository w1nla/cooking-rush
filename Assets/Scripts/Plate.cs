using System.Collections.Generic;
using UnityEngine;

// Тарелка для сборки блюда
public class Plate : Interactable
{
    public Transform stackPoint;
    public List<Item> items = new List<Item>();

    public override void Interact(PlayerController p)
    {
        if (p.held && p.held.Ready)
        {
            var it = p.Release();
            it.transform.SetParent(stackPoint);
            it.transform.localPosition = Vector3.up * 0.07f * items.Count;
            it.transform.localRotation = Quaternion.identity;
            items.Add(it);
        }
        else if (!p.held) Clear(); // E с пустыми руками - очистить тарелку
    }

    public List<IngredientType> Types()
    {
        var l = new List<IngredientType>();
        foreach (var i in items) l.Add(i.type);
        return l;
    }

    public void Clear()
    {
        foreach (var i in items) Destroy(i.gameObject);
        items.Clear();
    }
}
