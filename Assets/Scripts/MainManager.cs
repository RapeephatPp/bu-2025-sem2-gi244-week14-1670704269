using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

public class MainManager : MonoBehaviour
{
    private static MainManager instance;
    public static MainManager GetInstance()
    {
        return instance;
    }

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        LoadColor();
    }

    public Color TeamColor = Color.white;

    [System.Serializable]
    class SaveData
    {
        public Color TeamColor;
        public string MyName;
    }

    public void SaveColor()
    {   
        SaveData data = new SaveData();
        data.TeamColor = TeamColor;
        data.MyName = "PP";
        
        string json = JsonUtility.ToJson(data);
        string path = Path.Combine(Application.persistentDataPath, "savefile.json");
        File.WriteAllText(path, json);
        Debug.Log("Save file path: " + path);
        
        /*PlayerPrefs.SetFloat("TeamColor.r", TeamColor.r);
        PlayerPrefs.SetFloat("TeamColor.b", TeamColor.b);
        PlayerPrefs.SetFloat("TeamColor.g", TeamColor.g);
        PlayerPrefs.SetFloat("TeamColor.a", TeamColor.a);*/
    }

    public void LoadColor()
    {
        string path = Path.Combine(Application.persistentDataPath, "savefile.json");
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            TeamColor = data.TeamColor;
        }

        /*TeamColor.r = PlayerPrefs.GetFloat("TeamColor.r");
        TeamColor.b = PlayerPrefs.GetFloat("TeamColor.b");
        TeamColor.g = PlayerPrefs.GetFloat("TeamColor.g");
        TeamColor.a = PlayerPrefs.GetFloat("TeamColor.a");*/
    }
}
