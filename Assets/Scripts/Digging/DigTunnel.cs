using UnityEngine;

/// <summary>
/// The tunnel the hero digs, as a place: the tiles behind the sack cloth that hangs over its mouth.
/// Inside, the cloth hides him from the guards' eyes. This object stands at the mouth of the tunnel.
/// </summary>
public class DigTunnel : MonoBehaviour
{
    [SerializeField] private Transform hero;

    [Tooltip("The middle of every tile of the tunnel: the tile behind the sandbags and all the tiles he digs")]
    [SerializeField] private Vector3[] tiles = new Vector3[0];

    [Tooltip("The side of one tile, in meters")]
    [SerializeField] private float tileSize = 1.5f;

    /// <summary>True while the hero is in his tunnel, behind the cloth.</summary>
    public bool HeroIsInside => TunnelRules.IsOnAnyTile(hero.position, tiles, tileSize);

    /// <summary>The mouth of the tunnel: where its sound and its light come out to the corridor.</summary>
    public Vector3 Mouth => transform.position;

    /// <summary>The hero's place seen from the mouth: Z is how deep he is in the tunnel, and a negative Z is the corridor.</summary>
    public Vector3 HeroFromMouth => transform.InverseTransformPoint(hero.position);
}
