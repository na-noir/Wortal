using UnityEngine;

public class DeathZone : MonoBehaviour
{
    [Header("Respawn Points")]
    public Transform playerSpawn;
    public Transform cubeSpawn;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("DeathZone hit by: " + other.name);

        // 1) Tjek f�rst om det er spilleren
        PlayerMove player = other.GetComponent<PlayerMove>()
                          ?? other.GetComponentInParent<PlayerMove>();

        if (player != null)
        {
            RespawnPlayer(player);
            return;
        }

        // 2) Ellers tjek om det er en cube / andet portal-objekt
        PortalObject portalObj = other.GetComponent<PortalObject>()
                                ?? other.GetComponentInParent<PortalObject>();

        if (portalObj != null)
        {
            RespawnCube(portalObj);
            return;
        }
    }

    void RespawnPlayer(PlayerMove player)
    {
        if (playerSpawn == null)
        {
            Debug.LogWarning("DeathZone: PlayerSpawn is not set!");
            return;
        }

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        player.transform.position = playerSpawn.position;

        if (cc != null) cc.enabled = true;

        Debug.Log("Player respawned at PlayerSpawn");
    }

    void RespawnCube(PortalObject portalObj)
    {
        if (cubeSpawn == null)
        {
            Debug.LogWarning("DeathZone: CubeSpawn is not set!");
            return;
        }

        Transform t = portalObj.transform;
        Rigidbody rb = portalObj.GetComponent<Rigidbody>();

        // Flyt cube til spawn
        t.position = cubeSpawn.position;

        // Nulstil fart s� den ikke flyver videre
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        Debug.Log("Cube respawned at CubeSpawn");
    }
}
