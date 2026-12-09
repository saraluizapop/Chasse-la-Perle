using UnityEngine;

public class MagicProjectile : MonoBehaviour
{
    [Header("Paramètres")]
    public float vitesse = 25f;
    public float dureeDeVie = 3.5f;
    public int degats = 1;

    [Header("Effet d'impact (Optionnel)")]
    public GameObject effetImpact;

    void Start()
    {
        Destroy(gameObject, dureeDeVie);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * vitesse * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player") || other.isTrigger)
        {
            return;
        }

        EnemyTarget ennemi = other.GetComponent<EnemyTarget>();
        if (ennemi == null)
        {
            ennemi = other.GetComponentInParent<EnemyTarget>();
        }

        if (ennemi != null)
        {
            ennemi.SubirDegats(degats);
        }

        DetruireProjectile();
    }

    private void DetruireProjectile()
    {
        if (effetImpact != null)
        {
            Instantiate(effetImpact, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}