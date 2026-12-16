using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float velocidade = 3f;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movimento;
    private Vector2 ultimaDirecaoAnimacao = Vector2.down;
    private bool estavaAndando = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Começa no frame 0 da direção para baixo e pausado
        animator.SetFloat("MoveX", 0f);
        animator.SetFloat("MoveY", -1f);
        animator.Play("Walk", 0, 0f);
        animator.Update(0f);
        animator.speed = 0f;
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        float x = 0f;
        float y = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            x -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            x += 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            y += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            y -= 1f;

        movimento = new Vector2(x, y).normalized;

        if (movimento != Vector2.zero)
        {
            animator.speed = 1f;

            // Em qualquer diagonal, prioriza cima (y > 0) ou baixo (y < 0)
            if (y != 0f)
                ultimaDirecaoAnimacao = new Vector2(0f, y);
            else
                ultimaDirecaoAnimacao = new Vector2(x, 0f);

            animator.SetFloat("MoveX", ultimaDirecaoAnimacao.x);
            animator.SetFloat("MoveY", ultimaDirecaoAnimacao.y);
            estavaAndando = true;
        }
        else if (estavaAndando)
        {
            // Mantém a direção e congela exatamente no frame atual em que ela parou
            animator.SetFloat("MoveX", ultimaDirecaoAnimacao.x);
            animator.SetFloat("MoveY", ultimaDirecaoAnimacao.y);
            animator.speed = 0f;
            estavaAndando = false;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movimento * velocidade;
    }
}