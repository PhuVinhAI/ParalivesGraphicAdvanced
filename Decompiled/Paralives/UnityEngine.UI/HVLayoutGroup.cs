namespace UnityEngine.UI;

[AddComponentMenu("Layout/HV Layout Group", 153)]
public class HVLayoutGroup : HorizontalOrVerticalLayoutGroup
{
	[SerializeField]
	protected bool m_IsVertical = true;

	public bool isVertical
	{
		get
		{
			return m_IsVertical;
		}
		set
		{
			SetProperty(ref m_IsVertical, value);
		}
	}

	protected HVLayoutGroup()
	{
	}

	public override void CalculateLayoutInputHorizontal()
	{
		base.CalculateLayoutInputHorizontal();
		CalcAlongAxis(0, m_IsVertical);
	}

	public override void CalculateLayoutInputVertical()
	{
		CalcAlongAxis(1, m_IsVertical);
	}

	public override void SetLayoutHorizontal()
	{
		SetChildrenAlongAxis(0, m_IsVertical);
	}

	public override void SetLayoutVertical()
	{
		SetChildrenAlongAxis(1, m_IsVertical);
	}
}
