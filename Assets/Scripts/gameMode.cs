using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class gameMode : MonoBehaviour {

	public Text modosDeJogoTxt;
	public Button playButton;
	public string[] modosDeJogo;
	private int iModo;

	void Start () {
		PlayerPrefs.DeleteAll ();
		playButton.interactable = false;
		modosDeJogoTxt.text = modosDeJogo [0];
	}

	public void selectModo(int idModo) {
		modosDeJogoTxt.text = modosDeJogo [idModo];
		playButton.interactable = true;
		PlayerPrefs.SetInt ("modoJogo", idModo);
		iModo = idModo;
	}

	public void Jogar() {
		Application.LoadLevel ("T" + iModo.ToString());
	}
}
