using UnityEngine;

/// <summary>
/// Shows a welcome text when the player enters the temple zone.
/// </summary>
public class ZonaTemploTexto : MonoBehaviour
{
    /// <summary>
    /// Text shown when the player enters the zone.
    /// </summary>
    public GameObject textoBienvenida;

    /// <summary>
    /// Shows the welcome text when the player enters the trigger.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.name.Contains("XR"))
        {
            textoBienvenida.SetActive(true);
            Invoke("Apagar", 3f);
        }
    }

    /// <summary>
    /// Hides the welcome text after the delay.
    /// </summary>
    void Apagar()
    {
        textoBienvenida.SetActive(false);
    }
}
