using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class FadeScript : MonoBehaviour
{
    public float duracao = 2f;
    private SpriteRenderer sprite;
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        Color cor = sprite.color;
        cor.a = 0f;
        sprite.color = cor;
    }
    public void FadeParaCena(string nomeCena)
    {
        StartCoroutine(FazerFade(nomeCena));
    }
    IEnumerator FazerFade(string nomeCena)
    {
        float tempo = 0f;
        while (tempo < duracao)
        {
            tempo += Time.deltaTime;
            Color cor = sprite.color;
            cor.a = tempo / duracao;
            sprite.color = cor;
            yield return null;
        }
        SceneManager.LoadScene(nomeCena);
    }
}