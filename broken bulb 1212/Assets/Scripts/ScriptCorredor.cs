using UnityEngine;

public class EntradaCorredor : MonoBehaviour
{
    private Collider2D hitboxPorta;
    private Collider2D hitboxPlayer;

    private bool carregando = false;

    void Start()
    {
        GameObject entrada = GameObject.Find("Entrada Corredor");

        if (entrada == null)
        {
            Debug.LogError("Entrada Corredor não encontrada!");
            return;
        }

        hitboxPorta = entrada.GetComponent<Collider2D>();

        GameObject player = GameObject.Find("Player");

        if (player == null)
        {
            Debug.LogError("Player não encontrado!");
            return;
        }

        hitboxPlayer = player.GetComponent<Collider2D>();

        Debug.Log("ENTRADA DO CORREDOR PRONTA!");
    }

    void Update()
    {
        if (carregando)
            return;

        if (hitboxPorta == null || hitboxPlayer == null)
            return;

        if (hitboxPorta.bounds.Intersects(hitboxPlayer.bounds))
        {
            carregando = true;

            Debug.Log("PLAYER ENTROU NO CORREDOR!");

            GameObject objetoFade = GameObject.Find("Fade");

            if (objetoFade == null)
            {
                Debug.LogError("Objeto 'Fade' não encontrado!");
                return;
            }

            FadeScript fade = objetoFade.GetComponent<FadeScript>();

            if (fade == null)
            {
                Debug.LogError("O objeto 'Fade' não possui FadeScript!");
                return;
            }

            fade.FadeParaCena("Corredor");
        }
    }
}