using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

namespace Zijian
{
    public sealed class FarmEditorSimulator : MonoBehaviour
    {
        [SerializeField] GameObject simulatorPrefab;

        IEnumerator Start()
        {
#if UNITY_EDITOR
            // XR initializes before scene startup. Allow the display one frame to start.
            yield return null;
            var displays = new List<XRDisplaySubsystem>();
            SubsystemManager.GetSubsystems(displays);
            if (displays.Exists(display => display.running)) yield break;
            // Respect a simulator supplied by project settings or another scene.
#pragma warning disable CS0618 // Recognize the legacy simulator if a teammate enables it.
            if (FindAnyObjectByType<XRInteractionSimulator>() != null ||
                FindAnyObjectByType<XRDeviceSimulator>() != null) yield break;
#pragma warning restore CS0618
            // MP1's Interaction Simulator starts the head at local zero. With no
            // XR runtime to negotiate Floor mode, apply the rig's standing height.
            var origin = FindAnyObjectByType<XROrigin>();
            if (origin != null)
            {
                var offset = origin.CameraFloorOffsetObject.transform;
                var position = offset.localPosition;
                position.y = origin.CameraYOffset;
                offset.localPosition = position;
            }
            if (simulatorPrefab != null) Instantiate(simulatorPrefab, transform);
#endif
            yield break;
        }
    }
}
