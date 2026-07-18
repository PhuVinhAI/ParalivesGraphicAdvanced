using System;

namespace UnityEngine.UIElements.UIR;

internal class RenderChainCommand : PoolItem
{
	internal VisualElement owner;

	internal RenderChainCommand prev;

	internal RenderChainCommand next;

	internal bool closing;

	internal CommandType type;

	internal State state;

	internal MeshHandle mesh;

	internal int indexOffset;

	internal int indexCount;

	internal Action callback;

	internal void Reset()
	{
		owner = null;
		prev = (next = null);
		closing = false;
		type = CommandType.Draw;
		state = default(State);
		mesh = null;
		indexOffset = (indexCount = 0);
		callback = null;
	}

	internal void ExecuteNonDrawMesh(DrawParams drawParams, float pixelsPerPoint, ref Exception immediateException)
	{
		switch (type)
		{
		case CommandType.ImmediateCull:
			if (!RectPointsToPixelsAndFlipYAxis(owner.worldBound, pixelsPerPoint).Overlaps(Utility.GetActiveViewport()))
			{
				break;
			}
			goto case CommandType.Immediate;
		case CommandType.Immediate:
		{
			if (immediateException != null)
			{
				break;
			}
			Matrix4x4 unityProjectionMatrix = Utility.GetUnityProjectionMatrix();
			bool flag = drawParams.scissor.Count > 1;
			if (flag)
			{
				Utility.DisableScissor();
			}
			Utility.ProfileImmediateRendererBegin();
			try
			{
				using (new GUIClip.ParentClipScope(owner.worldTransform, owner.worldClip))
				{
					callback();
				}
			}
			catch (Exception ex)
			{
				immediateException = ex;
			}
			GL.modelview = drawParams.view.Peek().transform;
			GL.LoadProjectionMatrix(unityProjectionMatrix);
			Utility.ProfileImmediateRendererEnd();
			if (flag)
			{
				Utility.SetScissorRect(RectPointsToPixelsAndFlipYAxis(drawParams.scissor.Peek(), pixelsPerPoint));
			}
			break;
		}
		case CommandType.PushView:
		{
			VisualElement parent = owner.hierarchy.parent;
			Vector4 clipRect = ((parent == null) ? UIRUtility.ToVector4(DrawParams.k_FullNormalizedRect) : RectToClipSpace(parent.worldClip));
			ViewTransform item = new ViewTransform
			{
				transform = owner.worldTransform,
				clipRect = clipRect
			};
			drawParams.view.Push(item);
			GL.modelview = item.transform;
			break;
		}
		case CommandType.PopView:
			drawParams.view.Pop();
			GL.modelview = drawParams.view.Peek().transform;
			break;
		case CommandType.PushScissor:
		{
			Rect rect2 = CombineScissorRects(owner.worldClip, drawParams.scissor.Peek());
			drawParams.scissor.Push(rect2);
			Utility.SetScissorRect(RectPointsToPixelsAndFlipYAxis(rect2, pixelsPerPoint));
			break;
		}
		case CommandType.PopScissor:
		{
			drawParams.scissor.Pop();
			Rect rect = drawParams.scissor.Peek();
			if (rect.x == DrawParams.k_UnlimitedRect.x)
			{
				Utility.DisableScissor();
			}
			else
			{
				Utility.SetScissorRect(RectPointsToPixelsAndFlipYAxis(rect, pixelsPerPoint));
			}
			break;
		}
		}
	}

	private static Vector4 RectToClipSpace(Rect rc)
	{
		Matrix4x4 deviceProjectionMatrix = Utility.GetDeviceProjectionMatrix();
		Vector3 vector = deviceProjectionMatrix.MultiplyPoint(new Vector3(rc.xMin, rc.yMin, 0f));
		Vector3 vector2 = deviceProjectionMatrix.MultiplyPoint(new Vector3(rc.xMax, rc.yMax, 0f));
		return new Vector4(Mathf.Min(vector.x, vector2.x), Mathf.Min(vector.y, vector2.y), Mathf.Max(vector.x, vector2.x), Mathf.Max(vector.y, vector2.y));
	}

	private static Rect CombineScissorRects(Rect r0, Rect r1)
	{
		Rect result = new Rect(0f, 0f, 0f, 0f);
		result.x = Math.Max(r0.x, r1.x);
		result.y = Math.Max(r0.y, r1.y);
		result.xMax = Math.Max(result.x, Math.Min(r0.xMax, r1.xMax));
		result.yMax = Math.Max(result.y, Math.Min(r0.yMax, r1.yMax));
		return result;
	}

	private static RectInt RectPointsToPixelsAndFlipYAxis(Rect rect, float pixelsPerPoint)
	{
		float num = Utility.GetActiveViewport().height;
		RectInt result = new RectInt(0, 0, 0, 0);
		result.x = Mathf.RoundToInt(rect.x * pixelsPerPoint);
		result.y = Mathf.RoundToInt(num - rect.yMax * pixelsPerPoint);
		result.width = Mathf.RoundToInt(rect.width * pixelsPerPoint);
		result.height = Mathf.RoundToInt(rect.height * pixelsPerPoint);
		return result;
	}
}
