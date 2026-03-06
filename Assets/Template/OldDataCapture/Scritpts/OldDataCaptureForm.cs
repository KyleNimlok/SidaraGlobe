using System;
using System.Collections.Generic;
using System.Linq;
using Nimlok.DataCapture.Input;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

namespace Template.OldDataCapture
{
    public class OldDataCaptureForm : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI errorText;
        [SerializeField] List<DataInput> inputs = new();

        public UnityEvent onInvalidField;
        public UnityEvent<PlayerData> onPlayerCreated;

        private void Start()
        {
            if (inputs.Count > 0)
            {
                Debug.LogWarning("Manual mode selected for input fields. Please ensure you have assigned <b>ALL</b> fields that are required for the Data Capture Form.");
            }
            else
            {
                inputs = GetComponentsInChildren<DataInput>(true).ToList();
            }
        }

        public async void ValidateFields()
        {
            try
            {
                bool validated = true;
                foreach(DataInput input in inputs)
                {
                    if(!input.Validate()) { validated = false; }
                }

                if (!validated)
                {
                    onInvalidField?.Invoke();
                    return;
                }
                
                var player = CreatePlayer(inputs);
                if (player == null)
                    return;
                
                var result = await DataCaptureManager.instance.SendUserData(player, inputs);

                if (result == UnityWebRequest.Result.Success)
                {
                    onPlayerCreated?.Invoke(DataCaptureManager.instance.GetCurrentPlayer);
                    foreach (DataInput input in inputs)
                    {
                        input.Clear();
                    }

                    return;
                }
               
                ErrorLookUp(result);
                
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }

        private PlayerData CreatePlayer(List<DataInput> inputs)
        {
            var playerData = new PlayerData();
            var fields = playerData.GetType().GetFields();
            foreach (var field in fields)
            {
                var input = inputs.Find(x => string.CompareOrdinal(field.Name, x.FieldName()) == 0);
                if (input == null)
                    continue;
                
                playerData.GetType().GetField(field.Name).SetValue(playerData, input.GetValue());
            }

            return string.IsNullOrEmpty(playerData.FirstName) ? null : playerData;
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

