using UnityEngine;

public class BolaController : MonoBehaviour
{
    //===============================Variaveis=============================================
    private Rigidbody2D rb;

    [SerializeField]
    private float velocidade = 8f;

    [SerializeField]
    private float aumentovelocidade = 0.5f;

    [SerializeField]
    private float velocidadeMaxima = 25f;

    //================================Métodos==============================================

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //Iniciar a bola em um lado aleatório
        float x = Random.value > 0.5f ? 1f : -1f;
        float y = Random.Range(-0.5f, 0.5f);

        rb.linearVelocity = new Vector2(x, y).normalized * velocidade;
    }

    private void FixedUpdate()
    {
        //Mantem uma velocidade constante
        rb.linearVelocity =
            rb.linearVelocity.normalized * velocidade;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player")
           || collision.gameObject.CompareTag("Enemy"))
        {
            velocidade += aumentovelocidade;
            if(velocidade > velocidadeMaxima)
            {
                velocidade = velocidadeMaxima;
            }
            //Descobrir o ponto de impacto de bolinha
            float impactoY = transform.position.y - collision.transform.position.y;

            //Definir a direção da bolinha
            float direcaox = collision.gameObject.CompareTag("Player") ? 1f : -1f;

            //Nova direção da bolinha
            Vector2 novaDirecao = new Vector2(direcaox, impactoY).normalized;

            //Aplicar velocidade à bolinha
            rb.linearVelocity = novaDirecao * velocidade;
        }

        

    }

}
