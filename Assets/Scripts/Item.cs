using UnityEngine;

public enum IngredientType { Bun, Patty, Tomato }

// Вешается на префаб ингредиента (куб/сфера с Renderer)
public class Item : MonoBehaviour
{
    public IngredientType type;
    public Color rawColor = Color.white;
    public Color doneColor = Color.gray;
    public bool processed;

    Renderer rend;

    void Awake()
    {
        rend = GetComponentInChildren<Renderer>();
        var c = GetComponent<Collider>();
        if (c) c.enabled = false; // чтобы не мешал рейкасту и персонажу
        Refresh();
    }

    // Булочка готова сразу, остальное - после обработки
    public bool Ready => type == IngredientType.Bun || processed;

    public void SetProcessed()
    {
        processed = true;
        Refresh();
    }

    void Refresh()
    {
        if (rend) rend.material.color = processed ? doneColor : rawColor;
    }
}
