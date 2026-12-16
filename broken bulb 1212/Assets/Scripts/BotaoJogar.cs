using UnityEngine;
using UnityEngine.InputSystem;

public class BotaoJogar : MonoBehaviour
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
            Vector2 mouseTela =
                Mouse.current.position.ReadValue();

            Vector2 mouseMundo =
                Camera.main.ScreenToWorldPoint(mouseTela);

            if (meuCollider.OverlapPoint(mouseMundo))
            {
                FadeScript fade =
                    FindAnyObjectByType<FadeScript>();

                if (fade != null)
                {
                    clicado = true;
                    fade.FadeParaCena("Overworld");
                }
                else
                {
                    Debug.LogError("FadeScript não encontrado!");
                }
            }
        }
    }
}