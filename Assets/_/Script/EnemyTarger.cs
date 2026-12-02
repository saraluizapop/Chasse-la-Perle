using UnityEngine;

public class EnemyTarget : MonoBehaviour
{
    [Header("Points de vie")]
    public int vie = 1;

    [Header("Effets de mort")]
    public GameObject particulesMort;
    public AudioClip sonMort;
    [Range(0f, 1f)]
    public float volumeSon = 1f;

    public void SubirDegats(int degats)
    {
        vie -= degats;
        if (vie <= 0)
        {
            Mourir();
        }
    }

    private void Mourir()
    {
        // 1. Joue le son de mort même après la destruction de l'ennemi
        if (sonMort != null)
        {
            AudioSource.PlayClipAtPoint(sonMort, transform.position, volumeSon);
        }

        // 2. Préviens le gestionnaire de la porte extérieure (s'il est actif)
        CastleGateManager gateManager = Object.FindAnyObjectByType<CastleGateManager>();
        if (gateManager != null && gateManager.gameObject.activeInHierarchy)
        {
            gateManager.EnnemiElimine();
        }

        // 3. Préviens le gestionnaire de la cage intérieure (s'il est actif)
        ArenaManager arena = Object.FindAnyObjectByType<ArenaManager>();
        if (arena != null && arena.gameObject.activeInHierarchy)
        {
            arena.MonstreMort();
        }

        // 4. Particules de mort
        if (particulesMort != null)
        {
            Instantiate(particulesMort, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}