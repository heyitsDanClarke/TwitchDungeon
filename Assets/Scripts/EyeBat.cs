using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EyeBat : MonoBehaviour {

    Rigidbody2D _rb;
    GameObject target;

    public float seekSpeed = 2;
    public float swoopSpeed = 5;
    public float swoopRange = 4;
    public float health = 1;
    public int maxHealth = 1;
    public GameObject shard;

    public AudioClip batHit;
    public AudioClip playerHitSound1;
    public AudioClip playerHitSound2;
    public AudioClip playerHitSound3;

    bool swooping = false;
    bool dead = false;

    // unmodified speeds, restored when a freeze ends
    float baseSeekSpeed;
    float baseSwoopSpeed;

    Coroutine swoopRoutine;
    Coroutine burnRoutine;
    Coroutine freezeRoutine;

    void Start () {
        _rb = GetComponent<Rigidbody2D>();
        target = Player.Instance.gameObject;
        baseSeekSpeed = seekSpeed;
        baseSwoopSpeed = swoopSpeed;
    }

    void Update () {
        bool PauseMenuActive = false; // is the pause menus active in the scene

        try
        {
            PauseMenuActive = DungeonUI.Instance.transform.Find("Pause Menu").gameObject.activeSelf;
        }
        catch (NullReferenceException) { }
        if (!PauseMenuActive)
        {
            if (Vector2.Distance(transform.position, Player.Instance.transform.position) > swoopRange && !swooping)
                _rb.linearVelocity = (target.transform.position - transform.position).normalized * seekSpeed;
            else if (!swooping)
            {
                swooping = true;
                swoopRoutine = StartCoroutine(Swoop());
            }
        }
        else
        {
            // only cancel the swoop: burn and freeze must still run to completion so they clean up after themselves
            swooping = false;
            if (swoopRoutine != null)
            {
                StopCoroutine(swoopRoutine);
                swoopRoutine = null;
            }
        }

        if (_rb.linearVelocity.x > 0) {
            transform.localScale = new Vector3 (-1, 1, 1);
            transform.Find ("Health Bar").localScale = new Vector3 (-0.3f, 0.3f, 1.0f);
        } else {
            transform.localScale = new Vector3 (1, 1, 1);
            transform.Find ("Health Bar").localScale = new Vector3 (0.3f, 0.3f, 1.0f);
        }
    }

    IEnumerator Swoop()
    {
        _rb.linearVelocity = Vector3.zero;
        yield return new WaitForSeconds(2);
        _rb.linearVelocity = (target.transform.position - transform.position).normalized * swoopSpeed;
        yield return new WaitForSeconds(1);
        swooping = false;
        swoopRoutine = null;
    }

    void OnTriggerEnter2D(Collider2D coll)
    {

        if (coll.gameObject.tag == "WeaponCollider")
        {
            ClearStatusEffects();
            if(Player.Instance.firePower > 0)
            {
                burnRoutine = StartCoroutine(Burn());
            }
            if(Player.Instance.icePower > 0)
            {
                freezeRoutine = StartCoroutine(Freeze());
            }

            SoundController.Instance.RandomizeSfx(batHit);
            // show health bar of enemy
            transform.Find("Health Bar").gameObject.SetActive(true);

            // damage enemy
            int totalDamage = Mathf.FloorToInt(Player.Instance.baseDamage * (1.0f + (Player.Instance.firePower + Player.Instance.icePower) / 20.0f));
            health -= totalDamage;

            if (health <= 0)
            {
                DestroyEnemy();
            }
            else
            {
                _rb.AddForce((transform.position - coll.transform.position).normalized * _rb.mass * Player.Instance.knockbackMultiplier, ForceMode2D.Impulse);
            }
        }
        else if(coll.gameObject.tag == "Player")
        {
            if (Player.Instance.health > 0) {
                Player.Instance.health -= 1;
            }

            Player.Instance.GetComponent<Rigidbody2D>().AddForce((coll.transform.position - transform.position).normalized * coll.gameObject.GetComponent<Rigidbody2D>().mass * 10.0f, ForceMode2D.Impulse);
            SoundController.Instance.RandomizeSfxLarge(playerHitSound1, playerHitSound2, playerHitSound3);
        }
    }

    // stop any running burn/freeze and undo their effects
    void ClearStatusEffects()
    {
        if (burnRoutine != null) StopCoroutine(burnRoutine);
        if (freezeRoutine != null) StopCoroutine(freezeRoutine);
        burnRoutine = null;
        freezeRoutine = null;

        seekSpeed = baseSeekSpeed;
        swoopSpeed = baseSwoopSpeed;
        gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        SetEffectActive("FlamesParticleEffect", false);
        SetEffectActive("IceParticleEffect", false);
    }

    void SetEffectActive(string effectName, bool active)
    {
        Transform effect = transform.Find(effectName);
        if (effect != null) effect.gameObject.SetActive(active);
    }

    void DestroyEnemy()
    {
        if (dead) return; // a weapon hit and a burn tick can both land the killing blow
        dead = true;

        GameObject treasureObject = Instantiate(shard, Dungeon.Instance.FindShardDropPosition(transform.position), Quaternion.identity);
        treasureObject.transform.SetParent(Dungeon.Instance.dungeonVisual.transform);

        Player.Instance.score += 20;

        Destroy(gameObject);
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
                DestroyEnemy();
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
        gameObject.GetComponent<SpriteRenderer> ().color = Color.Lerp (Color.blue, Color.white, slowFactor);
        seekSpeed = baseSeekSpeed * slowFactor;
        swoopSpeed = baseSwoopSpeed * slowFactor;
        yield return new WaitForSeconds(1);
        seekSpeed = baseSeekSpeed;
        swoopSpeed = baseSwoopSpeed;
        SetEffectActive("IceParticleEffect", false);
        gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        freezeRoutine = null;
    }
}
