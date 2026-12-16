using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class InimigoLabirinto : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 2.5f;

    [Header("Player")]
    public Transform player;

    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Animator animator;

    private bool iniciou = false;
    private bool reiniciando = false;

    private Vector2 posicaoInicial;
    private RigidbodyConstraints2D constraintsOriginais;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        // Procura a Felicia
        if (player == null)
        {
            GameObject encontrado =
                GameObject.FindGameObjectWithTag("Player");

            if (encontrado != null)
            {
                player = encontrado.transform;
            }
            else
            {
                Debug.LogError(
                    "Felicia não encontrada! Coloque Tag Player nela."
                );
            }
        }

        if (rb != null)
        {
            posicaoInicial = rb.position;

            constraintsOriginais = rb.constraints;

            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;

            // TRAVA completamente o inimigo
            rb.constraints =
                RigidbodyConstraints2D.FreezePositionX |
                RigidbodyConstraints2D.FreezePositionY |
                RigidbodyConstraints2D.FreezeRotation;
        }

        // Desliga o Animator completamente
        if (animator != null)
        {
            animator.enabled = false;
        }

        Debug.Log("INIMIGO ESTÁ PARADO.");
    }

    void Update()
    {
        if (reiniciando || iniciou)
            return;

        if (Keyboard.current == null)
            return;

        bool primeiroInput =
            Keyboard.current.wKey.wasPressedThisFrame ||
            Keyboard.current.aKey.wasPressedThisFrame ||
            Keyboard.current.sKey.wasPressedThisFrame ||
            Keyboard.current.dKey.wasPressedThisFrame ||
            Keyboard.current.upArrowKey.wasPressedThisFrame ||
            Keyboard.current.downArrowKey.wasPressedThisFrame ||
            Keyboard.current.leftArrowKey.wasPressedThisFrame ||
            Keyboard.current.rightArrowKey.wasPressedThisFrame;

        if (primeiroInput)
        {
            IniciarInimigo();
        }
    }

    void IniciarInimigo()
    {
        iniciou = true;

        Debug.Log("PRIMEIRO INPUT!");
        Debug.Log("INIMIGO LIBERADO!");

        if (rb != null)
        {
            // Volta às configurações normais
            rb.constraints = constraintsOriginais;

            // Garante que não vai girar
            rb.constraints |=
                RigidbodyConstraints2D.FreezeRotation;

            rb.linearVelocity = Vector2.zero;
        }

        // Liga a animação somente agora
        if (animator != null)
        {
            animator.enabled = true;
            animator.speed = 1f;
        }
    }

    void FixedUpdate()
    {
        if (rb == null)
            return;

        // ==================================================
        // ANTES DO PRIMEIRO INPUT
        // ==================================================

        if (!iniciou)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;

            // Força a posição inicial
            rb.position = posicaoInicial;

            return;
        }

        // ==================================================
        // DEPOIS DO PRIMEIRO INPUT
        // ==================================================

        if (reiniciando || player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direcao =
            ((Vector2)player.position - rb.position).normalized;

        rb.linearVelocity =
            direcao * velocidade;

        // Olha para a Felicia
        if (sprite != null)
        {
            sprite.flipX =
                player.position.x < transform.position.x;
        }
    }

    // ==================================================
    // COLISÕES
    // ==================================================

    private void OnTriggerEnter2D(Collider2D outro)
    {
        VerificarPlayer(outro.transform);
    }

    private void OnCollisionEnter2D(Collision2D colisao)
    {
        VerificarPlayer(colisao.transform);
    }

    void VerificarPlayer(Transform objeto)
    {
        if (reiniciando)
            return;

        Transform atual = objeto;

        while (atual != null)
        {
            if (atual.CompareTag("Player"))
            {
                reiniciando = true;

                Debug.Log("INIMIGO PEGOU A FELICIA!");

                if (rb != null)
                {
                    rb.linearVelocity = Vector2.zero;
                }

                Scene cena =
                    SceneManager.GetActiveScene();

                SceneManager.LoadScene(
                    cena.name
                );

                return;
            }

            atual = atual.parent;
        }
    }
}