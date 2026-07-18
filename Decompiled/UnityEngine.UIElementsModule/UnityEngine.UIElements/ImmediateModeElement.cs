using System;

namespace UnityEngine.UIElements;

public abstract class ImmediateModeElement : VisualElement
{
	private bool m_CullingEnabled = false;

	public bool cullingEnabled
	{
		get
		{
			return m_CullingEnabled;
		}
		set
		{
			m_CullingEnabled = value;
			IncrementVersion(VersionChangeType.Repaint);
		}
	}

	public ImmediateModeElement()
	{
		base.generateVisualContent = (Action<MeshGenerationContext>)Delegate.Combine(base.generateVisualContent, new Action<MeshGenerationContext>(OnGenerateVisualContent));
	}

	private void OnGenerateVisualContent(MeshGenerationContext mgc)
	{
		mgc.painter.DrawImmediate(ImmediateRepaint, cullingEnabled);
	}

	protected abstract void ImmediateRepaint();
}
