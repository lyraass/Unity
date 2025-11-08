using UnityEngine;

public class SpikerRotating : MonoBehaviour
{
    public float rotationSpeed = 100f; // kecepatan putar (ubah sesuai keinginan)

    void Update()
    {
        // Putar di sumbu Z
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }
}
