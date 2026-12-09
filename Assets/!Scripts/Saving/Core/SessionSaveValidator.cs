/// <summary>
/// Проверяет только то, без чего загрузка будет неверной:
/// версию, сцену, число и состав слотов, пригодность положения и поворота.
/// Остальные данные считаются корректными, если прошли десериализацию.
/// </summary>
public static class SessionSaveValidator
{
    private const int MaxPlayers = 2;

    public static bool TryValidate(SessionSaveData data, out string error)
    {
        if (data == null)
            return Fail("данные отсутствуют", out error);

        if (data.saveVersion != SessionSaveData.CurrentVersion)
            return Fail($"неподдерживаемая версия {data.saveVersion}", out error);

        if (string.IsNullOrEmpty(data.scenePath))
            return Fail("не указана сцена", out error);

        if (data.players == null || data.players.Count < 1 || data.players.Count > MaxPlayers)
            return Fail("неверное число игроков", out error);

        var hasHost = false;
        var hasGuest = false;

        foreach (var player in data.players)
        {
            if (player == null)
                return Fail("обнаружена пустая запись игрока", out error);

            switch (player.playerId)
            {
                case PlayerSlotIds.Host when !hasHost:
                    hasHost = true;
                    break;

                case PlayerSlotIds.Guest when !hasGuest:
                    hasGuest = true;
                    break;

                default:
                    return Fail($"неизвестный или повторный слот '{player.playerId}'", out error);
            }

            if (!IsRestorable(player))
                return Fail($"некорректное положение слота '{player.playerId}'", out error);
        }

        if (!hasHost)
            return Fail("отсутствует слот Host", out error);

        error = null;
        return true;
    }

    // Нулевой кватернион нельзя нормализовать, а NaN или бесконечность испортят позицию.
    // Для sqrMagnitude достаточно одной проверки: NaN в любой координате даёт NaN.
    private static bool IsRestorable(PlayerSaveData player)
    {
        var rotationSqr = player.rotation.x * player.rotation.x
                + player.rotation.y * player.rotation.y
                + player.rotation.z * player.rotation.z
                + player.rotation.w * player.rotation.w;

        return float.IsFinite(player.position.sqrMagnitude)
            && float.IsFinite(rotationSqr)
            && rotationSqr > 0f;
    }

    private static bool Fail(string reason, out string error)
    {
        error = reason;
        return false;
    }
}
