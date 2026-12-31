using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveManager
{
    private static SaveManager _instance;
    public static SaveManager Instance => _instance ??= new SaveManager();

    private string SaveFilePath => SavePathProvider.GetSavePath("player_save.json");

    /// <summary>
    /// dataをセーブする
    /// </summary>
    /// <param name="data"></param>
    public void Save(PlayerSaveData data)
    {
        if (data == null)
        {
            Debug.LogError("保存しようとしているデータが null です！");
            return;
        }

        try
        {
            var json = JsonConvert.SerializeObject(data, Formatting.Indented);
            string path = SaveFilePath;
            string tempPath = path + ".tmp";
            File.WriteAllText(tempPath, json);
            if (File.Exists(path))
            {
                File.Replace(tempPath, path, null);
            }
            else
            {
                File.Move(tempPath, path);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("セーブに失敗しました: " + e.Message);
            try
            {
                string tempPath = SaveFilePath + ".tmp";
                if (File.Exists(tempPath)) File.Delete(tempPath);
            }
            catch (System.Exception)
            {
            }
        }
    }

    /// <summary>
    /// セーブデータをロードする
    /// なかったら新規データ作成。
    /// </summary>
    /// <returns></returns>
    public PlayerSaveData Load()
    {
        try
        {
            if (!File.Exists(SaveFilePath))
            {
                PlayerSaveData newsave = InitializeSaveData();
                Save(newsave);
                return newsave;
            }
            var json = File.ReadAllText(SaveFilePath);
            var loaded = JsonConvert.DeserializeObject<PlayerSaveData>(json);
            if (loaded == null)
            {
                Debug.LogWarning("セーブデータが破損しているためバックアップ後に初期化します。");
                BackupCorruptSave(SaveFilePath);
                loaded = InitializeSaveData();
                Save(loaded);
            }
            loaded.deckList ??= new List<int>();
            loaded.relicEvents ??= new List<int>();
            return loaded;
        }
        catch (JsonException e)
        {
            Debug.LogError("セーブデータ JSON が破損しているためバックアップ後に初期化します: " + e.Message);
            BackupCorruptSave(SaveFilePath);
            PlayerSaveData fallback = InitializeSaveData();
            Save(fallback);
            return fallback;
        }
        catch (System.Exception e)
        {
            Debug.LogError("ロード中にエラーが発生しました（既存ファイルは上書きしません）: " + e.Message);
            return InitializeSaveData();
        }
    }

    private void BackupCorruptSave(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                string backupPath = path + ".bak";
                File.Copy(path, backupPath, true);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("破損セーブデータのバックアップに失敗しました: " + e.Message);
        }
    }

    /// <summary>
    /// セーブデータ削除
    /// </summary>
    public void DeleteSave()
    {
        try
        {
            if (File.Exists(SaveFilePath))
            {
                File.Delete(SaveFilePath);
            }
            string tempPath = SaveFilePath + ".tmp";
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("セーブデータ削除に失敗しました: " + e.Message);
        }
    }

    /// <summary>
    /// セーブデータ初期化
    /// </summary>
    /// <returns></returns>
    private PlayerSaveData InitializeSaveData()
    {
        return new PlayerSaveData
        {
            score_Stage = 0,
            score_DestoryEnemy = 0,
            gunName = GunName.HandGun,
            maxHitPoint = 100,
            nowHitPoint = 100,
            moveSpeed = 5,
            maxRamCapacity = 10,
            ramRecovery = 0.01f, //実質廃止
            maxHandSize = 5,
            deckList = new List<int>
            {
                1, 1, 1, 1, 2, 2, 3, 3, 4, 4
            },
            relicEvents = new List<int> { },
            nowFloor = 0,
            selectStageNo = 0,
            maney = 0,
            trace = 0,
        };
    }
}
