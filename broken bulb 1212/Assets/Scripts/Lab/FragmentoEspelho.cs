using UnityEngine;

public class FragmentoEspelho : MonoBehaviour
{
    private bool coletado = false;

    private void OnTriggerEnter2D(Collider2D outro)
    {
        Debug.Log("Algo encostou no fragmento: " + outro.gameObject.name);

        if (coletado)
            return;

        ColetorEspelhos coletor =
            outro.GetComponentInParent<ColetorEspelhos>();

        if (coletor == null)
        {
            Debug.Log("Esse objeto NÃO tem ColetorEspelhos.");
            return;
        }

        Debug.Log("FELICIA COLETOU UM FRAGMENTO!");

        coletado = true;

        coletor.ColetarEspelho();

        Destroy(gameObject);
    }
}