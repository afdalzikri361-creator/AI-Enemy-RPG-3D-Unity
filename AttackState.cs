
using UnityEngine;

public class AttackState : StateMachineBehaviour
{
    Transform player;
    SimpleHealth playerHealth;
    float attackTimer;
    float attackRate = 1.5f;
    float attackDistance = 3.5f; // Jarak maksimum untuk menyerang

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Cari objek Player (Pastikan SistemPlayer punya Tag "Player")
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        // Cari skrip SimpleHealth di scene
        playerHealth = FindObjectOfType<SimpleHealth>();
        attackTimer = 0f;
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (player == null) return;

        // Menghadap ke arah player
        animator.transform.LookAt(player);

        // Hitung jarak antara musuh dan pemain
        float distance = Vector3.Distance(animator.transform.position, player.position);

        // Jika jarak terlalu jauh, keluar dari state attack (kembali ke Idle/Chase)
        if (distance > attackDistance)
        {
            animator.SetBool("isAttacking", false);
            return; // Berhenti mengeksekusi logika di bawah
        }

        // Jika jarak cukup dekat, mulai hitungan serangan
        attackTimer += Time.deltaTime;
        if (attackTimer >= attackRate)
        {
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(10);
                Debug.Log("Erika terkena serangan!");
            }
            attackTimer = 0f; // Reset timer
        }
    }
}
