using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ParaButtonAnimationColor : ParaButtonAnimationBase
{
	public Image Target;

	public TextMeshProUGUI TargetLabel;

	public Color ColorStateActive;

	public Color ColorStateInactive;

	[Header("Extra Settings")]
	public Color ColorStateDisabled;

	private bool _hasTarget;

	private bool _hasLabel;

	private int _previousState = -1;

	private int _previousInteractable = -1;

	private void Start()
	{
		_hasTarget = Target != null;
		_hasLabel = TargetLabel != null;
	}

	private void LateUpdate()
	{
		bool isStateActive = base.IsStateActive;
		if (!(_previousState == 1 && isStateActive) && (_previousState != 0 || isStateActive || _previousInteractable != 1 || !base.Interactable) && (_previousInteractable != 0 || base.Interactable))
		{
			Color color = (isStateActive ? ColorStateActive : ColorStateInactive);
			if (!base.Interactable)
			{
				color = ColorStateDisabled;
			}
			if (_hasTarget)
			{
				Target.color = color;
			}
			if (_hasLabel)
			{
				TargetLabel.color = color;
			}
			_previousInteractable = (base.Interactable ? 1 : 0);
			_previousState = (isStateActive ? 1 : 0);
		}
	}
}
