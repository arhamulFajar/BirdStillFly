using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRb; // Public: Tampilkan di inspector dan ambil Rigidbody2d menjadi variabel myRb
    public float flapStrength; // kekuatan terbang burung
    public LogicScript logic;
    public bool BirdIsAlive = true;

    void Start()
    {
        // Temukan game objek yang memiliki tag "Logi" dan kemudian ambil script yang dimilikinya yaitu LogicScript
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && BirdIsAlive) // Jika spasi ditekan dan burung masih hidup maka akan terbang
        { 
            myRb.linearVelocity = Vector2.up * flapStrength; // Nilai linierVelocity = ke atas (Sumbu Y positif) * kekuatan terbang
        }
    }

    void OnCollisionEnter2D(Collision2D collision) // Ketika pemian menabrak objek
    {
        logic.gameOver(); // Jalankan fungsi game over
        BirdIsAlive = false; // matikan burung
    }
}
