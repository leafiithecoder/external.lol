using System.Collections.Generic;
using externallol.Classes;
using UnityEngine;
using UnityEngine.UI;

namespace externallol.Menu;

/// <summary>
/// Resolves which menu button a pointer (VR fingertip or desktop mouse) is on.
///
/// This replaces the old per-button BoxCollider + OnTriggerEnter approach, which depended on a
/// rigidbody being in the hand's hierarchy, on the physics layer matrix, on trigger events not being
/// missed on fast taps, and on a single shared cooldown. Here every button is just a box in the
/// menu's local space and the test is plain geometry, so it behaves the same in every mode and the
/// menu no longer needs a collider per button.
/// </summary>
internal static class MenuInput
{
    internal sealed class Target
    {
        public ButtonInfo   info;
        public bool         incremental;
        public bool         positive;
        public Vector3      center;      // menu-local
        public Vector3      size;        // menu-local, full extents
        public ColorChanger color;
        public Text         label;       // main label (non-incremental buttons)
    }

    // How far (in metres) a fingertip may be in front of / behind a button face and still count,
    // and how much sideways forgiveness it gets. Buttons are only ~9mm thick, so the depth reach
    // matters: it is what lets a fast tap or a finger that pokes through still register.
    private const float FrontReach = 0.015f;
    private const float BackReach  = 0.030f;
    private const float SideSlop   = 0.004f;

    private static readonly List<Target> Targets = new(32);
    private static          Target       hovered;

    internal static IReadOnlyList<Target> All => Targets;

    internal static void Clear()
    {
        Targets.Clear();
        hovered = null;
    }

    internal static Target Register(
            ButtonInfo   info,
            Vector3      center,
            Vector3      size,
            bool         incremental,
            bool         positive,
            ColorChanger color)
    {
        Target target = new()
        {
                info        = info,
                incremental = incremental,
                positive    = positive,
                center      = center,
                size        = size,
                color       = color,
        };

        Targets.Add(target);

        return target;
    }

    internal static void AttachLabel(ButtonInfo info, Text label)
    {
        for (int i = 0; i < Targets.Count; i++)
        {
            if (Targets[i].info == info && !Targets[i].incremental)
            {
                Targets[i].label = label;

                return;
            }
        }
    }

    /// <summary>Highlights the hovered button (and un-highlights the previous one).</summary>
    internal static void SetHover(Target target)
    {
        if (target == hovered)
            return;

        if (hovered != null && hovered.color != null)
            hovered.color.SetHighlight(false);

        hovered = target;

        if (hovered != null && hovered.color != null)
            hovered.color.SetHighlight(true);
    }

    /// <summary>The button a fingertip at <paramref name="worldPoint"/> is touching, if any.</summary>
    internal static Target HitPoint(Transform menuTransform, Vector3 worldPoint)
    {
        Vector3 point = menuTransform.InverseTransformPoint(worldPoint);

        Vector3 scale = menuTransform.lossyScale;
        float   ix    = InverseScale(scale.x);
        float   iy    = InverseScale(scale.y);
        float   iz    = InverseScale(scale.z);

        Target best      = null;
        float  bestScore = float.MaxValue;

        for (int i = 0; i < Targets.Count; i++)
        {
            Target  target = Targets[i];
            Vector3 half   = target.size * 0.5f;

            float dx = point.x - target.center.x;
            float dy = Mathf.Abs(point.y - target.center.y);
            float dz = Mathf.Abs(point.z - target.center.z);

            if (dy > half.y + SideSlop * iy)
                continue;

            if (dz > half.z + SideSlop * iz)
                continue;

            if (dx > half.x + FrontReach * ix ||
                dx < -half.x - BackReach * ix)
                continue;

            // Prefer the button the point is closest to the middle of (only matters if zones overlap).
            float score = dy / Mathf.Max(half.y, 0.0001f) + dz / Mathf.Max(half.z, 0.0001f);

            if (score < bestScore)
            {
                bestScore = score;
                best      = target;
            }
        }

        return best;
    }

    /// <summary>The nearest button a world-space ray passes through, if any.</summary>
    internal static Target Raycast(Transform menuTransform, Ray ray)
    {
        // Work in menu-local space, where every button is an axis-aligned box.
        // InverseTransformVector is affected by scale, so the ray parameter stays consistent.
        Vector3 origin    = menuTransform.InverseTransformPoint(ray.origin);
        Vector3 direction = menuTransform.InverseTransformVector(ray.direction);

        Vector3 scale = menuTransform.lossyScale;
        float   ix    = InverseScale(scale.x);
        float   iy    = InverseScale(scale.y);
        float   iz    = InverseScale(scale.z);

        Target best     = null;
        float  bestTime = float.MaxValue;

        for (int i = 0; i < Targets.Count; i++)
        {
            Target  target = Targets[i];
            Vector3 half   = target.size * 0.5f;

            float tMin = 0f;
            float tMax = float.MaxValue;

            if (!Slab(origin.x, direction.x,
                      target.center.x - half.x - BackReach * ix,
                      target.center.x + half.x + FrontReach * ix,
                      ref tMin, ref tMax))
                continue;

            if (!Slab(origin.y, direction.y,
                      target.center.y - half.y - SideSlop * iy,
                      target.center.y + half.y + SideSlop * iy,
                      ref tMin, ref tMax))
                continue;

            if (!Slab(origin.z, direction.z,
                      target.center.z - half.z - SideSlop * iz,
                      target.center.z + half.z + SideSlop * iz,
                      ref tMin, ref tMax))
                continue;

            if (tMin < bestTime)
            {
                bestTime = tMin;
                best     = target;
            }
        }

        return best;
    }

    private static bool Slab(float origin, float direction, float min, float max, ref float tMin, ref float tMax)
    {
        if (Mathf.Abs(direction) < 1e-8f)
            return origin >= min && origin <= max;

        float t1 = (min - origin) / direction;
        float t2 = (max - origin) / direction;

        if (t1 > t2)
            (t1, t2) = (t2, t1);

        if (t1 > tMin)
            tMin = t1;

        if (t2 < tMax)
            tMax = t2;

        return tMin <= tMax;
    }

    private static float InverseScale(float scale) =>
            Mathf.Abs(scale) < 0.0001f ? 1f : 1f / Mathf.Abs(scale);
}
