using UnityEngine;

/// <summary>
/// Rotates the object around its Z axis.
/// </summary>
public class GirarZ : MonoBehaviour
{
    /// <summary>
    /// Rotation speed in degrees per second.
    /// </summary>
    public float velocidad = 90f;
    /// <summary>
    /// Rotates the object every frame.
    /// </summary>
    void Update()
    {
        transform.Rotate(0, 0, velocidad * Time.deltaTime, Space.Self);
    }
}