using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UIThoughtBubbles : UIWindow
{
	[Header("References")]
	public UIList ThoughtBubblesList;

	private List<ThoughtBubbleData> _thoughtBubbles = new List<ThoughtBubbleData>();

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		ThoughtBubbles thoughtBubbles = Settings.Get<ThoughtBubbles>();
		int index = 0;
		HybridCamera hybridCamera = base.PlayerOwnerOrDefault.HybridCamera;
		Camera camera = hybridCamera.Camera;
		foreach (ThoughtBubbleData thoughtBubble in _thoughtBubbles)
		{
			Vector3 vector = Vector3.zero;
			if (thoughtBubble.CharacterGUID != 0L)
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(thoughtBubble.CharacterGUID);
				if (characterByGUID != null)
				{
					vector = characterByGUID.Data.Position + new Vector3(0f, CharacterHeightManager.Instance.GetHeight(thoughtBubble.CharacterGUID) + thoughtBubbles.Offset, 0f);
				}
			}
			else if (thoughtBubble.Item != null)
			{
				vector = thoughtBubble.Item.transform.position + new Vector3(0f, thoughtBubble.Item.CubeTransform.FinalSize.y + thoughtBubbles.Offset, 0f);
			}
			if (vector != Vector3.zero && Vector3.Distance(vector, hybridCamera.FreeCamera.LookTarget.position) > Mathf.Lerp(thoughtBubbles.VisibleAtDistanceOfCameraLookTarget.x, thoughtBubbles.VisibleAtDistanceOfCameraLookTarget.y, hybridCamera.FreeCamera.DistanceRatio))
			{
				continue;
			}
			Vector3 uIPosition = camera.WorldToViewportPoint(vector);
			if (!(uIPosition.z <= 0f) && !(uIPosition.x < 0f) && !(uIPosition.x > 1f) && !(uIPosition.y < 0f) && !(uIPosition.y > 1f))
			{
				UIThoughtBubblesItem itemAtIndex = ThoughtBubblesList.GetItemAtIndex<UIThoughtBubblesItem>(index++);
				ThoughtBubble bubbleByGUID = thoughtBubbles.GetBubbleByGUID(thoughtBubble.BubbleGUID);
				if (bubbleByGUID != null)
				{
					itemAtIndex.SetUIPosition(uIPosition);
					itemAtIndex.ThoughtBubbleImage.sprite = AssetManager.Instance.GetSprite(bubbleByGUID.Sprite);
				}
			}
		}
		ThoughtBubblesList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		for (int num = _thoughtBubbles.Count - 1; num >= 0; num--)
		{
			if (Time.frameCount > _thoughtBubbles[num].FrameAddedAt + 2)
			{
				_thoughtBubbles.RemoveAt(num);
			}
		}
	}

	public void AddThoughtBubble(ulong characterGUID, ItemObjectRoot item, ulong bubbleType)
	{
		foreach (ThoughtBubbleData thoughtBubble in _thoughtBubbles)
		{
			if (thoughtBubble.CharacterGUID == characterGUID && thoughtBubble.Item == item && thoughtBubble.BubbleGUID == bubbleType)
			{
				thoughtBubble.FrameAddedAt = Time.frameCount;
				return;
			}
			if (thoughtBubble.CharacterGUID == characterGUID && thoughtBubble.Item == item && thoughtBubble.BubbleGUID != bubbleType)
			{
				return;
			}
		}
		_thoughtBubbles.Add(new ThoughtBubbleData
		{
			CharacterGUID = characterGUID,
			Item = item,
			BubbleGUID = bubbleType,
			FrameAddedAt = Time.frameCount
		});
	}
}
