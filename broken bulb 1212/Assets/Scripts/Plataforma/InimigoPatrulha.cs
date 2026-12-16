using UnityEngine;
using UnityEngine.SceneManagement;

public class InimigoPatrulha : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 2f;

    private Rigidbody2D rb;
    private Animator animator;

    private PlayerPlataforma player;
    private Rigidbody2D rbPlayer;

    private bool iniciou = false;
    private bool reiniciando = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Procura a Felicia na cena
        player = FindAnyObjectByType<PlayerPlataforma>();

        if (player != null)
        {
            rbPlayer = player.GetComponent<Rigidbody2D>();
        }

        // Inimigo começa parado
        if (animator != null)
        {
            animator.speed = 0f;
        }
    }

    void Update()
    {
        if (iniciou)
            return;

        if (rbPlayer == null)
            return;

        // Quando a personagem andar pela primeira vez
        if (Mathf.Abs(rbPlayer.linearVelocity.x) > 0.05f)
        {
            iniciou = true;

            // Começa a animação
            if (animator != null)
            {
                animator.speed = 1f;
            }

            Debug.Log("INIMIGO COMEÇOU A ANDAR!");
        }
    }

    void FixedUpdate()
    {
        if (rb == null)
            return;

        // Antes da Felicia se mover
        if (!iniciou || reiniciando)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Depois que começa, anda para direita para sempre
        rb.linearVelocity = new Vector2(
            velocidade,
            0f
        );
    }

    private void OnTriggerEnter2D(Collider2D outro)
    {
        VerificarPlayer(outro.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D colisao)
    {
        VerificarPlayer(colisao.gameObject);
    }

    void VerificarPlayer(GameObject objeto)
    {
        if (reiniciando)
            return;

        PlayerPlataforma playerEncontrado =
            objeto.GetComponentInParent<PlayerPlataforma>();

        if (playerEncontrado == null)
            return;

        reiniciando = true;

        Debug.Log("INIMIGO TOCOU NA FELICIA!");

        Scene cenaAtual = SceneManager.GetActiveScene();

        SceneManager.LoadScene(cenaAtual.name);
    }
}