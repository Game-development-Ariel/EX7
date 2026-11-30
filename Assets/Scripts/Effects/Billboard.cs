using UnityEngine;

/// <summary>Keeps a flat picture turned to the camera. The soft glow around a bulb is a picture like this.</summary>
public class Billboard : MonoBehaviour
{
    private Transform viewer;

    private void Start()
    {
        viewer = Camera.main.transform;
    }

    // LateUpdate runs after the camera moved in this frame.
    private void LateUpdate()
    {
        transform.rotation = viewer.rotation;
    }
}
