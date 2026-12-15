using UnityEngine;
using static externallol.Menu.Main;

namespace externallol.Classes
{
    public class Button : MonoBehaviour
    {

        public static float      buttonCooldown;
        public        bool       incremental;
        public        bool       positive;
        public        ButtonInfo relatedButton;

        public void OnTriggerEnter(Collider collider)
        {
            if (Time.time     <= buttonCooldown ||
                menu          == null           ||
                relatedButton == null)
                return;

            if (!TryGetReferenceHand(
                        collider,
                        out bool pressingRightHand))
                return;

            buttonCooldown =
                    Time.time +
                    0.2f;

            // Haptics/sound are cosmetic: skip them if the player isn't ready, but still handle the click.
            if (GorillaTagger.Instance != null)
                GorillaTagger.Instance.StartVibration(
                        pressingRightHand,
                        GorillaTagger.Instance.tagHapticStrength / 2f,
                        GorillaTagger.Instance.tagHapticDuration / 2f);

            if (PlayerGuard.HasLocalRig)
                VRRig.LocalRig.PlayHandTapLocal(
                        114,
                        pressingRightHand,
                        0.4f);

            bool? incrementDirection =
                    incremental
                            ? positive
                            : (bool?)null;

            Toggle(
                    relatedButton,
                    incrementDirection);
        }
    }
}