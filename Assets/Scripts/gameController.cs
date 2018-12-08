using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class gameController : MonoBehaviour {

	private float acertos, media, questoes;
	//private float currCountdownValue;
	[Header("Acertou e errou")]
	public GameObject acertouA;
	public GameObject errouA;
	public GameObject acertouB;
	public GameObject errouB;
	public GameObject acertouC;
	public GameObject errouC;
	public GameObject acertouD;
	public GameObject errouD;
	public GameObject acertouE;
	public GameObject errouE;

	[Header("Objetos Pergunta e Respostas")]
	public Text questaoTexto;
	public Text	infoResposta;
	private int idPergunta;
	public Text respostaA;
	public Text respostaB;
	public Text respostaC;
	public Text respostaD;
	public Text respostaE;

	[Header("Perguntas e Respostas")]
	public string[] perguntas;
	public string[] respostasA;
	public string[] respostasB;
	public string[] respostasC;
	public string[] respostasD;
	public string[] respostasE;

	[Header("Respostas Corretas")]
	public string[] respostasCorretas;
	private int idModo;

	[Header("Barra de Tempo")]
	public GameObject barraTempo;
	private float tempTime;
	public float duracao;

	void Start () {
		barraTempo.SetActive (true);
		idModo = PlayerPrefs.GetInt ("idModo");
		idPergunta = 0;
		questoes = perguntas.Length;
		questaoTexto.text = perguntas [idPergunta];

		respostaA.text = respostasA [idPergunta];
		respostaB.text = respostasB [idPergunta];
		respostaC.text = respostasC [idPergunta];
		respostaD.text = respostasD [idPergunta];
		respostaE.text = respostasE [idPergunta];

		infoResposta.text = "RESPONDENDO " + (idPergunta + 1) + " DE " + questoes.ToString () + " QUESTOES!";
	}

	void Update() {
		if (duracao > 0) {
			tempTime += Time.deltaTime;
			float percentual = (tempTime / duracao) * 80;
			float tamanhoBarra = 80 - percentual;
			if (tamanhoBarra < 0) {
				tamanhoBarra = 0;
			}
			barraTempo.transform.localScale = new Vector3 (tamanhoBarra, 80, 80);

			if (tempTime >= duracao) {
				proxima ();
			}
		}
	}

	public void responder(string alternativa) {
		switch (alternativa) {
		case "A":
			if (respostasA [idPergunta] == respostasCorretas [idPergunta]) {
				acertos += 1;
			}

			break;
		case "B":
			if (respostasB [idPergunta] == respostasCorretas [idPergunta]) {
				acertos += 1;
			}
			break;
		case "C":
			if (respostasC [idPergunta] == respostasCorretas [idPergunta]) {
				acertos += 1;
			}
			break;
		case "D":
			if (respostasD [idPergunta] == respostasCorretas [idPergunta]) {
				acertos += 1;
			}
			break;

		case "E":
			if (respostasE [idPergunta] == respostasCorretas [idPergunta]) {
				acertos += 1;
			}
			break;
		}
			proxima ();

	}

	public void proxima() {
		tempTime = 0;
		idPergunta += 1;
		if (idPergunta == 1 && Application.loadedLevelName == "T2") {
			duracao = 30;
		} else {
			duracao = 10;
		}
		if (idPergunta <= (questoes - 1)) {
			questaoTexto.text = perguntas [idPergunta];
			respostaA.text = respostasA [idPergunta];
			respostaB.text = respostasB [idPergunta];
			respostaC.text = respostasC [idPergunta];
			respostaD.text = respostasD [idPergunta];
			respostaE.text = respostasE [idPergunta];

			infoResposta.text = "RESPONDENDO " + (idPergunta + 1) + " DE " + questoes.ToString () + " QUESTOES!";
		} else {
			float media = 10 * (acertos / questoes);
			int notaF = Mathf.RoundToInt (media);

			PlayerPrefs.SetInt ("notaF" + idModo.ToString (), notaF);
			PlayerPrefs.SetInt ("acertos" + idModo.ToString (), (int) acertos);
			Application.LoadLevel ("notaFinal");
		}
	}

/*	public IEnumerator StartCountdown(float countdownValue = 15) {
		currCountdownValue = countdownValue;
		while(currCountdownValue > 0){
			Debug.Log ("Countdown: " + currCountdownValue);
			yield return new WaitForSeconds(1.0f);
			currCountdownValue--;
			proxima ();
		}
	}*/
}