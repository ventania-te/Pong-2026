using UnityEngine;
using UnityEngine.InputSystem;//Using

public class PlayerControler : MonoBehaviour
{
    //Sistema de movimentação
    public InputActionReference moveAction;

    //Velocidade da raquete
    public float movespeed = 5f;

    //Limite de movimentação da raquete
    private float limitY = 3.34f;
    private float myY;

    private void Start()
    {
        myY = transform.position.y;
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
    }

    private void Update()
    {
        //Lê o valor do input
        Vector2 moveInput = moveAction.action.ReadValue<Vector2>();
        //Calcula a nova posição da raquete
        myY += moveInput.y * movespeed * Time.deltaTime;
        //Limita a posição da raquete dentro dos limites definidos
        myY = Mathf.Clamp(myY, -limitY, limitY);
        //Aplica a nova posição à raquete

        Vector3 pos = transform.position;
        pos.y = myY;
        transform.position = pos;
    }
    

}