using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Rnd = UnityEngine.Random;

public class ComplexInt
{
	private readonly int re;
    private readonly int im;

    public ComplexInt(int re, int im)
    {
	    this.re = re;
	    this.im = im;
    }

    public static ComplexInt operator +(ComplexInt a, ComplexInt b)
    {
	    return new ComplexInt(a.re+b.re, a.im+b.im);
    }

    public static ComplexInt operator *(ComplexInt a, ComplexInt b)
    {
	    return new ComplexInt(a.re*b.re - a.im*b.im, a.re*b.im + a.im*b.re);
    }

    public static bool operator ==(ComplexInt a, ComplexInt b)
    {
	    return a.re == b.re && a.im == b.im;
    }

    public static bool operator !=(ComplexInt a, ComplexInt b)
    {
	    return !(a == b);
    }

    public override string ToString()
    {
	    if (im < 0) return re + " - " + -im + "i";
	    return re + " + " + im + "i";
    }
}

public class imagResScript : MonoBehaviour
{

	public TextMesh centerText;
	public GameObject leftButton, rightButton, upButton, downButton;
	public GameObject centerButton;
	public GameObject deleteButton, submitButton;
	public TextMesh topText, bottomText;
	public KMSelectable statusLight;

	public KMAudio Audio;
	public AudioClip press, victory;

	private ComplexInt _answer;
	private ComplexInt _submittedAnswer;
	private string _submittedNumber;
	private readonly ComplexInt _base = new ComplexInt(1, 1);

	private static int ModuleIdCounter;
	private int ModuleId;
	private bool ModuleSolved;
	
	List<ComplexInt> powers = new List<ComplexInt>{new ComplexInt(1,0)};

	ComplexInt generateRandomAnswer()
	{
		ComplexInt ans = new ComplexInt(0, 0);
		foreach (var t in powers.GetRange(0,8))
		{
			switch (Rnd.Range(0, 4))
			{
				case 0: ans += t; break;
				case 1: ans += t * new ComplexInt(-1,0); break;
				case 2: ans += t * new ComplexInt(0, 1); break;
				case 3: ans += t * new ComplexInt(0, -1); break;
			}
		}
		return ans;
	}

	void init()
	{
		foreach (GameObject button in new[]{leftButton, rightButton, upButton, downButton})
			button.SetActive(false);
		centerButton.SetActive(false);
		deleteButton.SetActive(false);
		submitButton.SetActive(false);
		topText.text = "";
		bottomText.text = "";
	}

	void statusLightPress()
	{
		if (ModuleSolved) return;
		Audio.HandlePlayGameSoundAtTransform(KMSoundOverride.SoundEffect.ButtonPress, transform);
		foreach (GameObject button in new[]{leftButton, rightButton, upButton, downButton})
			button.SetActive(true);
		centerButton.SetActive(true);
		deleteButton.SetActive(true);
		submitButton.SetActive(true);
		centerText.text = "";
		updateTexts();
	}

	void updateTexts()
	{
		topText.text = _submittedAnswer.ToString();
		bottomText.text = _submittedNumber;
	}

	ComplexInt convertStringToComplexInt(string number)
	{
		ComplexInt ans = new ComplexInt(0, 0);
		for (int i = 0; i < number.Length; i++)
		{
			switch (number[number.Length -1 -i])
			{
				case '+': ans += powers[i]; break;
				case '-': ans += powers[i] * new ComplexInt(-1,0); break;
				case 'i': ans += powers[i] * new ComplexInt(0, 1); break;
				case '!': ans += powers[i] * new ComplexInt(0, -1); break;
			}
		}
		return ans;
	}
	
	void prependSymbol(char c)
	{
		if (ModuleSolved) return;
		if (_submittedNumber.Length >= 15) return;
		Audio.HandlePlaySoundAtTransform(press.name, transform);
		_submittedNumber = c + _submittedNumber;
		_submittedAnswer = convertStringToComplexInt(_submittedNumber);
		updateTexts();
	}

	void deleteFirstSymbol()
	{
		if (ModuleSolved) return;
		Audio.HandlePlayGameSoundAtTransform(KMSoundOverride.SoundEffect.ButtonPress, transform);
		_submittedNumber = _submittedNumber.Length > 0 ? _submittedNumber.Substring(1) : "";
		_submittedAnswer = convertStringToComplexInt(_submittedNumber);
		updateTexts();
	}

	IEnumerator solve()
	{
		ModuleSolved = true;
		float timer = 0f;
		while (timer <= 2f)
		{
			timer += 0.05f;
			yield return new WaitForSeconds(0.05f);
			centerText.color = Color.Lerp(
				Color.white,
				new Color(1f, 1f, 1f, 0f),
				timer / 2f
			);
		}
		centerText.text = "Complex\nResistance";
		while (timer >= 0f)
		{
			timer -= 0.05f;
			yield return new WaitForSeconds(0.05f);
			centerText.color = Color.Lerp(
				Color.white,
				new Color(1f, 1f, 1f, 0f),
				timer / 2f
			);
		}
		GetComponent<KMBombModule>().HandlePass();
		Audio.HandlePlaySoundAtTransform(victory.name, transform);
		yield return null;
	}
	
	IEnumerator strike()
	{
		float timer = 0f;
		while (timer <= 2f)
		{
			timer += 0.05f;
			yield return new WaitForSeconds(0.05f);
			centerText.color = Color.Lerp(
				Color.white,
				new Color(1f, 1f, 1f, 0f),
				timer / 2f
			);
		}
		centerText.text = _answer.ToString();
		_submittedAnswer = new ComplexInt(0, 0);
		_submittedNumber = "";
		while (timer >= 0f)
		{
			timer -= 0.05f;
			yield return new WaitForSeconds(0.05f);
			centerText.color = Color.Lerp(
				Color.white,
				new Color(1f, 1f, 1f, 0f),
				timer / 2f
			);
		}
		GetComponent<KMBombModule>().HandleStrike();
		yield return null;
	}

	void submit()
	{
		if (ModuleSolved) return;
		Audio.HandlePlayGameSoundAtTransform(KMSoundOverride.SoundEffect.ButtonPress, transform);
		Debug.LogFormat("[Imaginary-Resistance #{0}] Submitted: {1}", ModuleId, _submittedAnswer);
		init();
		centerText.text = _submittedAnswer.ToString();
		StartCoroutine(
			_submittedAnswer == _answer?
				solve():strike()
			);
	}
	
	void Awake(){ModuleId=++ModuleIdCounter;}
	
	void Start ()
	{
		_submittedAnswer = new ComplexInt(0, 0);
		_submittedNumber = "";
		for (int i = 1; i < 15; i++) powers.Add(powers.Last()*_base);
		_answer = generateRandomAnswer();
		Debug.LogFormat("[Imaginary-Resistance #{0}] Your answer is: {1}", ModuleId, _answer);
		deleteButton.GetComponent<MeshRenderer>().material.color = Color.red;
		submitButton.GetComponent<MeshRenderer>().material.color = Color.green;
		centerText.text = _answer.ToString();
		statusLight.OnInteract += delegate { statusLightPress(); return false; };
		upButton.GetComponent<KMSelectable>().OnInteract += delegate { prependSymbol('i'); return false; };
		downButton.GetComponent<KMSelectable>().OnInteract += delegate { prependSymbol('!'); return false; };
		rightButton.GetComponent<KMSelectable>().OnInteract += delegate { prependSymbol('+'); return false; };
		leftButton.GetComponent<KMSelectable>().OnInteract += delegate { prependSymbol('-'); return false; };
		centerButton.GetComponent<KMSelectable>().OnInteract += delegate { prependSymbol('0'); return false; };
		deleteButton.GetComponent<KMSelectable>().OnInteract += delegate { deleteFirstSymbol(); return false; };
		submitButton.GetComponent<KMSelectable>().OnInteract += delegate { submit(); return false; };
		init();
	}
	
	#pragma warning disable 414
    private readonly string TwitchHelpMessage = "Use !{0} +-i!0 to submit a number.";
#pragma warning restore 414

    IEnumerator ProcessTwitchCommand(string Command)
    {
        yield return null;
        if (!Command.ToLower().RegexMatch("^[+\\-!i0]+$"))
        {
	        yield return "sendtochaterror Invalid command.";
	        yield break;
        }
        _submittedAnswer=convertStringToComplexInt(Command.ToLower());
        Audio.HandlePlayGameSoundAtTransform(KMSoundOverride.SoundEffect.ButtonPress, transform);
        Debug.LogFormat("[Imaginary-Resistance #{0}] Submitted: {1}", ModuleId, _submittedAnswer);
        init();
        centerText.text = _submittedAnswer.ToString();
        yield return _submittedAnswer == _answer?solve():strike();
    }

    IEnumerator TwitchHandleForcedSolve()
    {
        yield return null;
        _submittedAnswer = _answer;
        submit();
    }
}
