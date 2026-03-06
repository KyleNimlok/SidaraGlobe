using UnityEngine;

namespace Template
{
    public class OpenURL : MonoBehaviour
    {
        [SerializeField] private string URL;

        public void Open()
        {
            Application.OpenURL(URL);
        }
    }
}

