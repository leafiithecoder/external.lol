using UnityEngine;
using static externallol.Menu.Main;

namespace externallol.Classes
{
    public class SearchKeyButton : MonoBehaviour
    {
        private static float buttonCooldown;

        public string value;

        public void OnTriggerEnter(Collider collider)
        {
            if (!IsSearching ||
                Time.time <= buttonCooldown)
                return;

            if (!TryGetReferenceHand(
                        collider,
                        out bool pressingRightHand))
                return;

            buttonCooldown =
                    Time.time +
                    0.12f;

            if (GorillaTagger.Instance != null)
                GorillaTagger.Instance.StartVibration(
                        pressingRightHand,
                        GorillaTagger.Instance.tagHapticStrength / 2f,
                        GorillaTagger.Instance.tagHapticDuration / 2f);

            if (PlayerGuard.HasLocalRig)
                VRRig.LocalRig.PlayHandTapLocal(
                        8,
                        pressingRightHand,
                        0.4f);

            HandleSearchKey(value);
        }
    }
}