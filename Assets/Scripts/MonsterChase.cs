using UnityEngine;

public class MonsterChase : MonoBehaviour
{
    [Header("References")]
    public Transform player;          // Playerens transform
    public Transform playerSpawn;     // Hvor spilleren respawner
    public Transform monsterSpawn;    // Hvor monsteret starter/resetter

    [Header("Movement")]
    public float moveSpeed = 4f;
    public float stopDistance = 1.2f; // hvor tæt på spilleren monsteret stopper

    bool isChasing = false;

    void Update()
    {
        if (!isChasing || player == null) return;

        // Bevæg mod spilleren på XZ-plan (ingen hopping)
        Vector3 targetPos = player.position;
        targetPos.y = transform.position.y; // hold monsteret i samme højde

        Vector3 dir = (targetPos - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, targetPos);

        if (distance > stopDistance)
        {
            transform.position += dir * moveSpeed * Time.deltaTime;
            // Optionelt: kig mod spilleren
            if (dir.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(dir);
        }
    }

    public void StartChase()
    {
        if (monsterSpawn != null)
            transform.position = monsterSpawn.position;

        isChasing = true;
    }

    public void StopChase()
    {
        isChasing = false;

        if (monsterSpawn != null)
            transform.position = monsterSpawn.position;
    }

    // Når monsteret rammer spilleren
    void OnTriggerEnter(Collider other)
    {
        if (!isChasing) return;

        PlayerMove playerMove = other.GetComponent<PlayerMove>()
                            ?? other.GetComponentInParent<PlayerMove>();

        if (playerMove != null)
        {
            RespawnPlayer(playerMove);
        }
    }

    void RespawnPlayer(PlayerMove playerMove)
    {
        CharacterController cc = playerMove.GetComponent<CharacterController>();

        if (cc != null) cc.enabled = false;

        if (playerSpawn != null)
            playerMove.transform.position = playerSpawn.position;

        if (cc != null) cc.enabled = true;

        // Stop jagt og send monster hjem igen
        StopChase();
    }
}
