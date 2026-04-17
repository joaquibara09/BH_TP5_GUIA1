using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DatosDelUsuario : MonoBehaviour
{
    public int edad;
    public float altura;
    public string nombre;
    public bool Donante;
    void Start()
    {

        Debug.Log("Mi nombre es " + nombre + ", tengo " + edad + ", mido " + altura + " metros y es " + Donante + " que soy donante de órganos.");
    }
}
