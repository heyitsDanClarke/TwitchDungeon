using UnityEngine;
using System;
using System.Collections;
using Pathfinding;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Seeker))]
public class MonsterAI : MonoBehaviour
{
    public GameObject shard;
	public GameObject lootBox;
    public AudioClip largeMonsterHitSound;

    // What to chase?
    public Transform target;

    // How many times each second we will update our path
    public float updateRate = 2f;

    // Caching
    Seeker seeker;
    Rigidbody2D rb;

    // The calculated path
    public Path path;

	public float speed = 3f; // The AI's speed per second
	public float acceleration = 20f; // The AI's acceleration

    [HideInInspector]
    public bool pathIsEnded = false;

    // The max distance from the AI to a waypoint for it to continue to the next waypoint
    public float nextWaypointDistance = 3;

    // The waypoint we are currently moving towards
    private int currentWaypoint = 0;

    bool aggressive;

    public int health;
	public int maxHealth;

    float baseSpeed; // unmodified speed, restored when a freeze ends
    bool dead;

    Coroutine burnRoutine;
    Coroutine freezeRoutine;

    void Awake()
    {
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();
        baseSpeed = speed;

		/*
        // Start a new path to the target position, return the result to the OnPathComplete method
        seeker.StartPath(transform.position, target.position, OnPathComplete);

        StartCoroutine(UpdatePath());*/
    }

	void Start() {
		GameObject playerObject = GameObject.Find("Player");
		target = playerObject != null ? playerObject.transform : null;
	}

    // request a fresh path to the target several times a second
    IEnumerator UpdatePath()
    {
        while (true)
        {
            if (target != null)
            {
                // return the result to the OnPathComplete method
                seeker.StartPath(transform.position, target.position, OnPathComplete);
            }

            yield return new WaitForSeconds(1f / updateRate);
        }
    }

    public void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWaypoint = 0;
        }
    }

    void FixedUpdate()
    {
        if (target == null)
        {
            //TODO: Insert a player search here.
            return;
        }

        //TODO: Always look at player?

        if (Vector2.Distance(transform.position, target.transform.position) <= 7 && !aggressive)
        {

            StartCoroutine(UpdatePath());
            aggressive = true;
        }

        if (path == null)
            return;

        if (currentWaypoint >= path.vectorPath.Count)
        {
            if (pathIsEnded)
                return;

            pathIsEnded = true;
            return;
        }
        pathIsEnded = false;

		bool PauseMenuActive = false; // is the pause menus active in the scene

		try {
			PauseMenuActive = DungeonUI.Instance.transform.Find ("Pause Menu").gameObject.activeSelf;
		} catch (NullReferenceException) {}

		Vector2 targetVelocity = new Vector2 (0, 0);
		if (!PauseMenuActive) { // if the pause menu is not active
			targetVelocity = (path.vectorPath [currentWaypoint] - transform.position).normalized * speed; // target velocity of monster
		}

		Vector2 velocityDifference = (targetVelocity - rb.linearVelocity) * acceleration * rb.mass;
		rb.AddForce (velocityDifference);

        float dist = Vector3.Distance(transform.position, path.vectorPath[currentWaypoint]);
        if (dist < nextWaypointDistance)
        {
            currentWaypoint++;
            return;
        }
    }

    void OnTriggerEnter2D(Collider2D coll)
    { 
        /*
        if(coll.gameObject.tag == "Player" && target == null)
        {
            target = coll.transform;
            seeker.StartPath(transform.position, target.position, OnPathComplete);

            StartCoroutine(UpdatePath());
        }*/ //for demo we are removing the line of sight mechanics, making it a distance check



        if (coll.gameObject.tag == "WeaponCollider")
        {
            ClearStatusEffects();
            if (Player.Instance.firePower > 0)
            {
                burnRoutine = StartCoroutine(Burn());
            }
            if (Player.Instance.icePower > 0)
            {
                freezeRoutine = StartCoroutine(Freeze());
            }
            SoundController.Instance.RandomizeSfxLarge(largeMonsterHitSound);

            // show health bar of enemy
            transform.Find("Health Bar").gameObject.SetActive(true); 

			// damage enemy
			int totalDamage = Mathf.FloorToInt(Player.Instance.baseDamage * (1.0f + (Player.Instance.firePower + Player.Instance.icePower) / 20.0f));
			health -= totalDamage;

            if (health <= 0)
			{
				DestroyEnemy ();
            }
            else
            {
				rb.AddForce((transform.position - coll.transform.position).normalized * rb.mass * Player.Instance.knockbackMultiplier, ForceMode2D.Impulse);
            }
        }
    }

	void DestroyEnemy() {
		if (dead) return; // a weapon hit and a burn tick can both land the killing blow
		dead = true;

		if (CompareTag ("Small Monster")) {
			GameObject treasureObject = Instantiate (shard, Dungeon.Instance.FindShardDropPosition (transform.position), Quaternion.identity);
			treasureObject.transform.SetParent (Dungeon.Instance.dungeonVisual.transform);

			Player.Instance.score += 10;
		} else if (CompareTag ("Large Monster")) {

			// spawn loot box
			GameObject treasureObject = Instantiate(lootBox, new Vector3 (transform.position.x, transform.position.y, 0.0f), transform.rotation);
			treasureObject.transform.SetParent(Dungeon.Instance.dungeonVisual.transform);

			AstarPath.active.Scan();

			Player.Instance.score += 50;
		}

		Destroy(gameObject);
	}

    // stop any running burn/freeze and undo their effects
    void ClearStatusEffects()
    {
        if (burnRoutine != null) StopCoroutine(burnRoutine);
        if (freezeRoutine != null) StopCoroutine(freezeRoutine);
        burnRoutine = null;
        freezeRoutine = null;

        speed = baseSpeed;
        gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        SetEffectActive("FlamesParticleEffect", false);
        SetEffectActive("IceParticleEffect", false);
    }

    void SetEffectActive(string effectName, bool active)
    {
        Transform effect = transform.Find(effectName);
        if (effect != null) effect.gameObject.SetActive(active);
    }

    IEnumerator Burn()
    {
        SetEffectActive("FlamesParticleEffect", true);
        for (int tick = 0; tick < 2; tick++)
        {
            yield return new WaitForSeconds(0.5f);
            health -= Player.Instance.firePower * 5;
            if (health <= 0)
            {
                DestroyEnemy ();
                yield break;
            }
        }
        SetEffectActive("FlamesParticleEffect", false);
        burnRoutine = null;
    }

    IEnumerator Freeze()
    {
        SetEffectActive("IceParticleEffect", true);
        float slowFactor = Mathf.Max(1 - Player.Instance.icePower / 10.0f, 0);
        gameObject.GetComponent<SpriteRenderer>().color = Color.Lerp (Color.blue, Color.white, slowFactor);
        speed = baseSpeed * slowFactor;
        yield return new WaitForSeconds(1);
        speed = baseSpeed;
        SetEffectActive("IceParticleEffect", false);
        gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        freezeRoutine = null;
    }

}