using Setting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CursorManager : MonoBehaviour
{
	public static CursorManager Instance;

	private ulong _lastCursorGUID;

	private Cursors _cursorSetting;

	private bool _mouseLockedInPlace;

	private bool _previousLock;

	private bool _warpReady;

	public ulong CurrentCursorGUID { get; set; }

	public bool CursorIsVisible { get; set; } = true;

	public CursorLockMode CursorLockMode { get; set; }

	public Vector2 MouseLockedPosition { get; set; }

	public bool MouseLockedInPlace
	{
		get
		{
			return _mouseLockedInPlace;
		}
		set
		{
			_mouseLockedInPlace = value;
			if (_mouseLockedInPlace)
			{
				MouseLockedPosition = Mouse.current.position.ReadValue();
			}
		}
	}

	private void Start()
	{
		_cursorSetting = Settings.Get<Cursors>();
	}

	private void Awake()
	{
		Instance = this;
	}

	private void LateUpdate()
	{
		if (PlayerManager.Instance.HybridPlayer1.UIManager.HasWindowForcingCursorToBeVisibleAndUnlocked())
		{
			CursorIsVisible = true;
			CursorLockMode = CursorLockMode.None;
			MouseLockedInPlace = false;
		}
		UpdateLocking();
		Cursor.visible = CursorIsVisible;
		Cursor.lockState = CursorLockMode;
		if (CurrentCursorGUID != _lastCursorGUID)
		{
			CursorItem cursorByGUID = _cursorSetting.GetCursorByGUID(CurrentCursorGUID);
			Cursor.SetCursor(AssetManager.Instance.GetTexture(cursorByGUID.Texture), cursorByGUID.Hotspot, cursorByGUID.CursorMode);
			_lastCursorGUID = CurrentCursorGUID;
		}
		CurrentCursorGUID = _cursorSetting.DefaultCursor;
		CursorIsVisible = true;
		CursorLockMode = CursorLockMode.None;
	}

	public void UpdateLocking()
	{
		if (MouseLockedInPlace)
		{
			CursorIsVisible = false;
			CursorLockMode = CursorLockMode.Locked;
		}
		if (_warpReady)
		{
			Mouse.current.WarpCursorPosition(MouseLockedPosition);
			_warpReady = false;
		}
		if (_previousLock != MouseLockedInPlace)
		{
			if (_previousLock)
			{
				_warpReady = true;
				CursorIsVisible = false;
			}
			_previousLock = _mouseLockedInPlace;
		}
	}
}
