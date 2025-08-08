using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Canos : MonoBehaviour //não esqueça de anexar ao cano
{
    public float velocidade = 2f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.left * velocidade * Time.deltaTime);
        if(transform.position.x < -15f)
        {
            //Destroy(gameObject);
        }
    }
}
