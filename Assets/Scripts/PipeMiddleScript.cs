using UnityEngine;

public class PipeMiddleScript : MonoBehaviour
{
    public LogicScript logic;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Temukan game objek yang memiliki tag "Logi" dan kemudian ambil script yang dimilikinya yaitu LogicScript
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == 3) // Posisi layer yang diingikan. Misalkan "Bird" tadi ada di layer ke-3
        {
            logic.addScore(1); // Tambahkan score sesuai nilai input variabel addScore(Variabel)
        }
    }
}
