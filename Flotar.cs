using UnityEngine;

/// <summary>
/// Makes the parent object float up and down smoothly.
/// </summary>
public class FlotarPadre : MonoBehaviour
{
    /// <summary>
    /// Height of the floating movement.
    /// </summary>
    public float altura = 0.25f;
    /// <summary>
    /// Speed of the floating movement.
    /// </summary>
    public float velocidad = 2f;
    /// <summary>
    /// Initial position of the object.
    /// </summary>
    Vector3 posInicio;
    /// <summary>
    /// Saves the initial position when the game starts.
    /// </summary>
    void Start() { posInicio = transform.position; }
    /// <summary>
    /// Updates the floating position every frame.
    /// </summary>
    void Update()
    {
        float y = posInicio.y + Mathf.Sin(Time.time * velocidad) * altura;
        transform.position = new Vector3(posInicio.x, y, posInicio.z);
    }
}