using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [Header("UI")]
    public GameObject panelPause;

    [Header("Bouton Mute (Images)")]
    public Image imageBoutonMute;
    public Sprite spriteSonActif;
    public Sprite spriteSonMuet;

    [Header("Scène du Menu")]
    public string nomSceneMenu = "MainMenu";

    private bool estEnPause = false;
    private bool estMuet = false;

    void Start()
    {
        if (panelPause != null)
            panelPause.SetActive(false);

        estMuet = AudioListener.volume == 0f;
        MettreAJourIconeMute();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (estEnPause)
                Reprendre();
            else
                MettreEnPause();
        }
    }

    public void MettreEnPause()
    {
        estEnPause = true;
        if (panelPause != null) panelPause.SetActive(true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Reprendre()
    {
        estEnPause = false;
        if (panelPause != null) panelPause.SetActive(false);

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ToggleMute()
    {
        estMuet = !estMuet;
        AudioListener.volume = estMuet ? 0f : 1f;
        MettreAJourIconeMute();
    }

    public void RetourAuMenu()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(nomSceneMenu);
    }

    private void MettreAJourIconeMute()
    {
        if (imageBoutonMute != null)
        {
            imageBoutonMute.sprite = estMuet ? spriteSonMuet : spriteSonActif;
        }
    }
}