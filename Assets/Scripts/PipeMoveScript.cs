using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    public float moveSpeed = 5; // Kecepatan yang dimiliki oleh pipa
    public float deadZone = -15; // Jarak pipa akan di delete

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime; // Cara gerak pipa
        if(transform.position.x < deadZone) // Kondisi pipa akan dihapus apabila posisi kurang dari posisi x deadzone
        {
            Debug.Log("Pipe Deleted"); // Tampilkan console
            Destroy(gameObject); // Hapus game objek
        }
    }
}
