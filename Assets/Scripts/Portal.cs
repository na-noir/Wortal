using UnityEngine;

public class Portal : MonoBehaviour
{
    [Header("Link")]
    public Portal linkedPortal;      // Den portal vi kommer ud af
    public float exitOffset = 1f;    // Hvor langt foran portalen spilleren lander

    bool isTeleporting;              // For at undgå ping-pong teleport

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Portal {name} triggered by {other.name}");

        if (linkedPortal == null)
        {
            Debug.LogWarning($"Portal {name} has no linkedPortal set!");
            return;
        }

        if (isTeleporting) return;

        // Først: Tjek om det er et PORTAL-OBJEKT (cube, fysik-ting osv.)
        PortalObject portalObj = other.GetComponent<PortalObject>()
                                ?? other.GetComponentInParent<PortalObject>();

        if (portalObj != null)
        {
            TeleportObject(portalObj);
            return; // Stop her – ingen player-teleport
        }

        // Hvis ikke cube → tjek om det er spilleren
        PlayerMove player = other.GetComponent<PlayerMove>()
                            ?? other.GetComponentInParent<PlayerMove>();

        if (player != null)
        {
            StartTeleportPlayer(player);
        }
        else
        {
            Debug.Log("No PortalObject or PlayerMove found on collider or parent, ignoring.");
        }
    }

    // --------------------------
    // TELEPORT PLAYER
    // --------------------------
    void StartTeleportPlayer(PlayerMove player)
    {
        isTeleporting = true;
        linkedPortal.isTeleporting = true;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        Transform target = linkedPortal.transform;

        // Udgangsposition: modsat retning
        Vector3 rawExitPos = target.position - target.forward * exitOffset;

        // Find gulv under spilleren
        Vector3 exitPos = rawExitPos;
        Ray downRay = new Ray(rawExitPos + Vector3.up * 2f, Vector3.down);

        if (Physics.Raycast(downRay, out RaycastHit groundHit, 5f))
        {
            float halfHeight = cc != null ? cc.height * 0.5f : 1f;
            exitPos = groundHit.point + Vector3.up * halfHeight;
        }

        player.transform.position = exitPos;

        // Roter spilleren
        Vector3 flatForward = target.forward;
        flatForward.y = 0f;
        if (flatForward.sqrMagnitude > 0.001f)
            player.transform.rotation = Quaternion.LookRotation(flatForward);

        if (cc != null) cc.enabled = true;

        Invoke(nameof(ResetTeleport), 0.2f);
    }

    // --------------------------
    // TELEPORT CUBE / FYSIK OBJEKT
    // --------------------------
    void TeleportObject(PortalObject obj)
    {
        isTeleporting = true;
        linkedPortal.isTeleporting = true;

        obj.Teleport(this, linkedPortal);

        Invoke(nameof(ResetTeleport), 0.2f);
    }

    void ResetTeleport()
    {
        isTeleporting = false;
        if (linkedPortal != null)
            linkedPortal.isTeleporting = false;
    }
}
