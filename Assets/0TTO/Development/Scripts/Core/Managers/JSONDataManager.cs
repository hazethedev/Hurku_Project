using System.IO;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-9)]
public class JSONDataManager : Singleton<JSONDataManager>
{
    [field: SerializeField] public string DataFileName { get; private set; } = "";
    [field: SerializeField] public bool Refresh { get; private set; } = false;

    private string m_Path;
    public DataModel Data { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        m_Path = Path.Combine(Application.persistentDataPath, DataFileName + ".json");
        Data = new DataModel();

        if (Refresh)
        {
            DeleteFile();
        }

        if (GetData() == null)
        {
            Data.SceneIndex = 1;
            Data.InGameLevel = 1;
            Data.TotalMoney = 0;
            Data.OnboardingDone = false;
            Data.AirDivisions = new List<AirDivisionData>();
        }

        SaveData();
    }

    public DataModel GetData()
    {
        if (!File.Exists(m_Path))
            return null;

        string json = File.ReadAllText(m_Path);
        Data = JsonUtility.FromJson<DataModel>(json);

        return Data;
    }

    public void SaveData()
    {
        string json = JsonUtility.ToJson(Data, true);
        File.WriteAllText(m_Path, json);
    }

    public void DeleteFile()
    {
        if (File.Exists(m_Path))
        {
            File.Delete(m_Path);
        }
    }
}

[System.Serializable]
public class DataModel
{
    public int SceneIndex;
    public int InGameLevel;
    public int TotalMoney;
    public bool OnboardingDone;
    public List<AirDivisionData> AirDivisions;
}

[System.Serializable]
public class AirDivisionData
{
    public string AirDivisionName;
    public int Level;

    public AirDivisionData(string name, int level = 1)
    {
        AirDivisionName = name;
        Level = level;
    }
}