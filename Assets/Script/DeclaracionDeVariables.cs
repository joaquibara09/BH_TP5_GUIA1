using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{
    public int integer;
    public float f;
    public string str;
    public bool bl;
    void Start()
    {
        Debug.Log("int: " + integer + ", float: " + f + ", tr: " + str + ", bool: " + bl);
    }
}
