using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class LGameContinue : MonoBehaviour
{
    public InputActionReference loadSceneAction; 
    public string gameplaySceneName = "SnowballFightLevel1"; 

    private void OnEnable()
    {
        if (loadSceneAction != null)
        {
            loadSceneAction.action.performed += OnAButtonPressed;
            loadSceneAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (loadSceneAction != null)
        {
            loadSceneAction.action.performed -= OnAButtonPressed;
            loadSceneAction.action.Disable();
        }
    }

    private void OnAButtonPressed(InputAction.CallbackContext context)
    {
        SceneManager.LoadScene(gameplaySceneName);
    }
}
