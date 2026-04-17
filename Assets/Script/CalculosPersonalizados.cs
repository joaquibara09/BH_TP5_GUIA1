using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalculosPersonalizados : MonoBehaviour
{
    public float num1;
    public float num2;
    public float resultado;
    public float resultado1;
    public float resultado2;
    public float resultado3;

    void Start()
    {
        resultado  = num1 + num2;
        resultado1 = num1 - num2;
        resultado2 = num1 / num2;
        resultado3 = num1 * num2;

        Debug.Log("El resultado de la suma entre "           + num1 + " y " + num2 + " es: " + resultado);
        Debug.Log("El resultado de la resta entre "          + num1 + " y " + num2 + " es: " + resultado1);
        Debug.Log("El resultado de la división entre "       + num1 + " y " + num2 + " es: " + resultado2);
        Debug.Log("El resultado de la multiplicación entre " + num1 + " y " + num2 + " es: " + resultado3);
    }
}