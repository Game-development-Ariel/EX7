using System;
using UnityEngine;

/// <summary>
/// A stone in the earth. The spoon can't dig through it: he has to work it loose, one knock for every press of the action key.
/// After enough knocks it falls out of the earth and lies on the floor, and the digging goes on.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class DigStone : MonoBehaviour
{
    [Tooltip("How many knocks work the stone loose")]
    [SerializeField] private int knocksToLoosen = 4;

    [Tooltip("The stone itself. It turns a little with every knock, and falls when it is loose")]
    [SerializeField] private Transform shape;

    [Tooltip("The most the stone turns with one knock, in degrees")]
    [SerializeField] private float wiggle = 9f;

    [Tooltip("How fast the loose stone falls to the floor, in meters per second")]
    [SerializeField] private float fallSpeed = 3f;

    [Tooltip("The height of the stone's middle when it lies on the floor, in meters")]
    [SerializeField] private float restHeight = 0.08f;

    private Interactable interactable;
    private int knocks;

    /// <summary>True when the stone is out of the earth.</summary>
    public bool IsLoose { get; private set; }

    public Interactable Interactable => interactable;

    /// <summary>Raised with every knock that did not free the stone yet.</summary>
    public event Action Knocked;

    /// <summary>Raised when the stone falls out.</summary>
    public event Action CameLoose;

    private void Awake()
    {
        interactable = GetComponent<Interactable>();
    }

    private void OnEnable()
    {
        interactable.Used += Knock;
    }

    private void OnDisable()
    {
        interactable.Used -= Knock;
    }

    private void Knock()
    {
        knocks++;
        shape.Rotate(UnityEngine.Random.insideUnitSphere * wiggle);
        if (knocks < knocksToLoosen)
        {
            Knocked?.Invoke();
            return;
        }
        IsLoose = true;
        interactable.enabled = false;
        CameLoose?.Invoke();
    }

    private void Update()
    {
        if (IsLoose && shape.position.y > restHeight)
        {
            shape.position = Vector3.MoveTowards(shape.position, new Vector3(shape.position.x, restHeight, shape.position.z), fallSpeed * Time.deltaTime);
        }
    }
}
