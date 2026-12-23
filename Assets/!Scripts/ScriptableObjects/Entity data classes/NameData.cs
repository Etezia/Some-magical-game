
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Serialization;

[CreateAssetMenu(
    fileName = "NameData",
    menuName = "Game/Name Data")]
public sealed class NameData : ScriptableObject
{
    [FormerlySerializedAs("name")]
    [SerializeField] private LocalizedString localizedName;

    public LocalizedString Name => localizedName;
}
