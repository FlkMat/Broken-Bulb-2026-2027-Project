using UnityEngine;
using UnityEngine.SceneManagement;

public class PortaLabirinto : MonoBehaviour
{
    public string cenaDestino = "Overworld";
    public FadeScript fade;

    private bool entrando = false;

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (entrando)
            return;

        ColetorEspelhos coletor =
            outro.GetComponentInParent<ColetorEspelhos>();

        if (coletor == null)
            return;

        Debug.Log(
            "Felicia encostou na porta: " +
            coletor.Coletados +
            "/7"
        );

        if (!coletor.TodosColetados)
        {
            Debug.Log("PORTA BLOQUEADA!");
            return;
        }

        entrando = true;

        Debug.Log("PORTA LIBERADA!");

        if (fade != null)
        {
            fade.FadeParaCena(cenaDestino);
        }
        else
        {
            SceneManager.LoadScene(cenaDestino);
        }
    }
}