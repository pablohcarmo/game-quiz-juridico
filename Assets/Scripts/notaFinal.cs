using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class notaFinal : MonoBehaviour {

	public Text nota;
	public Text infoAcertos, infoPontuacao;

	private int idModo;


	void Start () {
		idModo = PlayerPrefs.GetInt ("idModo");
		int notaF = PlayerPrefs.GetInt ("notaF" + idModo.ToString ());
		int acertos = PlayerPrefs.GetInt ("acertos" + idModo.ToString ());

		nota.text = acertos.ToString ();
		infoAcertos.text = "VOCÊ ACERTOU " + acertos.ToString () + " DE 4 QUESTÕES!";

		if (acertos == 4) {
			infoPontuacao.text = "PARABÉNS, VOCÊ GANHOU UM PRÊMIO!";
		} else if (notaF == 0) {
			infoPontuacao.text = "NÃO FOI DESSA VEZ, OBRIGADO PELA PARTICIPAÇÃO.";
		}
	}
	
}
