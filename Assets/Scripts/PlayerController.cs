using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float mouseSens = 2f;
    public float reach = 3f;
    public Transform cam;        // дочерняя камера
    public Transform holdPoint;  // пустой объект перед камерой (0, -0.3, 0.8)
    public Item held;
    public Text promptText;    // сюда перетащи PromptText из Canvas

    CharacterController cc;
    float pitch, vy;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        SetPrompt("");
    }

    void Update()
    {
        // Взгляд
        transform.Rotate(0, Input.GetAxis("Mouse X") * mouseSens, 0);
        pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * mouseSens, -80f, 80f);
        cam.localEulerAngles = new Vector3(pitch, 0, 0);

        // Движение
        Vector3 move = transform.right * Input.GetAxis("Horizontal")
                     + transform.forward * Input.GetAxis("Vertical");
        vy = cc.isGrounded ? -1f : vy - 20f * Time.deltaTime;
        cc.Move((move * speed + Vector3.up * vy) * Time.deltaTime);

        // Подсказка под прицелом
        UpdatePrompt();

        // Взаимодействие: E, выбросить предмет: G
        if (Input.GetKeyDown(KeyCode.E)) TryInteract();
        if (Input.GetKeyDown(KeyCode.G) && held) Destroy(Release().gameObject);
    }

    void UpdatePrompt()
    {
        if (!promptText) return;

        if (Physics.Raycast(cam.position, cam.forward, out var hit, reach))
        {
            var process = hit.collider.GetComponentInParent<ProcessStation>();
            if (process)
            {
                SetPrompt(held ? $"E: положить ({process.accepts})" : "E: забрать");
                return;
            }

            var interactable = hit.collider.GetComponentInParent<Interactable>();
            if (interactable)
            {
                SetPrompt("E: взаимодействовать");
                return;
            }
        }

        SetPrompt("");
    }

    void SetPrompt(string text)
    {
        if (!promptText) return;
        promptText.text = text;
        promptText.gameObject.SetActive(!string.IsNullOrEmpty(text));
    }

    void TryInteract()
    {
        if (Physics.Raycast(cam.position, cam.forward, out var hit, reach))
        {
            var i = hit.collider.GetComponentInParent<Interactable>();
            if (i) i.Interact(this);
        }
    }

    public void Take(Item it)
    {
        held = it;
        it.transform.SetParent(holdPoint);
        it.transform.localPosition = Vector3.zero;
        it.transform.localRotation = Quaternion.identity;
    }

    public Item Release()
    {
        var it = held;
        held = null;
        if (it) it.transform.SetParent(null);
        return it;
    }
}