using System;
using System.IO;
using System.Text;
using UnityEngine;

/// <summary>
/// Чтение и запись файла сохранения. Не знает о сети и игровых объектах.
/// Запись атомарная: данные сначала попадают во временный файл, потом заменяют основной.
/// Предыдущее сохранение остаётся в резервной копии.
/// </summary>
public static class SaveSystem
{
    private static string SavePath =>
        Path.Combine(Application.persistentDataPath, "Saves", "session_save.json");

    private static string BackupPath => SavePath + ".bak";
    private static string TempPath => SavePath + ".tmp";

    /// <summary>
    /// Бросает исключение при ошибке ввода-вывода. Вызывающий код сообщает об ошибке.
    /// Временный файл после сбоя не чистим: следующая запись перезапишет его.
    /// </summary>
    public static void Write(SessionSaveData data)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(SavePath));

        var bytes = new UTF8Encoding(false).GetBytes(JsonUtility.ToJson(data, true));

        using (var stream = new FileStream(TempPath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            stream.Write(bytes, 0, bytes.Length);
            stream.Flush(true);
        }

        if (File.Exists(SavePath))
            File.Replace(TempPath, SavePath, BackupPath);
        else
            File.Move(TempPath, SavePath);
    }

    /// <summary>
    /// Читает основной файл. Если он недоступен или некорректен, пробует резервную копию.
    /// </summary>
    public static bool TryLoad(out SessionSaveData data, out string error)
    {
        if (TryReadValid(SavePath, out data, out error))
            return true;

        if (TryReadValid(BackupPath, out data, out _))
        {
            Debug.LogWarning($"[SaveSystem] Основное сохранение недоступно ({error}). Загружена резервная копия.");
            error = null;
            return true;
        }

        data = null;
        return false;
    }

    private static bool TryReadValid(string path, out SessionSaveData data, out string error)
    {
        data = null;

        if (!File.Exists(path))
        {
            error = "файл не найден";
            return false;
        }

        try
        {
            data = JsonUtility.FromJson<SessionSaveData>(File.ReadAllText(path));

            if (SessionSaveValidator.TryValidate(data, out error))
                return true;
        }
        catch (Exception exception)
        {
            error = exception.Message;
        }

        data = null;
        return false;
    }
}
