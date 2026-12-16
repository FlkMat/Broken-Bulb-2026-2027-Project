using UnityEngine;

public class ColetorEspelhos : MonoBehaviour
{
    [Header("Coleta")]
    public int totalNecessario = 7;

    private int coletados = 0;

    public int Coletados
    {
        get
        {
            return coletados;
        }
    }

    public bool TodosColetados
    {
        get
        {
            return coletados >= totalNecessario;
        }
    }

    public void ColetarEspelho()
    {
        // Impede passar de 7
        if (coletados >= totalNecessario)
            return;

        coletados++;

        Debug.Log(
            "Fragmentos: " +
            coletados +
            "/" +
            totalNecessario
        );

        if (TodosColetados)
        {
            Debug.Log("TODOS OS 7 FRAGMENTOS FORAM COLETADOS!");
            Debug.Log("A PORTA AGORA PODE SER USADA!");
        }
    }
}