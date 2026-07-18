using TMPro;
using Unity.Mathematics;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class TranslatedText : MonoBehaviour
{
	[SerializeField]
	private string _key;

	public bool ToUpper;

	private TMP_Text _cachedTextComponent;

	private bool _cachedTextComponentIsSet;

	private string[] _parameters;

	private float4 _baseParameters;

	private bool _hasBaseParameters;

	private ulong _genderGUID;

	private bool _isGendered;

	public TMP_Text Text
	{
		get
		{
			if (!_cachedTextComponentIsSet)
			{
				_cachedTextComponent = GetComponent<TMP_Text>();
				_cachedTextComponentIsSet = true;
			}
			return _cachedTextComponent;
		}
	}

	public string Key
	{
		get
		{
			return _key;
		}
		set
		{
			if (_key != value)
			{
				_key = value;
				Refresh();
			}
		}
	}

	public Color TextColor
	{
		get
		{
			return _cachedTextComponent.color;
		}
		set
		{
			_cachedTextComponent.color = value;
		}
	}

	public Color LinkColor { get; set; } = new Color(0.2500296f, 0.6427757f, 0.9245283f);

	public void SetBaseParametersOff()
	{
		_hasBaseParameters = false;
		Refresh();
	}

	public void SetParameters(params string[] parameters)
	{
		_parameters = parameters;
		Refresh();
	}

	public void SetBaseParameters(float4 baseParameters)
	{
		_hasBaseParameters = true;
		_baseParameters = baseParameters;
		Refresh();
	}

	public void SetGenderGUID(ulong genderGUID)
	{
		if (genderGUID != 0L)
		{
			_genderGUID = genderGUID;
			_isGendered = true;
		}
		else
		{
			_isGendered = false;
		}
		Refresh();
	}

	public void Refresh()
	{
		if (!(_key == string.Empty))
		{
			string text = "";
			text = (_hasBaseParameters ? TranslationManager.Get(_key, _baseParameters, _parameters) : ((!_isGendered) ? TranslationManager.Get(_key, _parameters) : TranslationManager.Get(_key, _genderGUID, _parameters)));
			if (ToUpper)
			{
				text = text.ToUpper();
			}
			if (text != null && text.Contains("$"))
			{
				text = text.Replace("$", "<sprite name=\"Money\" tint=1>");
			}
			if (text != null && text.Contains("<link="))
			{
				string text2 = ColorUtility.ToHtmlStringRGB(LinkColor);
				text = text.Replace("<link", "<u color=#" + text2 + "><color=#" + text2 + "><link");
				text = text.Replace("</link", "</color></u></link");
			}
			Text.text = text;
		}
	}

	public void ForceTextOverride(string forcedText)
	{
		_key = string.Empty;
		Text.text = forcedText;
	}

	private void OnEnable()
	{
		Refresh();
	}
}
