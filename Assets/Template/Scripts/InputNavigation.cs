using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TabNavigator : MonoBehaviour
{
    private EventSystem system;

    public UnityEvent onTabDeselected;
    
    private void Start()
    {
        system = EventSystem.current;
    }
   
    private void Update()
    {
        if (system.currentSelectedGameObject == null || !Input.GetKeyDown (KeyCode.Tab))
            return;

        var current = system.currentSelectedGameObject.GetComponent<Selectable>();
        if (current == null)
            return;

        var up = Input.GetKey (KeyCode.LeftShift) || Input.GetKey (KeyCode.RightShift);
        var next = up ? current.FindSelectableOnUp() : current.FindSelectableOnDown();

        if (next == null)
        {
            system.SetSelectedGameObject(null);
            onTabDeselected?.Invoke();
            return;
        }
        
        var inputfield = next.GetComponent<InputField>();
        if (inputfield != null) inputfield.OnPointerClick(new PointerEventData(system));
        
        system.SetSelectedGameObject(next.gameObject);
    }
}