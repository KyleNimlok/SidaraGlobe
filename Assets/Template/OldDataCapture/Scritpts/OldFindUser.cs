using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

namespace Template.OldDataCapture
{
    public class OldFindUser: MonoBehaviour
    {
        [SerializeField] private TMP_InputField inputText;
        [SerializeField] private TextMeshProUGUI errorText;

        public UnityEvent onUserFound;
        
        public async void FindUser()
        {
            var pin = inputText.text;
            var result = await DataCaptureManager.instance.GetPlayerFromPinCode(pin);
            if (result == UnityWebRequest.Result.Success)
            {
                onUserFound.Invoke();
                return;
            }
            
            ErrorLookUp(result);
        }
        
        private void ErrorLookUp(UnityWebRequest.Result result)
        {
            switch (result)
            {
                case UnityWebRequest.Result.InProgress:
                case UnityWebRequest.Result.Success:
                    break;
                case UnityWebRequest.Result.ConnectionError:
                    errorText.text = "Connection Error: Please wait a minute and try again.";
                    break;
                case UnityWebRequest.Result.ProtocolError:
                case UnityWebRequest.Result.DataProcessingError:
                    errorText.text = "Please Contact technical support.";
                    break;
            }
        }
    }
    
    
}