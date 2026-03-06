using Nimlok.DataCapture;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class SearchUserByCode : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;

    public UnityEvent OnIncorrectCode;
    
    private void OnDisable()
    {
        inputField.text = string.Empty;
    }

    public void SearchForUser()
    {
        int.TryParse(inputField.text, out int userCode);
        if (userCode > 10)
        {
            PlayerManager.instance.PlayerLookup("UniqueCode", userCode.ToString());
        }
        
        OnIncorrectCode.Invoke();
    }
}
