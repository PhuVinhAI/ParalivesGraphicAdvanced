using System.Collections.Generic;
using UnityEngine;

namespace Setting;

public class Cursors : SettingBase
{
	public CursorItem[] AllCursors;

	[SettingItemReference(typeof(Cursors), "AllCursors", true)]
	public ulong DefaultCursor;

	[SettingItemReference(typeof(Cursors), "AllCursors", true)]
	public ulong ResizeWidthCursor;

	[SettingItemReference(typeof(Cursors), "AllCursors", true)]
	public ulong ResizeHeightCursor;

	[SettingItemReference(typeof(Cursors), "AllCursors", true)]
	public ulong RotateCameraCursor;

	[SettingItemReference(typeof(Cursors), "AllCursors", true)]
	public ulong PaintCursor;

	[SettingItemReference(typeof(Cursors), "AllCursors", true)]
	public ulong BulldozerCursor;

	[SettingItemReference(typeof(Cursors), "AllCursors", true)]
	public ulong PipetteCursor;

	[SettingItemReference(typeof(Cursors), "AllCursors", true)]
	public ulong RotateItemCursor;

	[SettingItemReference(typeof(Cursors), "AllCursors", true)]
	public ulong MoveItemCursor;

	[SettingItemReference(typeof(Cursors), "AllCursors", true)]
	public ulong MoldingCursor;

	[SettingItemReference(typeof(Cursors), "AllCursors", true)]
	public ulong FenceCursor;

	[Header("Developer")]
	[Dangerous(false, 0f)]
	public bool EnableMouseOverEffects = true;

	private Dictionary<ulong, CursorItem> _allCursors = new Dictionary<ulong, CursorItem>();

	public override void Start()
	{
		FillDictionary();
	}

	public override void OnCompiled()
	{
		FillDictionary();
	}

	public override void UpdateWhenDirty()
	{
		FillDictionary();
	}

	private void FillDictionary()
	{
		_allCursors.Clear();
		CursorItem[] allCursors = AllCursors;
		foreach (CursorItem cursorItem in allCursors)
		{
			if (!_allCursors.ContainsKey(cursorItem.GUID))
			{
				_allCursors.Add(cursorItem.GUID, cursorItem);
			}
		}
	}

	public CursorItem GetCursorByGUID(ulong guid)
	{
		if (_allCursors.ContainsKey(guid))
		{
			return _allCursors[guid];
		}
		return null;
	}
}
