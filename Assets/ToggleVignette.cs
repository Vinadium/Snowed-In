using UnityEngine;
using UnityEngine.XR;
using System.Collections.Generic;

public class ToggleVignette : MonoBehaviour
{
    public GameObject tunnelingVignette;

    private bool vignetteActive = true;
    private InputDevice rightController;
    private bool wasButtonPressed = false;

    private void Start()
    {
        List<InputDevice> devices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(XRNode.RightHand, devices);
        if (devices.Count > 0)
        {
            rightController = devices[0];
        }
    }

    private void Update()
    {
        if (!rightController.isValid)
        {
            List<InputDevice> devices = new List<InputDevice>();
            InputDevices.GetDevicesAtXRNode(XRNode.RightHand, devices);
            if (devices.Count > 0)
            {
                rightController = devices[0];
            }
        }

        if (rightController.isValid && rightController.TryGetFeatureValue(CommonUsages.primaryButton, out bool aButtonPressed))
        {
            if (aButtonPressed && !wasButtonPressed)
            {
                ToggleVignetteEffect();
            }
            wasButtonPressed = aButtonPressed;
        }
    }

    private void ToggleVignetteEffect()
    {
        vignetteActive = !vignetteActive;
        tunnelingVignette.SetActive(vignetteActive);
        Debug.Log("Tunneling Vignette Toggled: " + vignetteActive);
    }
}
