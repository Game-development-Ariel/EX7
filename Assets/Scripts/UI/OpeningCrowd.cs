using UnityEngine;

/// <summary>
/// The crowd of the opening film: dark figures without faces. While the music plays each one jumps to the beat in its own way.
/// When the attack starts they run, some to the left and some to the right, the close ones faster, until the field is empty.
/// </summary>
public class OpeningCrowd : MonoBehaviour
{
    [SerializeField] private OpeningFilm film;

    [Tooltip("The figures. Their places in the scene are where they dance")]
    [SerializeField] private RectTransform[] dancers;

    [Tooltip("The beat of the party music, in beats per minute. The crowd jumps with it")]
    [SerializeField] private float beatsPerMinute = 140f;

    [Tooltip("How high a figure jumps at full dance, as a part of its own height")]
    [SerializeField] private float jumpHeight = 0.09f;

    [Tooltip("How far a figure leans from side to side while it dances, in degrees")]
    [SerializeField] private float sway = 5f;

    [Tooltip("How fast a figure runs at full panic, in its own widths per second")]
    [SerializeField] private float runSpeed = 1.1f;

    [Tooltip("How far a running figure leans into its run, in degrees")]
    [SerializeField] private float runLean = 16f;

    [Tooltip("Beats of the music for one lean to the side and back while dancing")]
    [SerializeField] private float beatsPerSway = 2f;

    [Tooltip("The weakest dancer, as a part of the strongest. Every figure gets its own strength between the two")]
    [Range(0f, 1f)]
    [SerializeField] private float weakestEnergy = 0.6f;

    [Tooltip("Fractions that give every figure its own place in the beat and its own strength. Any fractions that don't repeat quickly work")]
    [SerializeField] private float phaseStep = 0.37f;
    [SerializeField] private float energyStep = 0.61f;

    private Vector2[] homes;
    private float[] ranAway; // How far each figure has run from its place, in pixels.
    private float lastMovementTime = -1f;

    private void Start()
    {
        homes = new Vector2[dancers.Length];
        ranAway = new float[dancers.Length];
        for (int i = 0; i < dancers.Length; i++)
        {
            homes[i] = dancers[i].anchoredPosition;
        }
    }

    private void Update()
    {
        OpeningLook look = film.Look;
        float beats = Waves.Beats(film.MovementTime, beatsPerMinute);
        // The time that passed on the film's own clock, which stands still while the film is frozen.
        float passed = lastMovementTime < 0f ? 0f : film.MovementTime - lastMovementTime;
        lastMovementTime = film.MovementTime;
        for (int i = 0; i < dancers.Length; i++)
        {
            RectTransform dancer = dancers[i];
            // Each figure gets its own numbers from its place in the list, so they don't all move as one.
            float offset = Waves.Spread(i, phaseStep);
            float energy = Mathf.Lerp(weakestEnergy, 1f, Waves.Spread(i, energyStep));
            // Every second figure runs left and the others run right, so they cross each other: nobody knows where to run.
            float side = -Waves.Alternate(i);

            // |sin| is a bounce: up and down once every beat, never below the ground.
            float jump = Mathf.Abs(Mathf.Sin((beats + offset) * Waves.HalfTurn)) * jumpHeight * energy * look.dance * dancer.rect.height;
            ranAway[i] += look.panic * runSpeed * energy * dancer.rect.width * passed;

            dancer.anchoredPosition = homes[i] + new Vector2(side * ranAway[i], jump);
            float lean = Waves.Sine(beats / beatsPerSway + offset) * sway * look.dance - side * runLean * look.panic;
            dancer.localRotation = Quaternion.Euler(0f, 0f, lean);
        }
    }
}
