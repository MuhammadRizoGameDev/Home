using System.Collections;
using UnityEngine;

public class Rotator : MonoBehaviour
{
    [Header("Aylanish tezligi (X, Y, Z o'qlari bo'yicha)")]
    public Vector3 rotationSpeed = new Vector3(15f, 30f, 45f);

    [Header("Qayta paydo bo'lish vaqti (soniya)")]
    public float respawnTime = 2.5f;

    private MeshRenderer meshRenderer;
    private Collider itemCollider;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        itemCollider = GetComponent<Collider>();
    }

    void Update()
    {
        // Har freymda obyektni belgilangan tezlikda aylantirish
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }

    // Agar obyektning collideri "Is Trigger" qilingan bo'lsa shu ishlaydi
    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.AddScore(1); // UI ham o'zgarishi uchun AddScore ishlatamiz
            StartCoroutine(RespawnRoutine());
        }
    }

    // Agar obyekt qattiq bo'lsa (Is Trigger belgilanmagan) shu ishlaydi
    private void OnCollisionEnter(Collision collision)
    {
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player != null)
        {
            player.AddScore(1); // UI ham o'zgarishi uchun AddScore ishlatamiz
            StartCoroutine(RespawnRoutine());
        }
    }

    private IEnumerator RespawnRoutine()
    {
        // Obyektni vaqtincha yashirish (o'chirmasdan)
        if (meshRenderer != null) meshRenderer.enabled = false;
        if (itemCollider != null) itemCollider.enabled = false;

        // 2.5 soniya kutish
        yield return new WaitForSeconds(respawnTime);

        // Obyektni yana ko'rinadigan qilish
        if (meshRenderer != null) meshRenderer.enabled = true;
        if (itemCollider != null) itemCollider.enabled = true;
    }
}
