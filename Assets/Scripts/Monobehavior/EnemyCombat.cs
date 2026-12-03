using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [Header("ENEMY COMBAT")]

    #region Variables
    [Header("VARIABLES")]
    [SerializeField] private float RandomTime;
    [SerializeField] private float ElapsedTime;
    #endregion

    #region Stats
    [Header("STATS")]
    [SerializeField] private float EnemyHP = 20;
    #endregion

    #region
    [Header("COMPONENTES")]
    [SerializeField] private GameObject enemyHitboxPrefab;
    private DataManager dataManager;
    private SpriteRenderer spriteRenderer;
    public Animator anim;
    #endregion

    private void Awake()
    {
        ElapsedTime = 0;
        RandomTime = Random.Range(1, 10);
        spriteRenderer = GetComponent<SpriteRenderer>();
        dataManager = GameObject.Find("Game Manager").GetComponent<DataManager>();
    }

    private void Update()
    {
        ElapsedTime += Time.deltaTime;
        if (ElapsedTime >= RandomTime)
        {
            CreateHitbox(Resources.Load<HitboxScriptable>("Hitbox/EnemyPunch"), transform.position.x - 1, transform.position.y + 0.25f);
            anim.SetBool("Idle", false); 
            anim.SetBool("Running", false); 
            anim.SetBool("Punch", true);
            RandomTime = Random.Range(1, 10);
            ElapsedTime = 0;
        }
        else
        {
            anim.SetBool("Punch", false);
        }
    }

    // Takes damage if collides with player hitbox, if it has 0 or less HP, dies.
    public void EnemyTakeDamage(float DamageTaken) 
{
    EnemyHP -= DamageTaken;
    if (EnemyHP <= 0)
    {
        GetComponent<Collider2D>().enabled = false;
        GetComponent<Rigidbody2D>().simulated = false;
        dataManager.CheckLevel();
        Destroy(gameObject);
    }
}

    private void CreateHitbox(HitboxScriptable HitboxObject, float HorizontalSpawn, float VerticalSpawn)
    {
        if (spriteRenderer.flipX == true)
        {
            HorizontalSpawn = HorizontalSpawn - 2f;
        }
        GameObject enemyHitbox = Instantiate(enemyHitboxPrefab, new Vector2(HorizontalSpawn + 2f, VerticalSpawn), Quaternion.identity);
        enemyHitbox.transform.SetParent(transform);
        enemyHitbox.gameObject.GetComponent<Hitbox>().hitboxProperties = HitboxObject;
    }
}
