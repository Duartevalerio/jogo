using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rotatecamara : MonoBehaviour
{
    // 1. Declare a variável aqui fora (Escopo de Classe)
    // Usamos [SerializeField] para que ela apareça no Unity Editor
    [SerializeField] private float rotationSpeed = 50f; 

    void Start()
    {
        // Agora o Start está vazio ou com outras configurações
    }

    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal"); 
        
        // 2. Agora o Update consegue "enxergar" a rotationSpeed
        transform.Rotate(Vector3.up, horizontalInput * rotationSpeed * Time.deltaTime); 
    }
}