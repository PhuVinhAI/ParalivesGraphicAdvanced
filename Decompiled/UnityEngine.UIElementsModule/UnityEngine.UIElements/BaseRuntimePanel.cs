using System;
using UnityEngine.UIElements.UIR;

namespace UnityEngine.UIElements;

internal abstract class BaseRuntimePanel(ScriptableObject ownerObject, EventDispatcher dispatcher = null) : Panel(ownerObject, ContextType.Player, dispatcher), IRuntimePanel
{
	private Shader m_StandardWorldSpaceShader;

	internal RenderTexture targetTexture = null;

	internal Matrix4x4 panelToWorld = Matrix4x4.identity;

	internal static readonly Func<Vector2, Vector2> DefaultScreenToPanelSpace = (Vector2 p) => p;

	private Func<Vector2, Vector2> m_ScreenToPanelSpace = DefaultScreenToPanelSpace;

	internal override Shader standardWorldSpaceShader
	{
		get
		{
			return m_StandardWorldSpaceShader;
		}
		set
		{
			if (m_StandardWorldSpaceShader != value)
			{
				m_StandardWorldSpaceShader = value;
				InvokeStandardWorldSpaceShaderChanged();
			}
		}
	}

	internal bool drawToCameras
	{
		get
		{
			UIRRepaintUpdater obj = GetUpdater(VisualTreeUpdatePhase.Repaint) as UIRRepaintUpdater;
			return obj != null && obj.renderChain?.drawInCameras == true;
		}
		set
		{
			RenderChain renderChain = (GetUpdater(VisualTreeUpdatePhase.Repaint) as UIRRepaintUpdater)?.renderChain;
			if (renderChain != null)
			{
				renderChain.drawInCameras = value;
			}
		}
	}

	public Func<Vector2, Vector2> screenToPanelSpace
	{
		get
		{
			return m_ScreenToPanelSpace;
		}
		set
		{
			m_ScreenToPanelSpace = value ?? DefaultScreenToPanelSpace;
		}
	}

	public override void Repaint(Event e)
	{
		if (targetTexture == null)
		{
			RenderTexture active = RenderTexture.active;
			int num = ((active != null) ? active.width : Screen.width);
			int num2 = ((active != null) ? active.height : Screen.height);
			GL.Viewport(new Rect(0f, 0f, num, num2));
			base.clearFlags = PanelClearFlags.Depth;
			base.Repaint(e);
		}
		else
		{
			RenderTexture active2 = RenderTexture.active;
			RenderTexture.active = targetTexture;
			base.clearFlags = PanelClearFlags.All;
			base.Repaint(e);
			RenderTexture.active = active2;
		}
	}

	internal Vector2 ScreenToPanel(Vector2 screen)
	{
		return screenToPanelSpace(screen) / base.scale;
	}
}
