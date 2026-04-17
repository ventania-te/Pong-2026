using TMPro;
using UnityEngine;
using System.Collections;

public class GamerOver : MonoBehaviour
{
    public TextMeshProUGUI textoGame;
    public string textoVitoria;
    public float tempoParaReiniciar = 3f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        textoGame.text = $"Pong Win {textoVitoria} !";
        textoGame.gameObject.SetActive(true);

        Destroy(collision.gameObject);
        StartCoroutine(ReiniciarDepoisDeTepo());
    }

    IEnumerator ReiniciarDepoisDeTepo()
    {
        yield return new WaitForSeconds(tempoParaReiniciar);
        UnityEditor.EditorApplication.isPlaying = false;
    }
}
