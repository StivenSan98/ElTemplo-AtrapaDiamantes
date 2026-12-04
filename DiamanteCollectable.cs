using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

/// <summary>
/// Handles the collection of a diamond when the player grabs it.
/// </summary>
public class DiamanteCollectable : MonoBehaviour
{
    /// <summary>
    /// Indicates if this diamond was already collected.
    /// </summary>
    bool recogido = false;

    /// <summary>
    /// Subscribes to the grab event when the object is enabled.
    /// </summary>
    void OnEnable()
    {
        var grab = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if(grab) grab.selectEntered.AddListener(OnAgarrado);
    }

    /// <summary>
    /// Unsubscribes from the grab event when the object is disabled.
    /// </summary>
    void OnDisable()
    {
        var grab = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if(grab) grab.selectEntered.RemoveListener(OnAgarrado);
    }

    /// <summary>
    /// Called when the player grabs the diamond. Adds the diamond and removes it.
    /// </summary>
    void OnAgarrado(SelectEnterEventArgs args)
    {
        if(recogido) return;
        recogido = true;
        FindFirstObjectByType<GameManager>().RecogerDiamante();
        if(transform.parent != null) Destroy(transform.parent.gameObject);
        else Destroy(gameObject);
    }
}