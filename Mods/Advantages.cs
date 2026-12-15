using externallol.Classes;
using externallol.Extensions;
using externallol.Menu;
using externallol.Notifications;
using externallol.Patches.Internal;
using GorillaGameModes;
using GorillaLocomotion;
using Photon.Pun;
using Photon.Realtime;
using System.Linq;
using UnityEngine;
using static externallol.Menu.Main;
using static externallol.Utilities.GameModeUtilities;
using static externallol.Utilities.RigUtilities;

namespace externallol.Mods
{
    public class Advantages
    {
        public static bool instantTag = true;

        public static void TagSelf()
        {
            if (!PlayerGuard.HasLocalRig) return;
            static void TurnOff()
            {
                Buttons.GetIndex("Tag Self").SetEnabled(false);
                RecreateMenu();
            }
            if (PhotonNetwork.IsMasterClient)
            {
                AddInfected(PhotonNetwork.LocalPlayer);
                NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> You have been tagged.");
                TurnOff();
            }
            else
            {
                if (InfectedList().Contains(PhotonNetwork.LocalPlayer))
                {
                    NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> You have been tagged.");
                    VRRig.LocalRig.enabled = true;
                    TurnOff();

                    if (instantTag)
                        SerializePatch.OverrideSerialization = null;
                }
                else
                {
                    VRRig rig = VRRigExtensions.ActiveRigs
                        .Where(r => !r.IsLocal() && r.IsTagged())
                        .OrderBy(r => r.Distance(VRRig.LocalRig)
                                    + r.LatestVelocity().magnitude)
                        .FirstOrDefault();

                    if (instantTag)
                    {
                        SerializePatch.OverrideSerialization = () =>
                        {
                            // No local rig: let the game serialize normally.
                            if (!PlayerGuard.HasLocalRig || VRRig.LocalRig.IsTagged())
                                return true;

                            MassSerialize(true, new[] { VRRig.LocalRig.GetPhotonView() });

                            Vector3 positionArchive = VRRig.LocalRig.transform.position;
                            VRRig.LocalRig.transform.position = rig.rightHandTransform.transform.position;
                            SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions { TargetActors = new[] { PhotonNetwork.MasterClient.ActorNumber, rig.GetPlayer().ActorNumber } });

                            RPCProtection();
                            VRRig.LocalRig.transform.position = positionArchive;

                            return false;
                        };
                    }
                    else
                    {
                        if (!rig.IsTagged()) return;
                        VRRig.LocalRig.enabled = false;
                        if (rig != null) VRRig.LocalRig.transform.position = rig.rightHandTransform.position;

                        if (!Buttons.GetIndex("Obnoxious Tag").enabled) return;
                        Quaternion rotation = Quaternion.Euler(new Vector3(0, Random.Range(0, 360), 0));
                        VRRig.LocalRig.transform.rotation = rotation;

                        VRRig.LocalRig.head.rigTarget.transform.rotation = RandomQuaternion();
                        VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + RandomVector3();
                        VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + RandomVector3();

                        VRRig.LocalRig.leftHand.rigTarget.transform.rotation = RandomQuaternion();
                        VRRig.LocalRig.rightHand.rigTarget.transform.rotation = RandomQuaternion();
                    }
                }
            }
        }
        public static void InstantTagPlayer(NetPlayer Target)
        {
            if (!PlayerGuard.HasLocalRig) return;
            if (!VRRig.LocalRig.IsTagged() || Target.VRRig().IsTagged())
                return;

            Vector3 archiveRigPosition = VRRig.LocalRig.transform.position;
            VRRig.LocalRig.transform.position = GetVRRigFromPlayer(Target).transform.position;

            SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions { TargetActors = new[] { PhotonNetwork.MasterClient.ActorNumber } });
            GameMode.ReportTag(Target);

            VRRig.LocalRig.transform.position = archiveRigPosition;

            RPCProtection();
        }

        private static float tagGunDelay;
        public static void InstantTagGun()
        {
            if (GetGunInput(false))
            {
                var GunData = RenderGun();
                RaycastHit Ray = GunData.Ray;

                if (GetGunInput(true) && Time.time > tagGunDelay)
                {
                    try
                    {
                        VRRig gunTarget = Ray.collider.GetComponentInParent<VRRig>();
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            tagGunDelay = Time.time + 0.2f;
                            InstantTagPlayer(NetPlayerToPlayer(GetPlayerFromVRRig(gunTarget)));
                        }
                    }
                    catch { }
                }
            }
        }

        public static void TagGun()
        {
            if (!PlayerGuard.HasLocalRig) return;
            if (!NetworkSystem.Instance.InRoom) return;
            if (instantTag)
            {
                InstantTagGun();
                return;
            }

            if (GetGunInput(false))
            {
                var GunData = RenderGun();
                RaycastHit Ray = GunData.Ray;

                if (gunLocked && lockTarget != null)
                {
                    if (!lockTarget.IsTagged())
                    {
                        VRRig.LocalRig.enabled = false;

                        if (!Buttons.GetIndex("Obnoxious Tag").enabled)
                            VRRig.LocalRig.transform.position = lockTarget.transform.position - new Vector3(0f, 3f, 0f);
                        else
                        {
                            Vector3 position = lockTarget.transform.position + RandomVector3();

                            VRRig.LocalRig.transform.position = position;

                            VRRig.LocalRig.head.rigTarget.transform.rotation = RandomQuaternion();
                            VRRig.LocalRig.leftHand.rigTarget.transform.position = lockTarget.transform.position + RandomVector3();
                            VRRig.LocalRig.rightHand.rigTarget.transform.position = lockTarget.transform.position + RandomVector3();

                            VRRig.LocalRig.leftHand.rigTarget.transform.rotation = RandomQuaternion();
                            VRRig.LocalRig.rightHand.rigTarget.transform.rotation = RandomQuaternion();

                            VRRig.LocalRig.leftIndex.calcT = 0f;
                            VRRig.LocalRig.leftMiddle.calcT = 0f;
                            VRRig.LocalRig.leftThumb.calcT = 0f;

                            VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
                            VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
                            VRRig.LocalRig.leftThumb.LerpFinger(1f, false);

                            VRRig.LocalRig.rightIndex.calcT = 0f;
                            VRRig.LocalRig.rightMiddle.calcT = 0f;
                            VRRig.LocalRig.rightThumb.calcT = 0f;

                            VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
                            VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
                            VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
                        }

                        if (ValidateTag(lockTarget))
                            ReportTag(lockTarget);
                    }
                    else
                    {
                        gunLocked = false;
                        VRRig.LocalRig.enabled = true;
                    }
                }
                if (GetGunInput(true))
                {
                    VRRig gunTarget = Ray.collider.GetComponentInParent<VRRig>();
                    if (gunTarget && !gunTarget.IsLocal())
                    {
                        if (PhotonNetwork.IsMasterClient)
                        {
                            //AddInfected(GetPlayerFromVRRig(gunTarget)); <- detected :sads: rip old tag gun method for skidders
                            if (!VRRig.LocalRig.IsTagged()) return;
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                        else
                        {
                            if (!VRRig.LocalRig.IsTagged()) return;
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
            }
            else
            {
                if (gunLocked)
                {
                    gunLocked = false;
                    VRRig.LocalRig.enabled = true;
                }
            }
        }

        public static void UntagAll()
        {
            if (!NetworkSystem.Instance.IsMasterClient)
                NotificationManager.SendNotification($"{fail} You are not master client.");
            else
            {
                foreach (Photon.Realtime.Player v in PhotonNetwork.PlayerList)
                    RemoveInfected(v);
            }
        }
        public static int vbux;
        public static void DisableTags()
        {
            if (!NetworkSystem.Instance.IsMasterClient)
            {
                NotificationManager.SendNotification($"{fail} You are not master client.");
                return;
            }
            foreach (var v in NetworkSystem.Instance.AllNetPlayers)
                RemoveInfected(v);
        }

        public static bool ValidateTag(VRRig Rig) =>
            Vector3.Distance(ServerSyncPos, Rig.transform.position) < 6f;

        private static float reportTagDelay;
        public static void ReportTag(VRRig rig)
        {
            if (Time.time > reportTagDelay)
            {
                reportTagDelay = Time.time + 0.1f;
                GameMode.ReportTag(rig.GetPlayer());
            }
        }
        public static void TagAll()
        {
            if (!PlayerGuard.HasLocalRig) return;

            if (!NetworkSystem.Instance.InRoom) return;

            static void TurnOff()
            {
                Buttons.GetIndex("Tag All").enabled = false;
                RecreateMenu();
            }


            if (NetworkSystem.Instance.IsMasterClient)
            {
                foreach (var v in NetworkSystem.Instance.AllNetPlayers)
                    if (!v.VRRig().IsTagged())
                        AddInfected(v);

                TurnOff();
                NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Everyone is tagged!");
            }
            else
            {
                foreach (var v in NetworkSystem.Instance.AllNetPlayers)
                {
                    if (v.VRRig().IsTagged())
                        continue;
                    if (v.IsLocal)
                        continue;
                    if (!v.VRRig().IsTagged())
                        continue;
                    if (v.VRRig().Distance(VRRig.LocalRig) > 6f)
                        continue;
                    InstantTagPlayer(v);
                }
            }
        }

        public static void UntagGun()
        {
            if (!PlayerGuard.HasLocalRig) return;
            if (!GetGunInput(false))
            {
                if (gunLocked)
                {
                    gunLocked = false;
                    lockTarget = null;
                    VRRig.LocalRig.enabled = true;
                }

                return;
            }

            var GunData = RenderGun();
            RaycastHit Ray = GunData.Ray;

            if (gunLocked && lockTarget != null)
            {
                if (lockTarget.IsTagged())
                {
                    if (!PhotonNetwork.IsMasterClient)
                    {
                        NotificationManager.SendNotification($"{fail} You are not the master client.");
                        gunLocked = false;
                        lockTarget = null;
                        return;
                    }

                    RemoveInfected(RigManager.GetPlayerFromVRRig(lockTarget));

                    gunLocked = false;
                    lockTarget = null;
                }
                else
                {
                    gunLocked = false;
                    lockTarget = null;
                    VRRig.LocalRig.enabled = true;
                }

                return;
            }

            if (GetGunInput(true) && Ray.collider != null)
            {
                VRRig gunTarget = Ray.collider.GetComponentInParent<VRRig>();

                if (gunTarget && !gunTarget.IsLocal() && gunTarget.IsTagged())
                {
                    gunLocked = true;
                    lockTarget = gunTarget;
                }
            }
        }

        public static void FlickTagGun()
        {
            if (!PlayerGuard.HasPlayer || !PlayerGuard.HasTagger) return;
            if (!GetGunInput(false))
            {
                if (gunLocked)
                {
                    gunLocked = false;
                    lockTarget = null;
                }

                return;
            }

            var GunData = RenderGun();
            RaycastHit Ray = GunData.Ray;
            GameObject NewPointer = GunData.NewPointer;

            if (gunLocked && lockTarget != null)
            {
                Transform controller = GTPlayer.Instance.GetControllerTransform(false);

                Vector3 bodyPosition = GorillaTagger.Instance.bodyCollider.transform.position;
                Vector3 targetPosition = lockTarget.transform.position;

                Vector3 offset = targetPosition - bodyPosition;

                if (offset.sqrMagnitude > 16f)
                    targetPosition = bodyPosition + offset.normalized * 4f;

                controller.position = targetPosition;

                return;
            }

            if (GetGunInput(true) && Ray.collider != null)
            {
                VRRig gunTarget = Ray.collider.GetComponentInParent<VRRig>();

                if (gunTarget && !gunTarget.IsLocal())
                {
                    gunLocked = true;
                    lockTarget = gunTarget;
                }
            }
        }

        public static void TagAura()
        {
            if (!PlayerGuard.HasPlayer || !PlayerGuard.HasLocalRig) return;

            Color color = Color.red;
            foreach (var vrrig in VRRigExtensions.ActiveRigs.Where(vrrig => VRRig.LocalRig.IsTagged() && !vrrig.IsTagged() && !GTPlayer.Instance.disableMovement && vrrig.Distance(VRRig.LocalRig) < 1.667f))
            {
                color = Color.green;
                ReportTag(vrrig);
            }
        }

        public static void GripTagAura()
        {
            if (rightGrab)
                TagAura();
        }

        public static void TagAuraPlayer(VRRig giving)
        {
            if (!PlayerGuard.HasPlayer || !PlayerGuard.HasLocalRig) return;
            foreach (var vrrig in from vrrig in VRRigExtensions.ActiveRigs let distance = Vector3.Distance(vrrig.headMesh.transform.position, giving.transform.position) where giving.IsTagged() && !vrrig.IsTagged() && !GTPlayer.Instance.disableMovement && distance < 1.667f && !VRRig.LocalRig.IsLocal() && VRRig.LocalRig.IsTagged() select vrrig)
                InstantTagPlayer(GetPlayerFromVRRig(vrrig));
        }

        public static void TagAuraGun()
        {
            if (GetGunInput(false))
            {
                var GunData = RenderGun();
                RaycastHit Ray = GunData.Ray;

                if (gunLocked && lockTarget != null)
                    TagAuraPlayer(lockTarget);

                if (GetGunInput(true))
                {
                    VRRig gunTarget = Ray.collider.GetComponentInParent<VRRig>();
                    if (gunTarget && !gunTarget.IsLocal())
                    {
                        gunLocked = true;
                        lockTarget = gunTarget;
                    }
                }
            }
            else
            {
                if (gunLocked)
                    gunLocked = false;
            }
        }

        public static void TagAuraAll()
        {
            foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
                TagAuraPlayer(vrrig);
        }

        public static void TagReach()
        {
            if (!PlayerGuard.HasTagger || !PlayerGuard.HasLocalRig) return;
            if (!VRRig.LocalRig.IsTagged()) return;
            GorillaTagger.Instance.maxTagDistance = float.MaxValue;

            GorillaTagger.Instance.tagRadiusOverride = 0.7f;
            GorillaTagger.Instance.tagRadiusOverrideFrame = Time.frameCount + 16;
        }
    }
}
