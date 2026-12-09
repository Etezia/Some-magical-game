
using TMPro;
using UnityEngine;

public sealed class NameDriver : MonoBehaviour
{
    [SerializeField] private NameData nameData;
    [SerializeField] private TMP_Text nameText;

    private void OnEnable()
    {
        if (nameData == null || nameText == null)
            return;

        nameData.Name.StringChanged += UpdateName;
    }

    private void OnDisable()
    {
        if (nameData == null)
            return;

        nameData.Name.StringChanged -= UpdateName;
    }

    private void UpdateName(string localizedName)
    {
        nameText.text = localizedName;
    }
}
