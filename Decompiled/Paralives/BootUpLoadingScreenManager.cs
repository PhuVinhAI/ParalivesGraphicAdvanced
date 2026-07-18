using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BootUpLoadingScreenManager : MonoBehaviour
{
	public GameObject PanelLoading;

	public TextMeshProUGUI LabelLoading;

	public TextMeshProUGUI LabelThankYou;

	[DllImport("user32.dll")]
	private static extern void DisableProcessWindowsGhosting();

	private void Start()
	{
		DisableProcessWindowsGhosting();
		if (Application.systemLanguage == SystemLanguage.French)
		{
			LabelLoading.text = "Chargement...";
			LabelThankYou.text = "Merci de participer à l'accès anticipé pour nous aider à développer le jeu\u00a0!";
		}
		else if (Application.systemLanguage == SystemLanguage.German)
		{
			LabelLoading.text = "Lädt\u00a0...";
			LabelThankYou.text = "Vielen Dank, dass du dieses Spiel im Early Access spielst, um die weitere Entwicklung des Spiels mit uns zu gestalten!";
		}
		else if (Application.systemLanguage == SystemLanguage.Polish)
		{
			LabelLoading.text = "Wczytywanie…";
			LabelThankYou.text = "Dziękujemy za to, że grasz we wczesnym dostępie, by pomóc nam rozwijać grę!";
		}
		else if (Application.systemLanguage == SystemLanguage.Italian)
		{
			LabelLoading.text = "Caricamento...";
			LabelThankYou.text = "Grazie di aver deciso di giocare in accesso anticipato e di aiutarci a dare forma al gioco!";
		}
		else if (Application.systemLanguage == SystemLanguage.Spanish)
		{
			LabelLoading.text = "Cargando...";
			LabelThankYou.text = "¡Gracias por probar el Acceso anticipado y ayudarnos a definir el desarrollo de Paralives!";
		}
		else if (Application.systemLanguage == SystemLanguage.Portuguese)
		{
			LabelLoading.text = "Carregando…";
			LabelThankYou.text = "Agradecemos por jogar o acesso antecipado e nos ajudar com o desenvolvimento do jogo!";
		}
		else if (Application.systemLanguage == SystemLanguage.ChineseSimplified || Application.systemLanguage == SystemLanguage.ChineseTraditional || Application.systemLanguage == SystemLanguage.Chinese)
		{
			LabelLoading.text = "加载中……";
			LabelThankYou.text = "感谢你参与抢先体验，与我们一同塑造游戏的未来！";
		}
		else
		{
			LabelLoading.text = "Loading...";
			LabelThankYou.text = "Thank you for playing in Early Access to help shape the game's development with us!";
		}
	}

	private void Update()
	{
		if (Time.frameCount == 2)
		{
			SceneManager.LoadScene("Main", LoadSceneMode.Single);
		}
	}
}
