using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;
    public MANAGER GameManagement;
    public int playerLevel = 0;
    public float TotalPoints = 0;
    private void Awake()
    {
       if (Instance == null)
       {
            Instance = this;
            DontDestroyOnLoad(gameObject);
       }
       else
       {
            Destroy(gameObject);
       }
        GameManagement.CurrentGGameState = MANAGER.GAMESTATE.BeatEmUp;
    }
    private void Start()
    {
        GameManagement.PlayerCurrentEnergy = 0;
        GameManagement.PlayerMaxEnergy = 5;
        GameManagement.PlayerCurrentEnergy = 0;
    }

    public void CheckLevel()
    {
        playerLevel++;
        if (playerLevel == 3)
        {
            Destroy(GameObject.Find("Level1"));
        }
        if (playerLevel == 6)
        {
            Destroy(GameObject.Find("Level2"));
        }
        Debug.Log("Level Up!");
    }
}
