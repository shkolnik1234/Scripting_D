using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewLevelNPC : MonoBehaviour
{
    private Vector3 newPosition;
    public float speed = 1.2f;   // линейная скорость, юнитов в секунду
    public int radius = 25;

    private Vector3 startPosition;
    private float angle;

    void Start()
    {
        startPosition = transform.position;
        // чтобы старт был там же, где в вашей версии: точка (x = radius, y = 0)
        angle = 0f;
    }

    void Update()
    {
        // равномерное движение по окружности: угловая скорость = speed / radius
        angle += (speed / radius) * Time.deltaTime;
        if (angle > 2f * Mathf.PI) angle -= 2f * Mathf.PI;

        newPosition.z = radius * Mathf.Sin(angle);
        newPosition.x = radius * Mathf.Cos(angle);

        transform.position = startPosition + newPosition;
    }
}
