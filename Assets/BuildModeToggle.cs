using UnityEngine;
using UnityEngine.XR;
using UnityEngine.UI;

public class BuildModeToggle : MonoBehaviour
{
    public XRNode inputSource; // Set this to the controller you want to use for input
    public float holdTime = 1.0f; // Time to hold the button to activate build mode
    private float holdStartTime;
    private bool isHoldingButton = false;
    private bool buildMode = false;
    public GameObject buildMenu;

    public Image snowBar;

    public void UpdateSnowBar(float MaxSnow, float CurrSnow)
    {
        snowBar.fillAmount = CurrSnow / MaxSnow;
    }

    private void Update()
    {
        // Get the input from the controller (e.g., trigger or grip button)
        bool buttonPressed = GetControllerInput();

        if (buttonPressed && !isHoldingButton)
        {
            // Start holding the button
            holdStartTime = Time.time;
            isHoldingButton = true;
        }
        else if (!buttonPressed && isHoldingButton)
        {
            // Reset if button is released
            isHoldingButton = false;
        }

        // If the button has been held long enough, switch to build mode
        if (isHoldingButton && Time.time - holdStartTime >= holdTime)
        {
            if(!buildMode)
            {
                holdStartTime = Time.time;
                buildMode = true;
                EnterBuildMode();
            }
            else
            {
                holdStartTime = Time.time;
                buildMode = false;
                ExitBuildMode();
            }
        }
    }

    private bool GetControllerInput()
    {
        // Example: Get the value of the grip button or trigger on the selected XRNode (controller)
        InputDevice device = InputDevices.GetDeviceAtXRNode(inputSource);
        bool inputValue;
        device.TryGetFeatureValue(CommonUsages.primaryButton, out inputValue); // Replace with the button you're using
        return inputValue;
    }

    private void EnterBuildMode()
    {
        buildMenu.SetActive(true);
        // Logic to switch to build mode
        Debug.Log("Entering Build Mode!");
        // Activate build UI or change camera mode, etc.
    }

    private void ExitBuildMode()
    {
        buildMenu.SetActive(false);
        // Logic to switch to build mode
        Debug.Log("Exiting Build Mode!");
        // Activate build UI or change camera mode, etc.
    }

    public bool GetBuildMode()
    {
        return buildMode;
    }
}
