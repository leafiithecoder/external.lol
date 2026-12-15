using GorillaLocomotion;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using static externallol.Menu.Main;

namespace externallol.Mods
{
    public class Player
    {
        public static void GrabRig()
        {
            if (!PlayerGuard.HasTagger || !PlayerGuard.HasLocalRig) return;
            if (rightGrab)
            {
                VRRig.LocalRig.enabled = false;

                VRRig.LocalRig.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
            }
            else
            {
                VRRig.LocalRig.enabled = true;
            }
        }

        private static bool ghostMonke;
        private static bool lastHit;

        public static void Ghost()
        {
            if (!PlayerGuard.HasLocalRig) return;
            bool hit = rightPrimary || Mouse.current.leftButton.isPressed;

            VRRig.LocalRig.enabled = !ghostMonke;

            if (hit && !lastHit)
                ghostMonke = !ghostMonke;

            lastHit = hit;
        }

        private static bool wasDisabledAlready;
        private static bool invisMonke;
        private static bool lastHit2;

        public static void Invisible()
        {
            if (!PlayerGuard.HasTagger || !PlayerGuard.HasLocalRig) return;
            bool hit = rightSecondary || Mouse.current.rightButton.isPressed;

            if (invisMonke)
            {
                VRRig.LocalRig.enabled = false;
                VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position - Vector3.up * 99999f;
            }

            if (hit && !lastHit2)
            {
                invisMonke = !invisMonke;

                if (invisMonke)
                    wasDisabledAlready = VRRig.LocalRig.enabled;
                else
                    VRRig.LocalRig.enabled = wasDisabledAlready;
            }

            lastHit2 = hit;
        }

        public static GameObject gsphereR;
        public static GameObject gsphereL;

        public static void GhostView()
        {
            if (!ghostMonke && !invisMonke)
            {
                if (gsphereL != null)
                {
                    UnityEngine.Object.Destroy(gsphereL);
                    gsphereL = null;
                }

                if (gsphereR != null)
                {
                    UnityEngine.Object.Destroy(gsphereR);
                    gsphereR = null;
                }

                return;
            }

            if (gsphereL == null)
            {
                gsphereL = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                gsphereL.transform.localScale = Vector3.one * 0.111f;
                gsphereL.GetComponent<Renderer>().material.color = Color.rebeccaPurple;
                gsphereL.GetComponent<Collider>().enabled = false;
            }

            if (gsphereR == null)
            {
                gsphereR = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                gsphereR.transform.localScale = Vector3.one * 0.111f;
                gsphereR.GetComponent<Renderer>().material.color = Color.rebeccaPurple;
                gsphereR.GetComponent<Collider>().enabled = false;
            }

            gsphereL.transform.position =
                TrueLeftHand().position;

            gsphereR.transform.position =
                TrueRightHand().position;
        }

        // ---------------------------------------------------------------------------------------
        // Baseline of the local rig's tracking offsets.
        //
        // VRMap.MapMine places each rig part at (tracked device + trackingPositionOffset), so these
        // offsets are what keep the head mesh in front of / behind your eyes. They are captured from
        // the real rig the first time anything needs them (before any mod has modified them), and
        // every "fix"/"disable" restores THESE values instead of Vector3.zero. Disable hooks also
        // run at startup for every saved-off toggle, so they must never assume Enable ran first.
        // ---------------------------------------------------------------------------------------
        private static VRRig baselineRig;
        private static Vector3 baseHeadRotation;
        private static Vector3 baseHeadScale = Vector3.one;

        private static bool TryGetRigBaseline(out VRRig rig)
        {
            rig = null;

            if (!PlayerGuard.HasRigParts)
                return false;

            rig = VRRig.LocalRig;

            if (baselineRig != rig)
            {
                baselineRig      = rig;
                baseHeadRotation = rig.head.trackingRotationOffset;
                baseHeadScale    = rig.head.rigTarget.localScale;
                offsetH          = rig.head.trackingPositionOffset;
                offsetLH         = rig.leftHand.trackingPositionOffset;
                offsetRH         = rig.rightHand.trackingPositionOffset;
            }

            return true;
        }

        private static readonly float headSpinSpeed = 10f;
        public static void SpinHead(string axis)
        {
            if (!TryGetRigBaseline(out VRRig rig))
                return;

            if (rig.enabled)
            {
                switch (axis.ToLower())
                {
                    case "x":
                        rig.head.trackingRotationOffset.x += headSpinSpeed;
                        break;
                    case "y":
                        rig.head.trackingRotationOffset.y += headSpinSpeed;
                        break;
                    case "z":
                        rig.head.trackingRotationOffset.z += headSpinSpeed;
                        break;
                    default:
                        return;
                }
            }
            else
            {
                Transform target = rig.head.rigTarget.transform;

                switch (axis.ToLower())
                {
                    case "x":
                        target.rotation = Quaternion.Euler(target.rotation.eulerAngles + new Vector3(headSpinSpeed, 0f, 0f));
                        break;
                    case "y":
                        target.rotation = Quaternion.Euler(target.rotation.eulerAngles + new Vector3(0f, headSpinSpeed, 0f));
                        break;
                    case "z":
                        target.rotation = Quaternion.Euler(target.rotation.eulerAngles + new Vector3(0f, 0f, headSpinSpeed));
                        break;
                    default:
                        return;
                }
            }
        }

        public static void SpazHead(string axis)
        {
            if (!TryGetRigBaseline(out VRRig rig))
                return;

            int offset = UnityEngine.Random.Range(0, 360);
            switch (axis.ToLower())
            {
                case "x":
                    rig.head.trackingRotationOffset.x = offset;
                    break;
                case "y":
                    rig.head.trackingRotationOffset.y = offset;
                    break;
                case "z":
                    rig.head.trackingRotationOffset.z = offset;
                    break;
                default:
                    return;
            }
        }
        public static void SpazHeadXYZ()
        {
            if (!TryGetRigBaseline(out VRRig rig))
                return;

            if (rig.enabled)
            {
                rig.head.trackingRotationOffset.x = UnityEngine.Random.Range(0f, 360f);
                rig.head.trackingRotationOffset.y = UnityEngine.Random.Range(0f, 360f);
                rig.head.trackingRotationOffset.z = UnityEngine.Random.Range(0f, 360f);
            }
            else
                rig.head.rigTarget.transform.rotation = RandomQuaternion();
        }

        public static void FixHead()
        {
            // Restores the head to how the game set it up (not to zero), so this is safe to run at
            // startup for every saved-off head toggle.
            if (!TryGetRigBaseline(out VRRig rig))
                return;

            rig.head.trackingRotationOffset = baseHeadRotation;
            rig.head.trackingPositionOffset = offsetH;
            rig.head.rigTarget.transform.localScale = baseHeadScale;
        }

        public static void UpsideDownHead()
        {
            if (!TryGetRigBaseline(out VRRig rig))
                return;

            rig.head.trackingRotationOffset.z = 180f;
        }

        public static void BrokenNeck()
        {
            if (!TryGetRigBaseline(out VRRig rig))
                return;

            rig.head.trackingRotationOffset.z = 90f;
        }

        public static void BackwardsHead()
        {
            if (!TryGetRigBaseline(out VRRig rig))
                return;

            rig.head.trackingRotationOffset.y = 180f;
        }

        public static void SidewaysHead()
        {
            if (!TryGetRigBaseline(out VRRig rig))
                return;

            rig.head.trackingRotationOffset.y = 90f;
        }

        public static float lastBangTime;
        public static void HeadBang()
        {
            if (!TryGetRigBaseline(out VRRig rig))
                return;

            if (Time.time > lastBangTime)
            {
                rig.head.trackingRotationOffset.x = 50f;
                lastBangTime = Time.time + 60f / 159f;
            }
            else
                rig.head.trackingRotationOffset.x = Mathf.Lerp(rig.head.trackingRotationOffset.x, 0f, 0.1f);
        }

        public static Vector3 offsetLH = Vector3.zero;
        public static Vector3 offsetRH = Vector3.zero;
        public static Vector3 offsetH = Vector3.zero;
        public static void EnableSpazRig()
        {
            // The baseline is captured once per rig, so enabling this twice can no longer
            // re-capture already-spazzed offsets as the "original".
            if (!TryGetRigBaseline(out _))
                return;

            ghostException = true;
        }

        public static void SpazRig()
        {
            if (!TryGetRigBaseline(out VRRig rig))
                return;

            if (rightPrimary)
            {
                float spazAmount = 0.1f;
                ghostException = true;
                rig.leftHand.trackingPositionOffset = offsetLH + RandomVector3(spazAmount);
                rig.rightHand.trackingPositionOffset = offsetRH + RandomVector3(spazAmount);
                rig.head.trackingPositionOffset = offsetH + RandomVector3(spazAmount);
            }
            else
            {
                ghostException = false;
                rig.leftHand.trackingPositionOffset = offsetLH;
                rig.rightHand.trackingPositionOffset = offsetRH;
                rig.head.trackingPositionOffset = offsetH;
            }
        }

        public static void DisableSpazRig()
        {
            ghostException = false;

            // Runs at startup for a saved-off toggle: if there is no rig yet (or nothing was ever
            // captured) there is nothing to restore, and we must NOT write zeros over the real offsets.
            if (!TryGetRigBaseline(out VRRig rig))
                return;

            rig.leftHand.trackingPositionOffset = offsetLH;
            rig.rightHand.trackingPositionOffset = offsetRH;
            rig.head.trackingPositionOffset = offsetH;
        }

        public static void SpazHands()
        {
            if (!PlayerGuard.HasTagger || !PlayerGuard.HasLocalRig) return;
            if (rightPrimary)
            {
                VRRig.LocalRig.enabled = false;

                VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
                VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;

                VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;

                VRRig.LocalRig.leftHand.rigTarget.transform.rotation = RandomQuaternion();
                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = RandomQuaternion();

                VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.leftHandTransform.position + VRRig.LocalRig.leftHand.rigTarget.transform.forward * 3f;
                VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.rightHandTransform.position + VRRig.LocalRig.rightHand.rigTarget.transform.forward * 3f;
            }
            else
                VRRig.LocalRig.enabled = true;
        }

        public static void SpazRealHands()
        {
            if (!PlayerGuard.HasPlayer || !PlayerGuard.HasTagger || !PlayerGuard.HasLocalRig) return;
            if (rightPrimary)
            {
                GTPlayer.Instance.GetControllerTransform(true).rotation = RandomQuaternion();
                GTPlayer.Instance.GetControllerTransform(true).position = GorillaTagger.Instance.leftHandTransform.position + GTPlayer.Instance.GetControllerTransform(true).forward * 3f;

                GTPlayer.Instance.GetControllerTransform(false).rotation = RandomQuaternion();
                GTPlayer.Instance.GetControllerTransform(false).position = GorillaTagger.Instance.rightHandTransform.position + GTPlayer.Instance.GetControllerTransform(false).forward * 3f;
            }
            else
                VRRig.LocalRig.enabled = true;
        }

        public static void FixRigHandRotation()
        {
            if (!PlayerGuard.HasRigParts)
                return;

            VRRig.LocalRig.leftHand.rigTarget.transform.rotation *= Quaternion.Euler(VRRig.LocalRig.leftHand.trackingRotationOffset);
            VRRig.LocalRig.rightHand.rigTarget.transform.rotation *= Quaternion.Euler(VRRig.LocalRig.rightHand.trackingRotationOffset);
        }

        public static void AutoTPose()
        {
            if (!PlayerGuard.HasTagger || !PlayerGuard.HasLocalRig) return;
            if (rightPrimary)
            {
                VRRig.LocalRig.enabled = false;

                VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
                VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;

                VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;

                VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
                VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;

                VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                FixRigHandRotation();
            }
            else
                VRRig.LocalRig.enabled = true;
        }

        public static void RigGun()
        {
            if (!PlayerGuard.HasLocalRig) return;
            if (GetGunInput(false))
            {
                var GunData = RenderGun();
                GameObject NewPointer = GunData.NewPointer;

                if (GetGunInput(true))
                {
                    VRRig.LocalRig.enabled = false;
                    VRRig.LocalRig.transform.position = NewPointer.transform.position + new Vector3(0, 1, 0);
                }
                else
                    VRRig.LocalRig.enabled = true;
            }
        }

        public static void Helicopter()
        {
            if (!PlayerGuard.HasLocalRig) return;
            if (rightPrimary)
            {
                VRRig.LocalRig.enabled = false;

                VRRig.LocalRig.transform.position += new Vector3(0f, 0.05f, 0f);
                VRRig.LocalRig.transform.rotation = Quaternion.Euler(VRRig.LocalRig.transform.rotation.eulerAngles + new Vector3(0f, 10f, 0f));

                VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
                VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;

                VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                FixRigHandRotation();
            }
            else
                VRRig.LocalRig.enabled = true;
        }

        public static void Fan()
        {
            if (!PlayerGuard.HasTagger || !PlayerGuard.HasLocalRig) return;
            if (rightPrimary)
            {
                VRRig.LocalRig.enabled = false;

                VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
                VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;

                VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + (VRRig.LocalRig.transform.up * (Mathf.Cos(Time.time * 15f) * 2f) + VRRig.LocalRig.transform.right * (Mathf.Sin(Time.time * 15f) * 2f));
                VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position - (VRRig.LocalRig.transform.up * (Mathf.Cos(Time.time * 15f) * 2f) + VRRig.LocalRig.transform.right * (Mathf.Sin(Time.time * 15f) * 2f));

                VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                FixRigHandRotation();
            }
            else
                VRRig.LocalRig.enabled = true;
        }

        public static void MinecraftAnimations()
        {
            if (!PlayerGuard.HasTagger || !PlayerGuard.HasLocalRig) return;
            VRRig.LocalRig.enabled = false;

            VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
            VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;

            VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;

            VRRig.LocalRig.leftHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
            VRRig.LocalRig.rightHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;

            if (rightPrimary)
            {
                VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * -0.25f + GorillaTagger.Instance.bodyCollider.transform.up * -1f + GorillaTagger.Instance.bodyCollider.transform.forward * Mathf.Sin(Time.frameCount / 10f);
                VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.25f + GorillaTagger.Instance.bodyCollider.transform.up * -1f + -(GorillaTagger.Instance.bodyCollider.transform.forward * Mathf.Sin(Time.frameCount / 10f));
            }
            else
            {
                VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * -0.25f + GorillaTagger.Instance.bodyCollider.transform.up * -1f;
                VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.25f + GorillaTagger.Instance.bodyCollider.transform.up * -1f;
            }

            if (rightSecondary)
            {
                VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.25f + Vector3.Lerp(GorillaTagger.Instance.rightHandTransform.forward, -GorillaTagger.Instance.rightHandTransform.up, 0.5f) * 2f;
                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
            }

            FixRigHandRotation();
        }
    }
}
