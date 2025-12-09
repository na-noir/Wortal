using UnityEngine;
using UnityEngine.SceneManagement;

public class WinTrigger : MonoBehaviour
{
    public string winSceneName = "WinScreen";

    private void OnTriggerEnter(Collider other)
    {
        // Kun spilleren skal kunne vinde
        PlayerMove player = other.GetComponent<PlayerMove>()
                        ?? other.GetComponentInParent<PlayerMove>();

        if (player != null)
        {
            SceneManager.LoadScene(winSceneName);
        }
    }
}
