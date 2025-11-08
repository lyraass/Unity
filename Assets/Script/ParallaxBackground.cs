using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
     // Objek yang diikuti, biasanya kamera atau player
    public Transform target;
     // Nilai parallax (semakin besar, semakin lambat gerakannya)
    public float parallaxEffectMultiplier;

    private Vector3 lastTargetPosition;

    private void Start()
    {
        // Jika target tidak diatur, gunakan kamera utama sebagai default
        if (target == null)
        {
            target = Camera.main.transform;
        }

        // Simpan posisi awal target
        lastTargetPosition = target.position;
    }
   private void Update()
    {
        // Hitung perubahan posisi target sejak frame terakhir
        Vector3 deltaMovement = target.position - lastTargetPosition;

        // Pindahkan background dengan kecepatan yang dipengaruhi oleh parallaxEffectMultiplier
        transform.position += new Vector3(deltaMovement.x * parallaxEffectMultiplier, 0, 0);

        // Perbarui posisi terakhir target untuk frame berikutnya
        lastTargetPosition = target.position;
    }
}
