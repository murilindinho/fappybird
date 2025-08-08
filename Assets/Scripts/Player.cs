using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float forcaVoo = 5f;

    Rigidbody2D rig; //---------------------------------------------------------------------------------------------------------liga o rigidbody do player ao script
    PlayerControls controles; //---------------------------------------------------------------------------------------------------------o input system
    // Start is called before the first frame update
    void Start()
    {
        rig = GetComponent<Rigidbody2D>(); //---------------------------------------------------------------------------------------------------------liga com o rigidbody
        
        controles.Jogo.Pular.performed += ctx => Pular();
    }

    private void Awake()
    {
        controles = new PlayerControls(); //---------------------------------------------------------------------------------------------------------liga o codigo com script do input
    }

    void OnEnable()
    {
        controles.Enable(); //---------------------------------------------------------------------------------------------------------liga os controles quando iniciar o player
    }

    void OnDisable()
    {
        controles.Disable(); //---------------------------------------------------------------------------------------------------------desliga os controles quando o player morrer
    }

    // Update is called once per frame
    void Pular()
    {
        rig.velocity = Vector2.zero; //---------------------------------------------------------------------------------------------------------zera a velocidade para não acumular
        rig.AddForce(Vector2.up * forcaVoo, ForceMode2D.Impulse);
    }
}
