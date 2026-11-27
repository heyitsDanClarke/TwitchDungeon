using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour {

    public GameObject settingsMenu;

	void Start ()
    {
		// import variables from GameMaster
		transform.Find ("Settings Panel").Find ("Music Volume Slider").GetComponent<Slider> ().value = GameMaster.Instance.music;
		transform.Find("Settings Panel").Find("SFX Volume Slider").GetComponent<Slider>().value = GameMaster.Instance.sfx;
		transform.Find("Settings Panel").Find("Twitch Username InputField").GetComponent<InputField>().text = GameMaster.Instance.username;
	}

	void Update () {
		if (Input.GetKeyDown (KeyCode.Escape)) { // if user presses the ESC key
			CloseAllPanels();
		}

		// update variables of GameMaster
		GameMaster.Instance.music = transform.Find ("Settings Panel").Find ("Music Volume Slider").GetComponent<Slider> ().value;
		GameMaster.Instance.sfx = transform.Find("Settings Panel").Find("SFX Volume Slider").GetComponent<Slider>().value;
		GameMaster.Instance.username = transform.Find("Settings Panel").Find("Twitch Username InputField").GetComponent<InputField>().text;
	}

    public void StartGame() {
        SceneManager.LoadScene(1);
    }

    public void OpenSettingsPanel() {
		transform.Find("Settings Panel").gameObject.SetActive(true);
    }


	public void OpenAboutPanel() {
		transform.Find("About Panel").gameObject.SetActive(true);
	}

	public void OpenCreditsPanel() {
		transform.Find("Credits Panel").gameObject.SetActive(true);
    }

	public void OpenQuitPanel()	{
		transform.Find("Quit Panel").gameObject.SetActive(true);
	}

	public void CloseAllPanels() {
		transform.Find("Settings Panel").gameObject.SetActive(false);
		transform.Find("About Panel").gameObject.SetActive(false);
		transform.Find("Credits Panel").gameObject.SetActive(false);
		transform.Find("Quit Panel").gameObject.SetActive(false);
	}

    public void QuitGame()
    {
        Application.Quit();
    }
}
