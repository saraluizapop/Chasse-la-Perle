using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class PortalAltar : MonoBehaviour
{
    [Header("Configuration")]
    public int gemmesRequises = 3;
    public string nomSceneFinale = "Niveau 3";

    [Header("Visuels du portail")]
    public GameObject vortexVisuel;
    public ParticleSystem activationParticles;

    [Header("Audio (optionnel)")]
    public AudioSource audioSource;
    public AudioClip soundActivation;

    [Header("Effet de distorsion")]
    public Volume globalVolume;
    public float dureeTransition = 1.5f;

    private bool estActif = false;
    private bool transitionEnCours = false;

    void Start()
    {
        if (vortexVisuel != null) vortexVisuel.SetActive(false);

        // S'assure que le Volume est actif mais invisible (Weight = 0) pendant le jeu
        if (globalVolume != null)
        {
            globalVolume.gameObject.SetActive(true);
            globalVolume.enabled = true;
            globalVolume.weight = 0f;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (transitionEnCours) return;

        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            if (estActif)
            {
                LancerTeleportation(other.gameObject);
                return;
            }

            Inventaire inventory = other.GetComponent<Inventaire>();
            if (inventory == null) inventory = other.GetComponentInParent<Inventaire>();

            if (inventory != null && inventory.gemCount >= gemmesRequises)
            {
                inventory.gemCount -= gemmesRequises;
                ActiverPortail();
                LancerTeleportation(other.gameObject);
            }
            else if (inventory != null)
            {
                int manque = gemmesRequises - inventory.gemCount;
                CatGuide guide = Object.FindAnyObjectByType<CatGuide>();
                if (guide != null)
                {
                    guide.DonnerConseil("Il nous manque encore " + manque + " gemme(s) pour activer le portail !");
                }
            }
        }
    }

    private void ActiverPortail()
    {
        estActif = true;

        if (vortexVisuel != null) vortexVisuel.SetActive(true);
        if (activationParticles != null) activationParticles.Play();
        if (audioSource != null && soundActivation != null) audioSource.PlayOneShot(soundActivation);

        CatGuide guide = Object.FindAnyObjectByType<CatGuide>();
        if (guide != null)
        {
            guide.DonnerConseil("Le portail s'est ouvert !");
        }
    }

    private void LancerTeleportation(GameObject joueur)
    {
        // Désactive les contrôles du joueur pour éviter qu'il ne bouge pendant la distorsion
        CharacterController cc = joueur.GetComponent<CharacterController>();
        if (cc == null) cc = joueur.GetComponentInParent<CharacterController>();
        if (cc != null) cc.enabled = false;

        StartCoroutine(TransitionRoutine());
    }

    private IEnumerator TransitionRoutine()
    {
        transitionEnCours = true;
        float temps = 0f;

        if (globalVolume != null)
        {
            globalVolume.gameObject.SetActive(true);
            globalVolume.enabled = true;
        }

        while (temps < dureeTransition)
        {
            temps += Time.deltaTime;
            float t = Mathf.Clamp01(temps / dureeTransition);

            // Fait monter progressivement la distorsion de 0% à 100%
            if (globalVolume != null)
            {
                globalVolume.weight = t;
            }

            yield return null;
        }

        SceneManager.LoadScene(nomSceneFinale);
    }
}