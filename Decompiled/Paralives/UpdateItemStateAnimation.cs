using Paralives.UIAnimations;
using UnityEngine;

public class UpdateItemStateAnimation : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		ItemManager instance = ItemManager.Instance;
		foreach (ItemStateAnimationData updateItemStateAnimation in instance.UpdateItemStateAnimations)
		{
			if (updateItemStateAnimation.TargetObjectCubeTransform == null || !updateItemStateAnimation.TargetObjectCubeTransform.transform.parent.gameObject.activeInHierarchy)
			{
				instance.ItemStateAnimationToRemove.Add(updateItemStateAnimation);
			}
			else
			{
				if (player.ItemInPlacement != null && updateItemStateAnimation.Root == player.ItemInPlacement.Item && updateItemStateAnimation.Time <= 0f)
				{
					continue;
				}
				if (updateItemStateAnimation.Time < updateItemStateAnimation.Duration)
				{
					float num = 1f;
					if (updateItemStateAnimation.Duration > 0f)
					{
						num = updateItemStateAnimation.Time / updateItemStateAnimation.Duration;
					}
					if (!updateItemStateAnimation.IsStart)
					{
						num = 1f - num;
					}
					updateItemStateAnimation.CurrentVectorAnimationSpeed = updateItemStateAnimation.TargetVectorAnimationSpeed * AnimationEasing.CalculateEasing(updateItemStateAnimation.EaseType, 0f, 1f, num);
					updateItemStateAnimation.Time += Time.deltaTime;
				}
				if (updateItemStateAnimation.Time >= updateItemStateAnimation.Duration)
				{
					updateItemStateAnimation.Time = updateItemStateAnimation.Duration;
					updateItemStateAnimation.CurrentVectorAnimationSpeed = updateItemStateAnimation.TargetVectorAnimationSpeed;
				}
				if (!updateItemStateAnimation.IsStart && updateItemStateAnimation.Time >= updateItemStateAnimation.Duration)
				{
					instance.ItemStateAnimationToRemove.Add(updateItemStateAnimation);
				}
				ItemCubeTransform targetObjectCubeTransform = updateItemStateAnimation.TargetObjectCubeTransform;
				switch (updateItemStateAnimation.TransformType)
				{
				case TransformType.Rotation:
					targetObjectCubeTransform.LocalRotation += Time.deltaTime * 100f * updateItemStateAnimation.CurrentVectorAnimationSpeed;
					ModuloVector(ref targetObjectCubeTransform.LocalRotation, 360f);
					break;
				}
				ItemManager.Instance.DirtyCubeTransforms.AddUnique(targetObjectCubeTransform);
			}
		}
		foreach (ItemStateAnimationData item in instance.ItemStateAnimationToRemove)
		{
			instance.UpdateItemStateAnimations.Remove(item);
		}
		instance.ItemStateAnimationToRemove.Clear();
	}

	private void ModuloVector(ref Vector3 vector, float clampValue)
	{
		vector.x %= clampValue;
		vector.y %= clampValue;
		vector.z %= clampValue;
	}

	private bool CheckVectorSize(Vector3 vector, Vector3 otherVector, ComparaisonOperator comparaisonOperator)
	{
		if (!ComparaisonService.Compare(comparaisonOperator, vector.x, otherVector.x) && !ComparaisonService.Compare(comparaisonOperator, vector.y, otherVector.y))
		{
			return ComparaisonService.Compare(comparaisonOperator, vector.z, otherVector.z);
		}
		return true;
	}
}
