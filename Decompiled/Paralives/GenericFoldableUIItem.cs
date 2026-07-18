using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GenericFoldableUIItem : UIListItemBase
{
	public delegate void UserClickedItem(GenericFoldableUIItem item);

	public delegate void UserSelectedItem(GenericFoldableUIItem item, bool isSelected);

	public delegate void UserFoldedItem(GenericFoldableUIItem item, bool isFolded);

	[Header("References")]
	public TextMeshProUGUI LabelName;

	public GameObject OffsetSpacerModel;

	public Image ImageIcon;

	[Header("Fold Unfold")]
	public GameObject FoldUnfold;

	public Image ImageFoldUnfold;

	public Sprite SpriteFolded;

	public Sprite SpriteUnfolded;

	public Sprite SpriteNotUnfoldable;

	private bool _isFolded;

	private bool _isUnfoldable;

	private List<GameObject> _offsetSpacers = new List<GameObject>();

	public string Name { get; set; }

	public bool IsFolder { get; set; }

	public string Path { get; set; }

	public bool IsUnfoldable
	{
		get
		{
			return _isUnfoldable;
		}
		set
		{
			_isUnfoldable = value;
			FoldUnfold.SetActive(value: true);
			if (!_isUnfoldable)
			{
				ImageFoldUnfold.sprite = SpriteNotUnfoldable;
			}
		}
	}

	public bool IsFolded
	{
		get
		{
			return _isFolded;
		}
		set
		{
			_isFolded = value;
			ImageFoldUnfold.sprite = ((!IsUnfoldable) ? SpriteNotUnfoldable : (_isFolded ? SpriteFolded : SpriteUnfolded));
		}
	}

	public event UserClickedItem ActionUserClickedItem;

	public event UserSelectedItem ActionUserSelectedItem;

	public event UserFoldedItem ActionUserFoldedItem;

	private void Awake()
	{
		FoldUnfold.SetActive(value: false);
		OffsetSpacerModel.SetActive(value: false);
	}

	public void Init(string name, Sprite spriteIcon, UserClickedItem callbackClicked = null, UserSelectedItem callbackSelected = null, UserFoldedItem callbackFolded = null)
	{
		Name = name;
		this.ActionUserClickedItem = callbackClicked;
		this.ActionUserSelectedItem = callbackSelected;
		this.ActionUserFoldedItem = callbackFolded;
		LabelName.text = name;
		ImageIcon.sprite = spriteIcon;
		IsFolded = true;
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
		this.ActionUserClickedItem?.Invoke(this);
	}

	protected override void OnTurnedOn()
	{
		this.ActionUserSelectedItem?.Invoke(this, isSelected: true);
	}

	protected override void OnTurnedOff()
	{
		this.ActionUserSelectedItem?.Invoke(this, isSelected: false);
	}

	public void OnFoldUnfoldClicked()
	{
		if (_isUnfoldable)
		{
			IsFolded = !IsFolded;
			this.ActionUserFoldedItem?.Invoke(this, IsFolded);
		}
	}

	public void SetOffset(int level)
	{
		for (int i = 0; i < level; i++)
		{
			if (i < _offsetSpacers.Count)
			{
				_offsetSpacers[i].SetActive(value: true);
				continue;
			}
			GameObject gameObject = Object.Instantiate(OffsetSpacerModel, OffsetSpacerModel.transform.parent);
			gameObject.gameObject.SetActive(value: true);
			gameObject.transform.SetAsFirstSibling();
			_offsetSpacers.Add(gameObject);
		}
		for (int j = level; j < _offsetSpacers.Count; j++)
		{
			_offsetSpacers[j].SetActive(value: false);
		}
	}
}
