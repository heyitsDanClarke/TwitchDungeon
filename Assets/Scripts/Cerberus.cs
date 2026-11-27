using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cerberus : MonoBehaviour {

    Rigidbody2D _rb;
    Animator _anim;
    float counter;
    float spawnCounter;
    int moveReset;
    bool paused;
    bool moveLeft;
    bool dead;

    float baseSpeed; // unmodified speed, restored when a freeze ends
    public float speed;
    public float damage;
    public int health = 8;
    public int maxHealth = 8;

    public GameObject fireball;
    public GameObject iceball;

    public GameObject exit;

    public GameObject eyebat;

    Coroutine pauseFireRoutine;
    Coroutine burnRoutine;
    Coroutine freezeRoutine;

    void Start()
    {
        baseSpeed = speed;
        moveReset = UnityEngine.Random.Range(1, 3);
        _rb = GetComponent<Rigidbody2D>();
        _anim = GetComponent<Animator>();
        _rb.linearVelocity = ChooseDirection();
    }

    void Update()
    {
        bool PauseMenuActive = false; // is the pause menus active in the scene

        try
        {
            PauseMenuActive = DungeonUI.Instance.transform.Find("Pause Menu").gameObject.activeSelf;
        }
        catch (NullReferenceException) { }

        if (!PauseMenuActive)
        {
            if (!paused)
            {
                spawnCounter += Time.deltaTime;
                counter += Time.deltaTime;
                if (counter >= moveReset)
                {
                    pauseFireRoutine = StartCoroutine(PauseFire());
                    moveLeft = !moveLeft;
                    moveReset = UnityEngine.Random.Range(1, 3);
                    counter = 0;
                }
                if(spawnCounter >= 4)
                {
                    Instantiate(eyebat, new Vector3(0, 2, 0), transform.rotation).transform.SetParent(Dungeon.Instance.enemyVisual.transform);
                    Instantiate(eyebat, new Vector3(15, 2, 0), transform.rotation).transform.SetParent(Dungeon.Instance.enemyVisual.transform);
                    spawnCounter = 0;
                }
            }
        }
        else
        {
            // only cancel the attack: burn and freeze must still run to completion so they clean up after themselves
            paused = false;
            if (pauseFireRoutine != null)
            {
                StopCoroutine(pauseFireRoutine);
                pauseFireRoutine = null;
            }
        }
        if (_rb.linearVelocity.x != 0 || _rb.linearVelocity.y != 0)
            _anim.SetBool("Moving", true);
        else
            _anim.SetBool("Moving", false);

    }

    Vector2 ChooseDirection()
    {
        float x;
        if (moveLeft)
            x = -speed;
        else
            x = speed;
        return new Vector2(x, 0);
    }

    IEnumerator PauseFire()
    {
        _rb.linearVelocity = Vector2.zero;
        paused = true;
        yield return new WaitForSeconds(0.5f);
        GameObject tempFire = Instantiate(fireball, new Vector2(transform.position.x - 0.5f, transform.position.y - 0.5f), transform.rotation);
        GameObject tempIce = Instantiate(iceball, new Vector2(transform.position.x + 0.5f, transform.position.y - 0.5f), transform.rotation);
        tempFire.transform.SetParent (Dungeon.Instance.enemyVisual.transform);
        tempFire.GetComponent<Rigidbody2D>().linearVelocity = (Player.Instance.transform.position - transform.position).normalized * 5;
        tempIce.transform.SetParent(Dungeon.Instance.enemyVisual.transform);
        tempIce.GetComponent<Rigidbody2D>().linearVelocity = (Player.Instance.transform.position - transform.position).normalized * 5;
        _rb.linearVelocity = ChooseDirection();
        paused = false;
        pauseFireRoutine = null;
    }

    void DestroyEnemy () {
        if (dead) return; // a weapon hit and a burn tick can both land the killing blow
        dead = true;

        GameObject tempExit = Instantiate(exit, transform.position, transform.rotation);
        tempExit.transform.SetParent (Dungeon.Instance.dungeonVisual.transform);

        Player.Instance.score += 1000;

        Destroy(this.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "WeaponCollider")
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

            // damage enemy
            int totalDamage = Mathf.FloorToInt(Player.Instance.baseDamage * (1.0f + (Player.Instance.firePower + Player.Instance.icePower) / 20.0f));
            health -= totalDamage;

            if (health <= 0)
            {
                DestroyEnemy ();
            }
        }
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
