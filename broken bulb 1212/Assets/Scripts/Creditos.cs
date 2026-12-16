using UnityEngine;
using UnityEngine.InputSystem;
public class creditos : MonoBehaviour
{
    private Collider2D meuCollider;
    private bool clicado = false;
    void Start()
    {
        meuCollider = GetComponent<Collider2D>();
    }
    void Update()
    {
        if (clicado || meuCollider == null)
            return;
        if (Mouse.current != null &&
        Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mouseNaTela = Mouse.current.position.ReadValue();
            Vector2 mouseNoMundo =
            Camera.main.ScreenToWorldPoint(mouseNaTela);
            if (meuCollider.OverlapPoint(mouseNoMundo))
            {
                FadeScript fade =
                FindFirstObjectByType<FadeScript>();
                if (fade != null)
                {
                    clicado = true;
                    fade.FadeParaCena("Creditos");
                }
            }
        }
    }
}