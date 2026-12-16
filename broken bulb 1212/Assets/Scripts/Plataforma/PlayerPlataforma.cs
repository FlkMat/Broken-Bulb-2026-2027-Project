using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPlataforma : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 6f;

    [Header("Pulo")]
    public float forcaPulo = 10f;

    [Tooltip("Guarda o comando de pulo por alguns milissegundos.")]
    public float tempoBufferPulo = 0.12f;

    [Tooltip("Permite pular alguns milissegundos depois de sair da plataforma.")]
    public float tempoCoyote = 0.10f;

    [Tooltip("Multiplicador aplicado ao soltar o botão durante a subida.")]
    [Range(0.1f, 1f)]
    public float cortePulo = 0.5f;

    [Header("Chao")]
    public float distanciaChao = 0.08f;
    public LayerMask camadaChao;

    [Header("Sprite")]
    [Tooltip("Marque se Pulando e Caindo foram desenhados olhando para a direita.")]
    public bool spriteAereoOlhaDireita = true;


    private Rigidbody2D rb;
    private CapsuleCollider2D capsule;
    private Animator animator;
    private SpriteRenderer sprite;


    private float horizontal;

    // 1 = direita
    // -1 = esquerda
    private int ultimaDirecao = 1;


    private bool noChao;

    // Evita pulo infinito
    private bool puloTravado = false;
    private bool jaSaiuDoChao = false;


    // Temporizadores
    private float contadorBufferPulo = 0f;
    private float contadorCoyote = 0f;


    private string animacaoAtual = "";


    // =====================================================
    // INICIO
    // =====================================================

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        capsule = GetComponent<CapsuleCollider2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();


        if (rb == null)
            Debug.LogError("Falta Rigidbody2D no Player Plataforma!");

        if (capsule == null)
            Debug.LogError("Falta CapsuleCollider2D no Player Plataforma!");

        if (animator == null)
            Debug.LogError("Falta Animator no Player Plataforma!");

        if (sprite == null)
            Debug.LogError("Falta SpriteRenderer no Player Plataforma!");
    }


    // =====================================================
    // UPDATE
    // =====================================================

    void Update()
    {
        if (Keyboard.current == null)
            return;


        LerMovimento();

        LerBotaoPulo();

        VerificarChao();

        AtualizarTemporizadores();

        ExecutarPulo();

        CortarPulo();

        AtualizarAnimacao();
    }


    // =====================================================
    // FISICA
    // =====================================================

    void FixedUpdate()
    {
        Mover();
    }


    // =====================================================
    // MOVIMENTO
    // =====================================================

    void LerMovimento()
    {
        horizontal = 0f;


        if (
            Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed
        )
        {
            horizontal = -1f;
            ultimaDirecao = -1;
        }


        if (
            Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed
        )
        {
            horizontal = 1f;
            ultimaDirecao = 1;
        }
    }


    void Mover()
    {
        if (rb == null)
            return;


        rb.linearVelocity = new Vector2(
            horizontal * velocidade,
            rb.linearVelocity.y
        );
    }


    // =====================================================
    // INPUT DO PULO
    // =====================================================

    void LerBotaoPulo()
    {
        bool apertouPulo =
            Keyboard.current.spaceKey.wasPressedThisFrame ||
            Keyboard.current.wKey.wasPressedThisFrame ||
            Keyboard.current.upArrowKey.wasPressedThisFrame;


        if (apertouPulo)
        {
            // Guarda o comando.
            // Mesmo se apertar um pouco antes de pousar,
            // o personagem ainda vai pular.
            contadorBufferPulo = tempoBufferPulo;
        }
    }


    // =====================================================
    // CHAO
    // =====================================================

    void VerificarChao()
    {
        if (capsule == null || rb == null)
            return;


        Bounds bounds = capsule.bounds;


        RaycastHit2D hit = Physics2D.BoxCast(
            new Vector2(
                bounds.center.x,
                bounds.min.y + 0.02f
            ),

            new Vector2(
                bounds.size.x * 0.70f,
                0.05f
            ),

            0f,

            Vector2.down,

            distanciaChao,

            camadaChao
        );


        bool detectouChao = hit.collider != null;


        // Enquanto estiver subindo, nunca conta como chão.
        if (rb.linearVelocity.y > 0.05f)
        {
            noChao = false;
        }
        else
        {
            noChao = detectouChao;
        }


        // =============================================
        // SISTEMA ANTI PULO INFINITO
        // =============================================

        if (puloTravado)
        {
            // Primeiro precisa realmente sair do chão
            if (!noChao)
            {
                jaSaiuDoChao = true;
            }


            // Só libera outro pulo depois que:
            // saiu do chão E pousou novamente.
            if (
                jaSaiuDoChao &&
                noChao &&
                rb.linearVelocity.y <= 0.05f
            )
            {
                puloTravado = false;
                jaSaiuDoChao = false;
            }
        }
    }


    // =====================================================
    // TEMPORIZADORES
    // =====================================================

    void AtualizarTemporizadores()
    {
        // -----------------------------
        // JUMP BUFFER
        // -----------------------------

        if (contadorBufferPulo > 0f)
        {
            contadorBufferPulo -= Time.deltaTime;
        }


        // -----------------------------
        // COYOTE TIME
        // -----------------------------

        if (noChao && !puloTravado)
        {
            contadorCoyote = tempoCoyote;
        }
        else
        {
            contadorCoyote -= Time.deltaTime;
        }


        if (contadorCoyote < 0f)
        {
            contadorCoyote = 0f;
        }


        if (contadorBufferPulo < 0f)
        {
            contadorBufferPulo = 0f;
        }
    }


    // =====================================================
    // EXECUTAR PULO
    // =====================================================

    void ExecutarPulo()
    {
        if (rb == null)
            return;


        bool temComandoPulo =
            contadorBufferPulo > 0f;


        bool podeUsarChao =
            noChao || contadorCoyote > 0f;


        if (
            temComandoPulo &&
            podeUsarChao &&
            !puloTravado
        )
        {
            // Remove qualquer velocidade de queda antes
            // de aplicar o pulo.
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                forcaPulo
            );


            // Consome o input imediatamente
            contadorBufferPulo = 0f;
            contadorCoyote = 0f;


            // Impede pular de novo no ar
            puloTravado = true;
            jaSaiuDoChao = false;

            noChao = false;
        }
    }


    // =====================================================
    // PULO VARIAVEL
    // =====================================================

    void CortarPulo()
    {
        if (rb == null)
            return;


        bool soltouPulo =
            Keyboard.current.spaceKey.wasReleasedThisFrame ||
            Keyboard.current.wKey.wasReleasedThisFrame ||
            Keyboard.current.upArrowKey.wasReleasedThisFrame;


        // Soltar cedo faz um pulo menor.
        if (
            soltouPulo &&
            rb.linearVelocity.y > 0f
        )
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                rb.linearVelocity.y * cortePulo
            );
        }
    }


    // =====================================================
    // ANIMACOES
    // =====================================================

    void AtualizarAnimacao()
    {
        if (
            animator == null ||
            sprite == null ||
            rb == null
        )
        {
            return;
        }


        // =================================================
        // NO AR
        // =================================================

        if (!noChao)
        {
            animator.speed = 1f;


            // Direcao durante pulo/queda
            if (spriteAereoOlhaDireita)
            {
                sprite.flipX =
                    ultimaDirecao == -1;
            }
            else
            {
                sprite.flipX =
                    ultimaDirecao == 1;
            }


            // SUBINDO
            if (rb.linearVelocity.y > 0.05f)
            {
                TrocarAnimacao("Pulando");
            }

            // CAINDO
            else
            {
                TrocarAnimacao("Caindo");
            }


            return;
        }


        // =================================================
        // NO CHAO
        // =================================================

        // Direita e Esquerda possuem animações próprias.
        sprite.flipX = false;


        // DIREITA
        if (horizontal > 0.01f)
        {
            animator.speed = 1f;

            TrocarAnimacao("Direita");

            return;
        }


        // ESQUERDA
        if (horizontal < -0.01f)
        {
            animator.speed = 1f;

            TrocarAnimacao("Esquerda");

            return;
        }


        // =================================================
        // PARADO
        // =================================================

        string animacaoParada;


        if (ultimaDirecao == 1)
        {
            animacaoParada = "Direita";
        }
        else
        {
            animacaoParada = "Esquerda";
        }


        // Coloca o primeiro frame da animação
        if (
            animacaoAtual != animacaoParada ||
            animator.speed != 0f
        )
        {
            animator.speed = 1f;


            animator.Play(
                animacaoParada,
                0,
                0f
            );


            animator.Update(0f);


            animacaoAtual = animacaoParada;


            // Congela no primeiro frame
            animator.speed = 0f;
        }
    }


    // =====================================================
    // TROCAR ANIMACAO
    // =====================================================

    void TrocarAnimacao(string nome)
    {
        if (animacaoAtual == nome)
            return;


        animator.speed = 1f;


        animator.Play(
            nome,
            0,
            0f
        );


        animacaoAtual = nome;
    }


    // =====================================================
    // DEBUG DO DETECTOR DE CHAO
    // =====================================================

    void OnDrawGizmosSelected()
    {
        CapsuleCollider2D col =
            GetComponent<CapsuleCollider2D>();


        if (col == null)
            return;


        Bounds bounds = col.bounds;


        Gizmos.DrawWireCube(
            new Vector2(
                bounds.center.x,
                bounds.min.y - distanciaChao / 2f
            ),

            new Vector2(
                bounds.size.x * 0.70f,
                distanciaChao
            )
        );
    }
}