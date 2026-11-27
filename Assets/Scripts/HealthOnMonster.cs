using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthOnMonster : MonoBehaviour {
	public float value;
	public float maxValue;

	// whichever of these the parent has; looked up once instead of throwing and catching every frame
	MonsterAI monster;
	EyeBat eyeBat;
	LootBoxController lootBox;
	Transform bar;

	void Start () {
		monster = GetComponentInParent<MonsterAI>();
		eyeBat = GetComponentInParent<EyeBat>();
		lootBox = GetComponentInParent<LootBoxController>();
		bar = transform.Find("Bar");
	}

	void Update () {
		if (monster != null) {
			value = monster.health;
			maxValue = monster.maxHealth;
		}
		if (eyeBat != null) {
			value = eyeBat.health;
			maxValue = eyeBat.maxHealth;
		}
		if (lootBox != null) {
			value = lootBox.health;
			maxValue = lootBox.maxHealth;
		}

		if (maxValue > 0) {
			bar.localScale = new Vector2 (Mathf.Max (value / maxValue, 0), 1);
		}
	}
}
