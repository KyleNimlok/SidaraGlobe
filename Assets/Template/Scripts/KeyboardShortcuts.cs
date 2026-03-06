using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class KeyboardShortcuts : MonoBehaviour
{
   [SerializeField] private List<KeyCode> keyCodes = new List<KeyCode>();

   public UnityEvent onShortCutPressed;
   
   private void Update()
   {
      var pressed = true;
      foreach (var keyCode in keyCodes)
      {
         if (Input.GetKey(keyCode))
            continue;
         pressed = false;
      }

      if (pressed)
      {
         onShortCutPressed?.Invoke();
      }
   }
}
