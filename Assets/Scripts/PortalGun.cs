using UnityEngine;

public class PortalGun : MonoBehaviour
{
    public Transform playerCamera;
    public float maxDistance = 50f;

    [Header("Portal Prefabs")]
    public GameObject bluePortalPrefab;
    public GameObject orangePortalPrefab;

    [Header("Raycast")]
    // Vælg hvilke layers portalen MÅ ramme (fx Walls, Default, osv.)
    // Husk at fjerne "Player"-layer i Inspector
    public LayerMask raycastMask = ~0;

    GameObject bluePortalInstance;
    GameObject orangePortalInstance;

    void Start()
    {
        if (playerCamera == null && Camera.main)
            playerCamera = Camera.main.transform;
    }

    void Update()
    {
        // Venstre klik: blå portal
        if (Input.GetMouseButtonDown(0))
        {
            ShootPortal(ref bluePortalInstance, bluePortalPrefab, "BLUE");
        }

        // Højre klik: orange portal
        if (Input.GetMouseButtonDown(1))
        {
            ShootPortal(ref orangePortalInstance, orangePortalPrefab, "ORANGE");
        }
    }

    void ShootPortal(ref GameObject portalInstance, GameObject portalPrefab, string label)
    {
        Ray ray = new Ray(playerCamera.position, playerCamera.forward);

        // Brug LayerMask så vi IKKE rammer Player-layer
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, raycastMask))
        {
            Debug.Log($"{label} hit: {hit.collider.name} at {hit.point}");

            // Hvis vi allerede har en portal, flyt den. Ellers spawn en ny.
            if (portalInstance == null)
            {
                portalInstance = Instantiate(portalPrefab);
            }

            // Positionér portalen lidt ud fra overfladen
            Vector3 pos = hit.point + hit.normal * 0.01f;
            portalInstance.transform.position = pos;

            // Vender portalen MOD spilleren
            portalInstance.transform.rotation = Quaternion.LookRotation(-hit.normal, Vector3.up);

            // HVER gang vi har flyttet/spawnet en portal, prøver vi at linke dem
            UpdatePortalLinks();
        }
        else
        {
            Debug.Log($"{label} raycast hit nothing");
        }
    }

    void UpdatePortalLinks()
    {
        if (bluePortalInstance == null || orangePortalInstance == null) return;

        Portal bluePortal = bluePortalInstance.GetComponent<Portal>();
        Portal orangePortal = orangePortalInstance.GetComponent<Portal>();

        if (bluePortal != null && orangePortal != null)
        {
            bluePortal.linkedPortal = orangePortal;
            orangePortal.linkedPortal = bluePortal;
        }
    }
}
