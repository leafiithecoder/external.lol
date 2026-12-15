using System.Linq;
using HarmonyLib;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace externallol.Classes
{
    public abstract class RigManager
    {
        public static VRRig GetVRRigFromPlayer(Player p) =>
                GorillaGameManager.instance == null ? null : GorillaGameManager.instance.FindPlayerVRRig(p);

        public static VRRig GetRandomVRRig(bool includeSelf)
        {
            // Previously looped forever when the local rig was the only candidate.
            if (VRRigCache.m_activeRigs == null)
                return null;

            var candidates = VRRigCache.m_activeRigs
                    .Where(rig => rig != null && (includeSelf || rig != VRRig.LocalRig))
                    .ToList();

            return candidates.Count == 0 ? null : candidates[Random.Range(0, candidates.Count)];
        }

        public static VRRig GetClosestVRRig()
        {
            if (!PlayerGuard.HasTagger)
                return null;

            float num    = float.MaxValue;
            VRRig outRig = null;
            foreach (VRRig vrrig in VRRigCache.m_activeRigs.Where(vrrig => Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, vrrig.transform.position) < num))
            {
                num    = Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, vrrig.transform.position);
                outRig = vrrig;
            }

            return outRig;
        }

        public static PhotonView GetPhotonViewFromVRRig(VRRig p) =>
                (PhotonView)Traverse.Create(p).Field("photonView").GetValue();

        public static Player GetRandomPlayer(bool includeSelf) => includeSelf ? PhotonNetwork.PlayerList[Random.Range(0, PhotonNetwork.PlayerList.Length - 1)] : PhotonNetwork.PlayerListOthers[Random.Range(0, PhotonNetwork.PlayerListOthers.Length - 1)];

        public static Player GetPlayerFromVRRig(VRRig p) =>
                GetPhotonViewFromVRRig(p).Owner;

        public static Player GetPlayerFromID(string id) => PhotonNetwork.PlayerList.FirstOrDefault(target => target.UserId == id);

        public static Color GetPlayerColor(VRRig Player)
        {
            if (Player.bodyRenderer.cosmeticBodyType == GorillaBodyType.Skeleton)
                return Color.green;

            return Player.setMatIndex switch
                   {
                           1       => Color.red,
                           2 or 11 => new Color32(255, 128, 0, 255),
                           3 or 7  => Color.blue,
                           12      => Color.green,
                           var _   => Player.playerColor,
                   };
        }
    }
}