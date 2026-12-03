using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("PLAYER COMBAT")]

    #region Componentes
    [Header(">COMPONENTES")]
    [SerializeField] private GameObject playerHitboxPrefab;
    private PlayerMovement playerMovement;
    private DataManager dataManager;
    [SerializeField] private GameObject GameOverScreen;
    [SerializeField] private TextMeshProUGUI HPText;
    private TransitionManager transitionManager;
    private AudioManager audioManager;
    public Animator anim;
    #endregion

    private void Start()
    {
        audioManager = GetComponent<AudioManager>();
        playerMovement = GetComponent<PlayerMovement>();
        dataManager = GetComponent<DataManager>();
        transitionManager = GameObject.Find("Game Manager").GetComponent<TransitionManager>();
        dataManager = GameObject.Find("Game Manager").GetComponent<DataManager>();
        dataManager.GameManagement.PlayerHP = 50;
        GameOverScreen.SetActive(false);
        Time.timeScale = 1;
        HPText.text = "HP: " + dataManager.GameManagement.PlayerHP;
    }

    private void Update()
    {
        if (!playerMovement.isStunned)
        {
            if (Input.GetKeyDown("j") || Input.GetKeyDown("joystick button 0"))
            {
                CreateHitbox(Resources.Load<HitboxScriptable>("Hitbox/Punch"), transform.position.x + 0.1f, transform.position.y + 0.5f);
                anim.SetBool("Idle", false); 
                anim.SetBool("Running", false); 
                anim.SetBool("Egyptian", true);
                audioManager.hitOneShot();
                Debug.Log("Punch!");
            }
            if (Input.GetKeyDown("k") || Input.GetKeyDown("joystick button 1"))
            {
                CreateHitbox(Resources.Load<HitboxScriptable>("Hitbox/Kick"), transform.position.x + 0.25f, transform.position.y + 1f);
                anim.SetBool("Idle", false); 
                anim.SetBool("Running", false); 
                Debug.Log("Kick!");
                audioManager.hitOneShot();
                anim.SetBool("YMCA", true);
            }
        }
        else
        {
            anim.SetBool("Egyptian", false);
            anim.SetBool("YMCA", false);
        }
    }

    private void CreateHitbox(HitboxScriptable HitboxObject, float HorizontalSpawn, float VerticalSpawn)
    {
        playerMovement.isStunned = true;
        GameObject playerHitbox = Instantiate(playerHitboxPrefab, new Vector2(HorizontalSpawn, VerticalSpawn), Quaternion.identity);
        playerHitbox.transform.SetParent(GameObject.Find("Player").transform);
        playerHitbox.gameObject.GetComponent<Hitbox>().hitboxProperties = HitboxObject;
    }

    public void PlayerTakeDamage(float DamageTaken)
    {
        dataManager.GameManagement.PlayerHP -= DamageTaken;
        audioManager.damageOneShot();
        Debug.Log(dataManager.GameManagement.PlayerHP);
        HPText.text = "HP: " + dataManager.GameManagement.PlayerHP;
        if (dataManager.GameManagement.PlayerHP <= 0)
        {
            Debug.Log("You Lose!");
            audioManager.deathOneShot();
            GameOverScreen.SetActive(true);
            dataManager.playerLevel = 0;
            Time.timeScale = 0;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "BossLoadingZone")
        {
            transitionManager.SwitchToCombat();
            dataManager.GameManagement.CurrentGGameState = MANAGER.GAMESTATE.BigFight;
        }
    }
}