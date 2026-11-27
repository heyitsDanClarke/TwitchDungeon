using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour {

	public static PlayerUI Instance;

    Text healthValue;
	Text scoreValue;
	Text iceValue;
	Text fireValue;
    Text chargesValue;
	Text fireResistanceValue;
	Text bossHealthValue;

	public Sprite boxIcon;
	public Sprite leverIcon;

	public float nextWeaponPanelCountdown;

    void Awake() {

		if (Instance != null)
		{
			Destroy(gameObject);
		}
		else
		{
			Instance = this;
		}

		healthValue = transform.Find("Health Bar").Find("Value").GetComponent<Text>();
		chargesValue = transform.Find("Charges Bar").Find("Value").GetComponent<Text>();
		fireResistanceValue = transform.Find("Fire Resistance Bar").Find("Value").GetComponent<Text>();
		scoreValue = transform.Find("Score Panel").Find("Value").GetComponent<Text>();
		iceValue = transform.Find("Ice Power Panel").Find("Value").GetComponent<Text>();
		fireValue = transform.Find("Fire Power Panel").Find("Value").GetComponent<Text>();
		bossHealthValue = transform.Find("Boss Bar").Find("Value").GetComponent<Text>();
    }

	void Update() {
		transform.Find ("Health Bar").Find("Max Value").GetComponent<Text>().text = Player.Instance.maxHealth.ToString ();
		transform.Find ("Charges Bar").Find("Max Value").GetComponent<Text>().text = Player.Instance.maxCharges.ToString ();
		transform.Find ("Fire Resistance Bar").Find ("Max Value").GetComponent<Text> ().text = Player.Instance.maxFireResistance.ToString ();
		try {
			transform.Find ("Boss Bar").Find ("Max Value").GetComponent<Text> ().text = GameObject.FindGameObjectWithTag ("Boss").GetComponent<Cerberus> ().maxHealth.ToString ();
			PlayerUI.Instance.transform.Find ("Boss Bar").gameObject.SetActive (true);
		} catch (NullReferenceException) {
			PlayerUI.Instance.transform.Find ("Boss Bar").gameObject.SetActive (false);
		}
		healthValue.text = Player.Instance.health.ToString ();
		chargesValue.text = Player.Instance.charges.ToString ();
		fireResistanceValue.text = Player.Instance.fireResistance.ToString ();
		scoreValue.text = Player.Instance.score.ToString ();
		iceValue.text = Player.Instance.icePower.ToString ();
		fireValue.text = Player.Instance.firePower.ToString ();
		try {
			bossHealthValue.text = GameObject.FindGameObjectWithTag ("Boss").GetComponent<Cerberus> ().health.ToString ();
			PlayerUI.Instance.transform.Find ("Boss Bar").gameObject.SetActive (true);
		} catch (NullReferenceException) {
			PlayerUI.Instance.transform.Find ("Boss Bar").gameObject.SetActive (false);
		}

		bool PauseMenuActive = false; // is there any menus active in the scene
		try {
			PauseMenuActive = DungeonUI.Instance.transform.Find ("Pause Menu").gameObject.activeSelf;
		} catch (NullReferenceException) {}

		if (!PauseMenuActive) {
			nextWeaponPanelCountdown = Mathf.Max (nextWeaponPanelCountdown - Time.deltaTime, 0.0f); // reduce next weapon panel countdown
		}

		// show next weapon panel when the next weapon panel countdown timer is still on
		if (nextWeaponPanelCountdown > 0.0f) {
			// update weapon durability panel
			if (!transform.Find ("Next Weapon Panel").gameObject.activeSelf) {
				transform.Find ("Next Weapon Panel").Find("Text").GetComponent<Text> ().text = "You are about\nto get a\n" + Poll.Instance._weaponDisplay.text + "!";

				// update next weapon on GameMaster
				if (Poll.Instance._weaponDisplay.text == Poll.Instance.hammerText) {
					Player.Instance.nextWeapon = Player.Instance.hammer;
                } else if (Poll.Instance._weaponDisplay.text == Poll.Instance.spearText) {
                    Debug.Log(Player.Instance.spear + " " + Player.Instance.nextWeapon);
                    Player.Instance.nextWeapon = Player.Instance.spear;
                    Debug.Log(Player.Instance.spear + " " + Player.Instance.nextWeapon);
                } else if (Poll.Instance._weaponDisplay.text == Poll.Instance.daggerText) {
					Player.Instance.nextWeapon = Player.Instance.dagger;
                } else {
					Player.Instance.nextWeapon = Player.Instance.sword;
				}

				Poll.Instance.ResetVoteWeapon(); // reset weapon votes
			}
			transform.Find ("Next Weapon Panel").gameObject.SetActive (true);
		} else {
			// show and update weapon durability timer
			if (transform.Find ("Next Weapon Panel").gameObject.activeSelf) {

				// update current weapon on GameMaster
				Player.Instance.currentWeapon = Player.Instance.nextWeapon;
                Player.Instance.UpdateAnimator();
				Player.Instance.nextWeapon = Player.Instance.sword;

				Player.Instance.score += 25;

				transform.Find ("Weapon Timer").gameObject.SetActive (true);
				float weaponTimerMaxValue = float.Parse(transform.Find("Weapon Timer").Find ("Max Value").GetComponent<Text> ().text); // max value of the pie chart
				transform.Find ("Weapon Timer").Find ("Real Value").GetComponent<Text> ().text = string.Format ("{0:F1}", weaponTimerMaxValue);
			}
			transform.Find ("Next Weapon Panel").gameObject.SetActive (false);
		}

		// update displayed value on timer
		transform.Find ("Weapon Timer").Find ("Value").GetComponent<Text> ().text = string.Format ("{0:F1}", float.Parse(transform.Find ("Weapon Timer").Find ("Real Value").GetComponent<Text> ().text));

    }
}
