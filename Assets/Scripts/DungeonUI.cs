using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DungeonUI : MonoBehaviour {

	public static DungeonUI Instance;

	[HideInInspector] public bool nextLevelMenuActive; // boolean value stating whether the next level menu is active or not
	[HideInInspector] public bool pauseMenuActive; // boolean value stating whether the pause menu is active or not
	[HideInInspector] public bool settingsMenuActive; // boolean value stating whether the settings menu is active or not
	[HideInInspector] public bool deathMenuActive; // boolean value stating whether the death menu is active or not
	[HideInInspector] public bool helpMenuActive; // boolean value stating whether the help menu is active or not
	[HideInInspector] public bool quitMenuActive; // boolean value stating whether the quit menu is active or not

	private GameObject nextLevelMenu;

	// Use this for initialization
	void Awake () {
		if (Instance != null)
		{
			Destroy(gameObject);
		}
		else
		{
			Instance = this;
		}

		nextLevelMenuActive = false;
		pauseMenuActive = false;
		settingsMenuActive = false;
		deathMenuActive = false;
		helpMenuActive = false;
		quitMenuActive = false;
	}

	void Start() {
		// import variables from GameMaster
		transform.Find ("Settings Menu").Find ("Music Volume Slider").GetComponent<Slider> ().value = GameMaster.Instance.music;
		transform.Find ("Settings Menu").Find ("SFX Volume Slider").GetComponent<Slider> ().value = GameMaster.Instance.sfx;
	}

	void Update () {
		// update variables of GameMaster
		GameMaster.Instance.music = transform.Find ("Settings Menu").Find ("Music Volume Slider").GetComponent<Slider> ().value;
		SoundController.Instance.musicSource.volume = GameMaster.Instance.music;
		GameMaster.Instance.sfx = transform.Find("Settings Menu").Find("SFX Volume Slider").GetComponent<Slider>().value;
		SoundController.Instance.efxSource.volume = GameMaster.Instance.sfx;

		if (Input.GetKeyDown (KeyCode.Escape) && settingsMenuActive) { // if user presses the ESC key and the settings menu is active
			HideSettingsMenu ();
		} else if (Input.GetKeyDown (KeyCode.Escape) && helpMenuActive) { // if user presses the ESC key and the help menu is active
			HideHelpMenu ();
		} else if (Input.GetKeyDown (KeyCode.Escape) && quitMenuActive) { // if user presses the ESC key and the quit menu is active
			HideQuitMenu ();
		} else if (Input.GetKeyDown (KeyCode.Escape) && !nextLevelMenuActive && !deathMenuActive) { // if user presses the ESC key and the next level menu is not active
			pauseMenuActive = !pauseMenuActive;
			if (pauseMenuActive) {
				showPauselMenu ();
			} else {
				hidePauseMenu ();
			}
		}

		if (Player.Instance.health <= 0 && !nextLevelMenuActive && !pauseMenuActive) {
			ShowDeathMenu ();
		}
	}

	void FixedUpdate () {
		
	}

	public void showNextLevelMenu () {
		nextLevelMenuActive = true;
		transform.Find("Next Level Menu").gameObject.SetActive(true);

		// display alternative text if player
		if (Dungeon.Instance.caveRoomsLeftUntilBoss < 0) {
			transform.Find("Next Level Menu").Find("Resume Button").GetChild(0).GetComponent<Text>().text = "Main Menu";
		}
	}

	public void hideNextLevelMenu () {
		nextLevelMenuActive = false;
		transform.Find("Next Level Menu").gameObject.SetActive(false);
	}

	public void showPauselMenu () {
		transform.Find("Pause Menu").gameObject.SetActive(true);

		// pause moving entities
		foreach (Rigidbody2D rb in FindObjectsByType<Rigidbody2D>(FindObjectsSortMode.None)) {
			Transform savedVelocity = rb.transform.Find ("Saved Velocity");
			if (savedVelocity == null) continue; // only entities with a "Saved Velocity" child are paused
			// invariant culture: a comma decimal separator would otherwise corrupt the "x,y" pair
			savedVelocity.GetComponent<Text> ().text = rb.linearVelocity.x.ToString (CultureInfo.InvariantCulture) + "," + rb.linearVelocity.y.ToString (CultureInfo.InvariantCulture); // save current velocity of entity
			rb.linearVelocity = new Vector2 (0, 0); // pause entity
		}
	}

	public void hidePauseMenu () {
		transform.Find("Pause Menu").gameObject.SetActive(false);

		// resume moving entities
		foreach (Rigidbody2D rb in FindObjectsByType<Rigidbody2D>(FindObjectsSortMode.None)) {
			Transform savedVelocity = rb.transform.Find ("Saved Velocity");
			if (savedVelocity == null) continue; // only entities with a "Saved Velocity" child are paused
			Text savedVelocityText = savedVelocity.GetComponent<Text> ();
			string[] savedVelocityArray = savedVelocityText.text.Split (',');
			float x, y;
			if (savedVelocityArray.Length == 2
				&& float.TryParse (savedVelocityArray [0], NumberStyles.Float, CultureInfo.InvariantCulture, out x)
				&& float.TryParse (savedVelocityArray [1], NumberStyles.Float, CultureInfo.InvariantCulture, out y)) {
				rb.linearVelocity = new Vector2 (x, y); // restore velocity of entity
			}
			savedVelocityText.text = "0,0"; // reset saved velocity
		}
	}

	public void ShowSettingsMenu() {
		settingsMenuActive = true;
		transform.Find("Settings Menu").gameObject.SetActive(true);
	}

	public void HideSettingsMenu() {
		settingsMenuActive = false;
		transform.Find("Settings Menu").gameObject.SetActive(false);
	}

	public void ShowHelpMenu() {
		helpMenuActive = true;
		transform.Find("Help Menu").gameObject.SetActive(true);
	}

	public void HideHelpMenu() {
		helpMenuActive = false;
		transform.Find("Help Menu").gameObject.SetActive(false);
	}

	public void ShowQuitMenu() {
		quitMenuActive = true;
		transform.Find("Quit Menu").gameObject.SetActive(true);
	}

	public void HideQuitMenu() {
		quitMenuActive = false;
		transform.Find("Quit Menu").gameObject.SetActive(false);
	}


	public void ShowDeathMenu() {
		// play sounds once
		if (!deathMenuActive) {
			SoundController.Instance.musicSource.mute = true;
			SoundController.Instance.deathMusicSource.mute = false;
			SoundController.Instance.deathMusicSource.Play ();
		}

		deathMenuActive = true;
		transform.Find("Death Menu").gameObject.SetActive(true);

		Player.Instance.gameObject.SetActive (false); // hide player

	}

	public void HideDeathMenu() {
		// unmute sounds once
		if (deathMenuActive) {
			SoundController.Instance.deathMusicSource.mute = true;
			SoundController.Instance.musicSource.mute = false;
		}

		deathMenuActive = false;
		transform.Find("Death Menu").gameObject.SetActive(false);

		Player.Instance.gameObject.SetActive (true); // show player
	}

	public void SetPauseMenuActiveToFalse() {
		DungeonUI.Instance.pauseMenuActive = false;
	}

	public void quitDungeon () {
		SceneManager.LoadScene(0);
	}

}
