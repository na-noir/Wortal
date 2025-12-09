using UnityEngine;

public class MonsterTrigger : MonoBehaviour
{
    public MonsterChase monster;   // Reference til monsteret
    public bool triggerOnce = true;

    bool hasTriggered = false;

    void OnTriggerEnter(Collider other)
    {
        if (hasTriggered && triggerOnce) return;

        PlayerMove player = other.GetComponent<PlayerMove>()
                          ?? other.GetComponentInParent<PlayerMove>();

        if (player != null && monster != null)
        {
            monster.StartChase();
            hasTriggered = true;
            Debug.Log("Monster chase started!");
        }
    }
}
