using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Kuzatiladigan Obyekt (Player)")]
    public Transform target;

    [Header("Kamera masofasi (Offset)")]
    public Vector3 offset = new Vector3(0f, 5f, -7f);

    [Header("Kamera harakati silliqligi (Smoothness)")]
    public float smoothSpeed = 25f; // Kamera zudlik bilan ergashishi uchun tezlik oshirildi

    void Start()
    {
        // Agar target (Player) tanlanmagan bo'lsa, "player" nomli obyektni avtomatik topish
        if (target == null)
        {
            GameObject playerObj = GameObject.Find("player");
            if (playerObj != null)
            {
                target = playerObj.transform;
            }
            else
            {
                Debug.LogWarning("CameraController: Kuzatish uchun Player topilmadi! Iltimos, Inspector-da Target-ga Player-ni ulang.");
            }
        }
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        // Kameraning bo'lishi kerak bo'lgan manzil
        Vector3 desiredPosition = target.position + offset;
        
        // Hozirgi joydan kerakli joyga silliq o'tish (Lerp)
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        
        // Kamerani shu joyga ko'chirish
        transform.position = smoothedPosition;

        // Kamera doim Player-ga qarab turishi uchun
        transform.LookAt(target);
    }
}
