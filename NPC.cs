using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC : MonoBehaviour
{
    // health NPC
    public int health = 5;
    // level NPC
    public int level = 1;
    // speed NPC
    public float speed = 1.2f;
    public float speedRot = 50.0f;
    // rotate NPC
    private Vector3 newPosition;
    private Vector3 newRotation;

    // Start is called before the first frame update
    void Start()
    {
        // прибавляет к здоровью уровень NPC
        health += level;
        // выводит здоровье в консоль
        print("NPC Health: " + health);
        // задает переменной начальную позицию NPC
        newPosition = transform.position;
        // задаёт переменной начальное вращение
        newRotation = transform.eulerAngles;

    }

    // Update is called once per frame
    void Update()
    {
        // изменение координаты по оси z
        newPosition.z += speed * Time.deltaTime;
        transform.position = newPosition;

        // изменение вращения
        newRotation.y += speedRot * Time.deltaTime;
        transform.rotation = Quaternion.Euler(newRotation);
    }
}
