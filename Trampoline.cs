using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trampoline : MonoBehaviour
{
    // фвктор прыжка
    public float jumpFactor = 10f;
    private float startFactor;

    private void OnTriggerEnter(Collider other)
    {
        // получение изначального фактора и установление нового
        startFactor = other.GetComponent<Jump>().jumpStrength;
        other.GetComponent<Jump>().jumpStrength = jumpFactor;
    }
    private void OnTriggerExit(Collider other)
    {
        // возвращение обратно после выхода с батута
        other.GetComponent<Jump>().jumpStrength = startFactor;
    }
}
