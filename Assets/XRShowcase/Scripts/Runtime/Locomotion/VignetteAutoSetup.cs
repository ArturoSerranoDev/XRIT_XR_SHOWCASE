using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Comfort;

namespace XRShowcase
{
    /// <summary>
    /// Registers every locomotion provider in the rig with the Tunneling Vignette Controller so the
    /// comfort vignette fades in whenever any of them moves the player.
    /// </summary>
    [RequireComponent(typeof(TunnelingVignetteController))]
    public class VignetteAutoSetup : MonoBehaviour
    {
        void Start() => RegisterAll(GetComponent<TunnelingVignetteController>());

        public static void RegisterAll(TunnelingVignetteController controller)
        {
            if (controller == null)
                return;
            foreach (var provider in FindObjectsByType<LocomotionProvider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var exists = false;
                foreach (var p in controller.locomotionVignetteProviders)
                {
                    if (p.locomotionProvider == provider)
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                    controller.locomotionVignetteProviders.Add(new LocomotionVignetteProvider { locomotionProvider = provider, enabled = true });
            }
        }
    }
}
