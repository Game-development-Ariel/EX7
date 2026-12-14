using UnityEngine;

/// <summary>Shows an object when the thing on the same object is used: the white sandbag appears after the hero wrote on it.</summary>
[RequireComponent(typeof(Interactable))]
public class ShownWhenUsed : MonoBehaviour
{
    [SerializeField] private GameObject shown;

    private Interactable interactable;

    private void Awake()
    {
        interactable = GetComponent<Interactable>();
    }

    private void OnEnable()
    {
        interactable.Used += Show;
    }

    private void OnDisable()
    {
        interactable.Used -= Show;
    }

    private void Show()
    {
        shown.SetActive(true);
    }
}
