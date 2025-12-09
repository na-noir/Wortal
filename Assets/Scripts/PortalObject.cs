using UnityEngine;
using System.Collections;

public class PortalObject : MonoBehaviour
{
    bool isTeleporting = false;

    public void Teleport(Portal entry, Portal exit)
    {
        if (isTeleporting) return;
        isTeleporting = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (!rb)
        {
            Debug.LogWarning("PortalObject needs a Rigidbody.");
            return;
        }

        // ---- 1) Beregn ny position (samme portal-logik som player) ----

        // Rå position lige foran udgangsportalen – på den RIGTIGE side
        Vector3 rawExitPos = exit.transform.position - exit.transform.forward * 0.6f;

        // Find gulv under cuben (undgå loft/luft-problemer)
        Vector3 exitPos = rawExitPos;
        Ray downRay = new Ray(rawExitPos + Vector3.up * 1f, Vector3.down);

        if (Physics.Raycast(downRay, out RaycastHit groundHit, 3f))
        {
            // løft cuben lidt over gulvet – 0.25f = halv cubehøjde
            exitPos = groundHit.point + Vector3.up * 0.25f;
        }

        // ---- 2) Flyt cuben til exit-position ----
        transform.position = exitPos;

        // ---- 3) Ret cubens rotation i forhold til portalen ----
        // Denne linje gør at cubens retning følger portalrotationen
        transform.rotation = exit.transform.rotation;

        // ---- 4) Transformér velocity ----
        Vector3 localVelocity = entry.transform.InverseTransformDirection(rb.linearVelocity);
        Vector3 newVelocity = exit.transform.TransformDirection(localVelocity);

        rb.linearVelocity = newVelocity;

        // ---- 5) Cooldown for begge portaler ----
        exit.StartCoroutine(TeleportCooldown());
    }

    IEnumerator TeleportCooldown()
    {
        yield return new WaitForSeconds(0.2f);
        isTeleporting = false;
    }
}
