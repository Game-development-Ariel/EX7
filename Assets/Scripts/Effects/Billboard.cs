using UnityEngine;

/// <summary>Keeps a flat picture turned to the camera. The soft glow around a bulb is a picture like this.</summary>
public class Billboard : MonoBehaviour
{
    [Tooltip("The hero's head (the camera). The picture turns the way it looks")]
    [SerializeField] private Transform viewer;

    // LateUpdate runs after the camera moved in this frame.
    private void LateUpdate()
    {
        transform.rotation = viewer.rotation;
    }
}
