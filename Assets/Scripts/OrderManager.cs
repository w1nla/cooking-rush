using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class OrderManager : MonoBehaviour
{
    public static OrderManager I;

    public Text ordersText;   // UI > Legacy > Text (слева сверху)
    public Text infoText;     // счёт и время (справа сверху)
    public float spawnEvery = 20f;
    public float orderTime = 60f;
    public float gameTime = 180f;
    public int maxOrders = 3;

    class Order
    {
        public string name;
        public List<IngredientType> need;
        public float left;
    }

    struct Recipe
    {
        public string name;
        public IngredientType[] parts;
    }

    static readonly Recipe[] recipes =
    {
        new Recipe { name = "Бургер",              parts = new[] { IngredientType.Bun, IngredientType.Patty } },
        new Recipe { name = "Бургер с помидором",  parts = new[] { IngredientType.Bun, IngredientType.Patty, IngredientType.Tomato } },
        new Recipe { name = "Порция помидоров",    parts = new[] { IngredientType.Tomato } },
    };

    readonly List<Order> orders = new List<Order>();
    int score;
    float spawnT, gameLeft;
    bool over;

    void Awake() { I = this; }

    void Start()
    {
        gameLeft = gameTime;
        spawnT = spawnEvery; // первый заказ сразу
    }

    void Update()
    {
        if (over) return;

        gameLeft -= Time.deltaTime;
        spawnT += Time.deltaTime;

        if (spawnT >= spawnEvery && orders.Count < maxOrders)
        {
            spawnT = 0f;
            var r = recipes[Random.Range(0, recipes.Length)];
            orders.Add(new Order { name = r.name, need = r.parts.ToList(), left = orderTime });
        }

        for (int i = orders.Count - 1; i >= 0; i--)
        {
            orders[i].left -= Time.deltaTime;
            if (orders[i].left <= 0f)
            {
                score -= 10;
                orders.RemoveAt(i);
            }
        }

        if (gameLeft <= 0f) EndGame();
        UpdateUI();
    }

    public void Submit(List<IngredientType> dish)
    {
        var sortedDish = dish.OrderBy(x => x).ToList();
        var match = orders
            .Where(o => o.need.OrderBy(x => x).SequenceEqual(sortedDish))
            .OrderBy(o => o.left)
            .FirstOrDefault();

        if (match != null)
        {
            score += 10 + Mathf.FloorToInt(match.left / 2f); // бонус за скорость
            orders.Remove(match);
        }
        else score -= 5; // неверное блюдо
    }

    void UpdateUI()
    {
        if (ordersText)
        {
            var sb = new StringBuilder("ЗАКАЗЫ:\n");
            foreach (var o in orders)
                sb.AppendLine($"{o.name}  ({Mathf.CeilToInt(o.left)} с)");
            ordersText.text = sb.ToString();
        }
        if (infoText)
            infoText.text = $"Счёт: {score}\nВремя: {Mathf.CeilToInt(gameLeft)}";
    }

    void EndGame()
    {
        over = true;
        Cursor.lockState = CursorLockMode.None;
        if (infoText) infoText.text = $"КОНЕЦ! Счёт: {score}";
        Time.timeScale = 0f;
    }
}
