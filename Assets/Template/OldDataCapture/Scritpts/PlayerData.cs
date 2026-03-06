using System.Collections.Generic;

namespace Template.OldDataCapture
{
    public class PlayerData
    {
        public int ID; // This unique ID
        public string UserID; // Unique Player ID provided by website
        public string CardID; // RFID Card ID (if scanned)
        public string FirstName;
        public string LastName;
        public List<string> additionalData = new List<string>(); // Any other player data
        public float Score;

        public void AddAdditionalData(string data)
        {
            if (string.IsNullOrEmpty(data))
                return;
            
            additionalData.Add(data);
        }
    }
}