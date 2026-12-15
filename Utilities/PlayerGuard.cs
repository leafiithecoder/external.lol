using GorillaLocomotion;
using UnityEngine;

namespace externallol;

/// <summary>
/// Null guards for the local-player objects the menu touches.
/// Every check uses Unity's overloaded == / !=, so destroyed objects count as null
/// (the ?. and ?? operators would not catch those).
/// </summary>
public static class PlayerGuard
{
    /// <summary>GTPlayer singleton is alive.</summary>
    public static bool HasPlayer => GTPlayer.Instance != null;

    /// <summary>
    /// GorillaTagger singleton is alive AND the members mods dereference constantly
    /// (rigidbody, colliders, hand transforms) are set.
    /// </summary>
    public static bool HasTagger
    {
        get
        {
            GorillaTagger tagger = GorillaTagger.Instance;

            return tagger != null &&
                   tagger.rigidbody        != null &&
                   tagger.headCollider     != null &&
                   tagger.bodyCollider     != null &&
                   tagger.leftHandTransform  != null &&
                   tagger.rightHandTransform != null;
        }
    }

    /// <summary>The local VRRig exists.</summary>
    public static bool HasLocalRig => VRRig.LocalRig != null;

    /// <summary>The local VRRig exists and its head/hand maps and targets are usable.</summary>
    public static bool HasRigParts
    {
        get
        {
            VRRig rig = VRRig.LocalRig;

            return rig != null &&
                   rig.head      != null && rig.head.rigTarget      != null &&
                   rig.leftHand  != null && rig.leftHand.rigTarget  != null &&
                   rig.rightHand != null && rig.rightHand.rigTarget != null;
        }
    }

    /// <summary>GTPlayer, GorillaTagger and the local rig are all ready.</summary>
    public static bool Ready => HasPlayer && HasTagger && HasLocalRig;

    /// <summary>The real controller transform for a hand, or false if the player isn't ready.</summary>
    public static bool TryGetController(bool left, out Transform controller)
    {
        controller = null;

        GTPlayer player = GTPlayer.Instance;

        if (player == null)
            return false;

        controller = player.GetControllerTransform(left);

        return controller != null;
    }

    /// <summary>The transform the controllers (and camera) are parented under, used for turning.</summary>
    public static bool TryGetTurnParent(out Transform turnParent)
    {
        turnParent = null;

        if (!TryGetController(false, out Transform controller))
            return false;

        turnParent = controller.parent;

        return turnParent != null;
    }
}
