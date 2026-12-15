using HarmonyLib;
using externallol.Mods;
using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace externallol.Patches.Internal
{
	public class TorsoPatch
	{
		public static event Action VRRigLateUpdate;
		public static bool enabled;
		public static int mode = 0;

		public static void Postfix(VRRig __instance)
		{
			if (__instance != null && __instance.isLocal)
			{
				if (enabled)
				{
					Quaternion rotation = Quaternion.identity;
					switch (mode)
					{
						case 0:
							rotation = Quaternion.Euler(0f, Time.time * 180f % 360, 0f);
							break;
						case 1:
							rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
							break;
						case 2:
							if (!PlayerGuard.HasTagger)
								break;

							rotation = Quaternion.Euler(0f, GorillaTagger.Instance.headCollider.transform.rotation.eulerAngles.y + 180f, 0f);
							break;
					}

					__instance.transform.rotation = rotation;
					__instance.head.MapMine(__instance.scaleFactor, __instance.playerOffsetTransform);
					__instance.leftHand.MapMine(__instance.scaleFactor, __instance.playerOffsetTransform);
					__instance.rightHand.MapMine(__instance.scaleFactor, __instance.playerOffsetTransform);
				}

				VRRigLateUpdate?.Invoke();
			}
		}
	}
}