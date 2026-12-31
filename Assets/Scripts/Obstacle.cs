using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float speed = 10f;
    

    // Update is called once per frame
    void Update()
    {
        if (GameManager1.Instance.isGameOver==false)
        {
            transform.Translate(Vector2.left * Time.deltaTime * speed);
        }
    }
}
