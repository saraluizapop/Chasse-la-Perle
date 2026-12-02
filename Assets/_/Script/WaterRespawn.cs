using UnityEngine;

public class WaterRespawn : MonoBehaviour
{
    [Header("Where the player should reappear")]
    public Transform respawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (respawnPoint == null) return;

        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            CharacterController cc = other.GetComponent<CharacterController>();
            if (cc == null) cc = other.GetComponentInParent<CharacterController>();

            if (cc != null)
            {
                cc.enabled = false;
                cc.transform.position = respawnPoint.position;
                cc.transform.rotation = respawnPoint.rotation;
                cc.enabled = true;
            }
            else
            {
                other.transform.position = respawnPoint.position;
                other.transform.rotation = respawnPoint.rotation;
            }
        }
    }
}