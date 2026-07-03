using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyController : MonoBehaviour
{
    [Header("Dushman harakati sozlamalari")]
    [Tooltip("Quvishni boshlash masofasi")]
    public float chaseRange = 200f; // 4-MUAMMO YECHIMI: Masofa ancha uzaytirildi

    private Transform playerTarget;
    private NavMeshAgent navAgent;

    void Start()
    {
        navAgent = GetComponent<NavMeshAgent>();

        GameObject playerObj = GameObject.Find("player");
        if (playerObj != null)
        {
            playerTarget = playerObj.transform;
        }

        // Enemy ham Game Over chiqarishi uchun unga avtomatik Bomb skriptini qo'shamiz
        if (GetComponent<Bomb>() == null)
        {
            gameObject.AddComponent<Bomb>();
        }
    }

    void Update()
    {
        if (playerTarget == null) return;

        // Masofadan qat'i nazar, doim Player'ni quvlash
        navAgent.SetDestination(playerTarget.position);
    }
}
