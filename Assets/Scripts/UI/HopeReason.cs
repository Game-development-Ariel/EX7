using UnityEngine;

/// <summary>
/// Shows next to the hope bar why the hope just changed, for a few seconds: "+10  food", "-10  caught".
/// This is how the player learns what raises hope and what lowers it.
/// </summary>
public class HopeReason : MonoBehaviour
{
    [SerializeField] private Hope hope;

    [Tooltip("The line next to the hope bar")]
    [SerializeField] private ThoughtLine line;

    [SerializeField] private float seconds = 4f;

    private void OnEnable()
    {
        hope.ChangedBecause += Show;
    }

    private void OnDisable()
    {
        hope.ChangedBecause -= Show;
    }

    private void Show(int change, string reason)
    {
        // A plus sign before a rise. A fall already has its minus sign.
        string sign = change > 0 ? "+" : "";
        line.Show(sign + change + "   " + reason, seconds);
    }
}
