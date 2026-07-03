using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 7f;
    public float jumpForce = 8f;
    public int score = 0; // Ochko hisoblash uchun o'zgaruvchi

    private Rigidbody rb;
    private bool isGrounded;
    private Vector3 moveInput;
    private bool jumpPressed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        
        rb.freezeRotation = true;
        // Devordan o'tib ketmaslik uchun fizika sozlamalari
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        // Interpolation ba'zi kompyuterlarda "lag" (kechikish) hissini bergani uchun o'chirildi
        rb.interpolation = RigidbodyInterpolation.None; 
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null && kb.spaceKey.wasPressedThisFrame && isGrounded)
        {
            jumpPressed = true;
        }
    }

    void FixedUpdate()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            moveInput = Vector3.zero;
            if (kb.wKey.isPressed) moveInput.z += 1f;
            if (kb.sKey.isPressed) moveInput.z -= 1f;
            if (kb.aKey.isPressed) moveInput.x -= 1f;
            if (kb.dKey.isPressed) moveInput.x += 1f;
            moveInput = moveInput.normalized;
        }

        Vector3 targetVelocity = moveInput * moveSpeed;
        targetVelocity.y = rb.linearVelocity.y; // Sakrash saqlanib qoladi
        rb.linearVelocity = targetVelocity;

        if (jumpPressed)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpPressed = false;
            isGrounded = false;
        }
    }

    void OnCollisionStay(Collision collision)
    {
        if (collision.contacts.Length > 0 && collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }

    // Narsa olinganda Rotator shu funksiyani chaqiradi
    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    // Siz qo'shgan (Unity'dagi) haqiqiy matnni (Text) izlab, o'shani ichini yangilaydi
    private void UpdateScoreUI()
    {
        // Avval Sahnadagi nomi "ScoreText" yoki shunga o'xshash bo'lgan matnni topishga harakat qiladi
        GameObject uiTextObj = GameObject.Find("ScoreText");
        
        // Agar nomi bunday bo'lmasa, sahnadagi har qanday TMP_Text (TextMeshPro) ni oladi
        if (uiTextObj == null)
        {
            var allTexts = FindObjectsOfType<TMPro.TMP_Text>();
            foreach(var t in allTexts)
            {
                if(t.gameObject.name.ToLower().Contains("score"))
                {
                    uiTextObj = t.gameObject;
                    break;
                }
            }
        }

        if (uiTextObj != null)
        {
            TMPro.TMP_Text tmp = uiTextObj.GetComponent<TMPro.TMP_Text>();
            if (tmp != null)
            {
                // Siz o'rnatgan shrift dizayniga tegmasdan, faqat yozuvni o'zgartiradi
                tmp.text = "Score: " + score;
            }
        }
    }
}
