using UnityEngine;
using TMPro; 
using UnityEngine.SceneManagement; 
using UnityEngine.InputSystem; 
using UnityEngine.AI; // NavMesh uchun kerak

public class Bomb : MonoBehaviour
{
    [Header("UI Sozlamalari")]
    [Tooltip("Ekranga chiqadigan Game Over yozuvi obyekti")]
    public GameObject gameOverText;

    private static bool isGameOver = false;
    private static bool uiActivated = false;

    void Awake()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        uiActivated = false;
    }

    void Start()
    {
        // Agar bu skript Enemy ga avtomatik qo'shilgan bo'lsa, dushmanni tasodifiy joyga ko'chirmaymiz
        if (GetComponent<EnemyController>() == null)
        {
            MoveToRandomLocation();
        }

        if (gameOverText == null)
        {
            GameObject foundText = GameObject.Find("GameOverText");
            if (foundText != null)
            {
                gameOverText = foundText;
            }
        }

        if (gameOverText != null && gameOverText != this.gameObject)
        {
            gameOverText.SetActive(false);
        }
    }

    void Update()
    {
        if (isGameOver)
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && (kb.rKey.wasPressedThisFrame || kb.rKey.isPressed))
            {
                Time.timeScale = 1f;
                isGameOver = false;
                uiActivated = false;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }

    private void MoveToRandomLocation()
    {
        bool foundValidPosition = false;
        
        // Player'ni topib olish (bomba uning ustida paydo bo'lmasligi uchun)
        GameObject playerObj = GameObject.Find("player");
        Vector3 playerPos = playerObj != null ? playerObj.transform.position : Vector3.zero;
        
        for (int i = 0; i < 30; i++)
        {
            Vector3 randomPoint = new Vector3(Random.Range(-18f, 18f), 0.5f, Random.Range(-18f, 18f));
            
            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomPoint, out hit, 1.5f, NavMesh.AllAreas))
            {
                // 🔥 ASOSIY QISM: Agar topilgan joy Player'ga juda yaqin (5 metrdan yaqin) bo'lsa, bu joyni bekor qilib boshqasini qidiradi
                if (playerObj != null && Vector3.Distance(hit.position, playerPos) < 5f)
                {
                    continue; // Siklni keyingi bosqichiga o'tkazib yuborish
                }

                transform.position = hit.position + Vector3.up * 0.5f; 
                foundValidPosition = true;
                break; 
            }
        }

        if (!foundValidPosition)
        {
            Debug.LogWarning("Bomba uchun mos joy topilmadi, u o'zining eski joyida qoladi.");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<PlayerController>() != null)
        {
            TriggerGameOver();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        if (isGameOver) return;
        
        isGameOver = true;

        if (gameOverText != null)
        {
            gameOverText.SetActive(true);
            TMP_Text tmpText = gameOverText.GetComponent<TMP_Text>();
            if (tmpText != null)
            {
                tmpText.text = "GAME OVER\n<size=25>Qayta boshlash uchun 'R' ni bosing</size>";
            }
            uiActivated = true;
        }

        Time.timeScale = 0f;
    }

    void OnGUI()
    {
        if (isGameOver && !uiActivated)
        {
            GUIStyle style = new GUIStyle();
            style.fontSize = 80;
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = Color.red;
            style.alignment = TextAnchor.MiddleCenter;

            GUI.Label(new Rect(0, 0, Screen.width, Screen.height), "GAME OVER\nQayta boshlash uchun 'R' ni bosing", style);
        }
    }
}
