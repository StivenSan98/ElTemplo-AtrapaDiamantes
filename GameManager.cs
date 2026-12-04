using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

/// <summary>
/// Controls the main game flow: menu, HUD, timer, diamonds and end screens.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("UI")]
    /// <summary>
    /// Canvas shown at the start with the main menu.
    /// </summary>
    public GameObject canvasMenuInicial;
    /// <summary>
    /// Canvas shown during gameplay with time and counter.
    /// </summary>
    public GameObject canvasHUD;
    /// <summary>
    /// Canvas shown when the time ends without winning.
    /// </summary>
    public GameObject canvasFinJuego;
    /// <summary>
    /// Canvas shown when the player wins.
    /// </summary>
    public GameObject canvasYouWin;
    /// <summary>
    /// Text that shows the remaining time.
    /// </summary>
    public TextMeshProUGUI textoTiempo;
    /// <summary>
    /// Text that shows the collected diamonds.
    /// </summary>
    public TextMeshProUGUI textoDiamantes;

    [Header("Menú y Créditos")]
    /// <summary>
    /// Panel that shows the credits information.
    /// </summary>
    public GameObject panelCreditos;
    /// <summary>
    /// Button to start the game.
    /// </summary>
    public GameObject btnIniciar; // <-- Nuevo
    /// <summary>
    /// Button to open the credits panel.
    /// </summary>
    public GameObject btnCreditos; // <-- Nuevo

    [Header("Juego")]
    /// <summary>
    /// Time remaining to finish the level.
    /// </summary>
    public float tiempoRestante = 40f;
    /// <summary>
    /// Number of diamonds collected by the player.
    /// </summary>
    public int diamantesRecogidos = 0;
    /// <summary>
    /// Total diamonds needed to win the game.
    /// </summary>
    public int diamantesTotales = 3;
    /// <summary>
    /// Sound played when a diamond is collected.
    /// </summary>
    public AudioClip clipDiamante;
    /// <summary>
    /// Indicates if the game is currently running.
    /// </summary>
    private bool juegoActivo = false;

    /// <summary>
    /// Initializes the menus, HUD and pauses the game at the start.
    /// </summary>
    void Start()
    {
        canvasMenuInicial.SetActive(true);
        canvasHUD.SetActive(false);
        canvasFinJuego.SetActive(false);
        canvasYouWin.SetActive(false);
        if (panelCreditos != null) panelCreditos.SetActive(false);
        Time.timeScale = 0;
        ActualizarHUD();
    }

    /// <summary>
    /// Checks keyboard input and updates the countdown while the game is active.
    /// </summary>
    void Update()
    {
        // C to open CREDITS
        if (!juegoActivo && canvasMenuInicial.activeSelf && panelCreditos != null && !panelCreditos.activeSelf && Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
        {
            MostrarCreditos();
        }

        // V or Esc to go BACK
        if (panelCreditos != null && panelCreditos.activeSelf && Keyboard.current != null && (Keyboard.current.vKey.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame))
        {
            OcultarCreditos();
        }

        // Enter to START only if credits are NOT open
        if (!juegoActivo && canvasMenuInicial.activeSelf && (panelCreditos == null || !panelCreditos.activeSelf) && Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
        {
            IniciarJuego();
        }

        // R to RESTART
        if (!juegoActivo && (canvasYouWin.activeSelf || canvasFinJuego.activeSelf) && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            Reiniciar();
        }

        if (!juegoActivo) return;

        tiempoRestante -= Time.deltaTime;
        ActualizarHUD();

        if (tiempoRestante <= 0)
        {
            FinJuego(false);
        }
    }

    /// <summary>
    /// Hides the menu, shows the HUD and starts the game.
    /// </summary>
    public void IniciarJuego()
    {
        canvasMenuInicial.SetActive(false);
        canvasHUD.SetActive(true);
        juegoActivo = true;
        Time.timeScale = 1;
    }

    /// <summary>
    /// Adds one diamond, plays the sound and checks the win condition.
    /// </summary>
    public void RecogerDiamante()
    {
        diamantesRecogidos++;
        if (clipDiamante != null)
            AudioSource.PlayClipAtPoint(clipDiamante, Camera.main.transform.position);
        ActualizarHUD();

        if (diamantesRecogidos >= diamantesTotales)
        {
            FinJuego(true);
        }
    }

    /// <summary>
    /// Updates the time and diamond texts on the HUD.
    /// </summary>
    void ActualizarHUD()
    {
        textoTiempo.text = Mathf.CeilToInt(tiempoRestante) + "s";
        textoDiamantes.text = "Diamantes: " + diamantesRecogidos + "/" + diamantesTotales;
    }

    /// <summary>
    /// Ends the game and shows the win or lose screen.
    /// </summary>
    public void FinJuego(bool gano)
    {
        juegoActivo = false;
        Time.timeScale = 0;
        canvasHUD.SetActive(false);
        if (gano) canvasYouWin.SetActive(true);
        else canvasFinJuego.SetActive(true);
    }

    /// <summary>
    /// Reloads the current scene to restart the game.
    /// </summary>
    public void Reiniciar()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Closes the application.
    /// </summary>
    public void Salir()
    {
        Application.Quit();
    }

    // CREDITS - HERE IS THE TRICK YOU ASKED FOR
    /// <summary>
    /// Shows the credits panel and hides the menu buttons.
    /// </summary>
    public void MostrarCreditos()
    {
        if (panelCreditos != null) panelCreditos.SetActive(true);
        // Hides the buttons when credits open
        if (btnIniciar != null) btnIniciar.SetActive(false);
        if (btnCreditos != null) btnCreditos.SetActive(false);
    }

    /// <summary>
    /// Hides the credits panel and shows the menu buttons again.
    /// </summary>
    public void OcultarCreditos()
    {
        if (panelCreditos != null) panelCreditos.SetActive(false);
        // Shows the buttons again when you close credits
        if (btnIniciar != null) btnIniciar.SetActive(true);
        if (btnCreditos != null) btnCreditos.SetActive(true);
    }
}