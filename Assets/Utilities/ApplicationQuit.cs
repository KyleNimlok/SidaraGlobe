using UnityEngine;

namespace Template
{
    public class ApplicationQuit : MonoBehaviour
    {
        [SerializeField] private KeyCode[] keycodes;

        private bool triggered;
        
        private void Update()
        {
            if (triggered)
                return;
            
            var keysPressed = true;
            foreach (var keycode in keycodes)
            {
                if (Input.GetKey(keycode))
                    continue;

                keysPressed = false;
            }

            if (!keysPressed) return;
#if !UNITY_EDITOR
                triggered = true;
                Application.Quit();
#else
            triggered = true;
            Debug.Log($"Quit Application");
#endif
        }
    }
}

