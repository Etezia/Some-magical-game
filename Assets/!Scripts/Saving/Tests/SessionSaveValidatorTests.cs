using NUnit.Framework;
using UnityEngine;

public sealed class SessionSaveValidatorTests
{
    [Test]
    public void AcceptsHostOnly()
    {
        Assert.IsTrue(SessionSaveValidator.TryValidate(Create(PlayerSlotIds.Host), out _));
    }

    [Test]
    public void AcceptsHostAndGuest()
    {
        Assert.IsTrue(SessionSaveValidator.TryValidate(
            Create(PlayerSlotIds.Host, PlayerSlotIds.Guest), out _));
    }

    [Test]
    public void RejectsMissingHost()
    {
        Assert.IsFalse(SessionSaveValidator.TryValidate(Create(PlayerSlotIds.Guest), out _));
    }

    [Test]
    public void RejectsDuplicateHost()
    {
        Assert.IsFalse(SessionSaveValidator.TryValidate(
            Create(PlayerSlotIds.Host, PlayerSlotIds.Host), out _));
    }

    [Test]
    public void RejectsUnknownSlot()
    {
        Assert.IsFalse(SessionSaveValidator.TryValidate(Create("steam_123"), out _));
    }

    [Test]
    public void RejectsZeroRotation()
    {
        var data = Create(PlayerSlotIds.Host);
        data.players[0].rotation = new Quaternion(0f, 0f, 0f, 0f);

        Assert.IsFalse(SessionSaveValidator.TryValidate(data, out _));
    }

    [Test]
    public void RejectsNaNPosition()
    {
        var data = Create(PlayerSlotIds.Host);
        data.players[0].position = new Vector3(float.NaN, 0f, 0f);

        Assert.IsFalse(SessionSaveValidator.TryValidate(data, out _));
    }

    [Test]
    public void RejectsUnknownVersion()
    {
        var data = Create(PlayerSlotIds.Host);
        data.saveVersion = 99;

        Assert.IsFalse(SessionSaveValidator.TryValidate(data, out _));
    }

    [Test]
    public void RejectsEmptyScenePath()
    {
        var data = Create(PlayerSlotIds.Host);
        data.scenePath = string.Empty;

        Assert.IsFalse(SessionSaveValidator.TryValidate(data, out _));
    }

    private static SessionSaveData Create(params string[] playerIds)
    {
        var data = new SessionSaveData { scenePath = "Assets/Scenes/SampleScene.unity" };

        foreach (var playerId in playerIds)
        {
            data.players.Add(new PlayerSaveData
            {
                playerId = playerId,
                position = Vector3.one,
                rotation = Quaternion.identity
            });
        }

        return data;
    }
}
