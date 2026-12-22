using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OrderManager : MonoBehaviour
{
    public static OrderManager I;

    public Text ordersText;   // текст заказов (слева сверху)
    public Text infoText;     // счёт и время (справа сверху)

    [Header("Меню и конец игры")]
    public GameObject menuPanel;
    public GameObject endPanel;
    public Text endText;

    [Header("Случайное появление заказов")]
    public float minSpawnDelay = 10f;   // минимум секунд до нового заказа
    public float maxSpawnDelay = 25f;   // максимум секунд до нового заказа
    public float minOrderTime = 45f;    // минимум времени на заказ
    public float maxOrderTime = 80f;    // максимум времени на заказ

    [Header("Игра")]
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
        new Recipe { name = "Бургер",                     parts = new[] { IngredientType.Bun, IngredientType.Patty } },
        new Recipe { name = "Бургер с помидором",         parts = new[] { IngredientType.Bun, IngredientType.Patty, IngredientType.Tomato } },
        new Recipe { name = "Двойной бургер",             parts = new[] { IngredientType.Bun, IngredientType.Patty, IngredientType.Patty } },
        new Recipe { name = "Двойной бургер с помидором", parts = new[] { IngredientType.Bun, IngredientType.Patty, IngredientType.Patty, IngredientType.Tomato } },
        new Recipe { name = "Котлета с помидором",        parts = new[] { IngredientType.Patty, IngredientType.Tomato } },
        new Recipe { name = "Порция помидоров",           parts = new[] { IngredientType.Tomato } },
        new Recipe { name = "Салат из двух помидоров",    parts = new[] { IngredientType.Tomato, IngredientType.Tomato } },
    };

    readonly List<Order> orders = new List<Order>();
    int score;
    float spawnTimer, nextSpawnIn, gameLeft;
    int lastRecipe = -1;
    bool started;
    bool over;

    void Awake() { I = this; }

    void Start()
    {
        gameLeft = gameTime;
        SpawnOrder();      // первый заказ сразу
        ResetSpawnTimer();
        UpdateUI();

        if (endPanel) endPanel.SetActive(false);

        if (menuPanel)
        {
            menuPanel.SetActive(true);
            started = false;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            started = true;
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    void Update()
    {
        if (!started)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
                StartGame();
            return;
        }

        if (over)
        {
            if (Input.GetKeyDown(KeyCode.R))
                RestartGame();
            return;
        }

        gameLeft -= Time.deltaTime;
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= nextSpawnIn)
        {
            if (orders.Count < maxOrders) SpawnOrder();
            ResetSpawnTimer();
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

    public void StartGame()
    {
        started = true;
        over = false;
        if (menuPanel) menuPanel.SetActive(false);
        if (endPanel) endPanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void ResetSpawnTimer()
    {
        spawnTimer = 0f;
        nextSpawnIn = Random.Range(minSpawnDelay, maxSpawnDelay);
    }

    void SpawnOrder()
    {
        // случайный рецепт, но не такой же, как предыдущий
        int idx;
        do { idx = Random.Range(0, recipes.Length); }
        while (idx == lastRecipe && recipes.Length > 1);
        lastRecipe = idx;

        var r = recipes[idx];
        orders.Add(new Order
        {
            name = r.name,
            need = r.parts.ToList(),
            left = Random.Range(minOrderTime, maxOrderTime)
        });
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
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;

        if (infoText) infoText.text = $"КОНЕЦ! Счёт: {score}";
        if (endPanel) endPanel.SetActive(true);
        if (endText) endText.text = $"ИГРА ОКОНЧЕНА\n\nСчёт: {score}\n\nR - перезапустить";
    }
}