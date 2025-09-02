using TMPro;
using UnityEngine;

namespace Tools.Admin.UI
{
    public class AdminButton : MonoBehaviour
    {
        private string _id;
        [SerializeField]
        private TextMeshProUGUI _buttonText;
     
        public void Initialize(string id)
        {
            _id = id;
            _buttonText.text = id;
        }

        public void GenerateObject()
        {
            if (AdminCommands.Instance != null && !string.IsNullOrEmpty(_id))
            {
                AdminCommands.Instance.GenerateObject(_id, transform.position);
            }
        }
    }
}