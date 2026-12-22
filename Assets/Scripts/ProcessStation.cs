using UnityEngine;

// Разделочная доска (accepts = Tomato) или плита (accepts = Patty)
public class ProcessStation : Interactable
{
    public IngredientType accepts;
    public float time = 3f;
    public Transform slot;        // куда класть предмет
    public Transform progressBar; // необязательно: полоска, scale.x = прогресс

    Item item;
    float t;

    public override void Interact(PlayerController p)
    {
        if (item == null)
        {
            if (p.held && p.held.type == accepts && !p.held.processed)
            {
                item = p.Release();
                item.transform.SetParent(slot);
                item.transform.localPosition = Vector3.zero;
                item.transform.localRotation = Quaternion.identity;
                t = 0f;
            }
        }
        else if (item.processed && p.held == null)
        {
            p.Take(item);
            item = null;
            SetBar(0f);
        }
    }

    void Update()
    {
        if (item != null && !item.processed)
        {
            t += Time.deltaTime;
            SetBar(t / time);
            if (t >= time) item.SetProcessed();
        }
    }

    void SetBar(float v)
    {
        if (!progressBar) return;
        var s = progressBar.localScale;
        s.x = Mathf.Clamp01(v);
        progressBar.localScale = s;
    }
}
