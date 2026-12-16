using UnityEngine;
using UnityEngine.SceneManagement;

public class VoidReiniciar : MonoBehaviour
{
    private bool reiniciando = false;

    private void OnTriggerEnter2D(Collider2D outro)
    {
        VerificarPlayer(outro.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D colisao)
    {
        VerificarPlayer(colisao.gameObject);
    }

    private void VerificarPlayer(GameObject objeto)
    {
        if (reiniciando)
            return;

        PlayerPlataforma player =
            objeto.GetComponentInParent<PlayerPlataforma>();

        if (player == null)
            return;

        reiniciando = true;

        Debug.Log("PLAYER CAIU NO VOID! Reiniciando fase...");

        Scene cenaAtual = SceneManager.GetActiveScene();

        SceneManager.LoadScene(cenaAtual.name);
    }
}