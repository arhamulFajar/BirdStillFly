using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe; // objek pipe yg ingin ditampilkan
    public float spawnRate = 2; // batas timer harus melakukan spawn
    private float timer = 0; // timer yang dikumpulkan
    public float heightOffset = 7; // batas jarak yang dimiliki oleh objek (nilai jarak yang dijadikan ke atas / ke bawah)

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnPipe(); // Spawn pertama kali tanpa menunggu 2 detik terlebih dahulu
    }

    // Update is called once per frame
    void Update()
    {
        if(timer < spawnRate) // Jika timer kuraang dari spawnRate(2 detik), maka timer ditambahkan terus
        {
            timer += Time.deltaTime;
        }
        else // Jika timer lebih dari 2 detik, maka lakukan spawn lalu riset timer kembali jadi 0
        {
            SpawnPipe();
            timer = 0;
        }        
    }

    void SpawnPipe()
    {
        float lowestPoint = transform.position.y - heightOffset; // tinggi terendah = posisi Y sekarang - jarak yang ditentukan variabel [heightOffset]
        float highestPoint = transform.position.y + heightOffset; // tinggi tertinggi = posisi Y sekarang + jarak yang ditentukan variabel [heightOffset]

        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation); 
        // Instatiate(Objeknya, Posisinya, Rotasinya) - Melakukan copy objek
        // Vector3(sumbu x, sumbu y, sumbu z) - Sumbu dari objek 3 Dimensi
        // Random : Melakukan random tergantu tipe data yang dirandom
        // Range(Min, Max) : Tipe data yang memiliki data minimal dan maksimal
    }
}
