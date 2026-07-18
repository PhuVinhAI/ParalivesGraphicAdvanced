using System;
using UnityEngine;

public class UpdateSunbeams : ParaSystemBase
{
	public override void LateUpdate()
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame || PlayerManager.Instance.Players[0].State == GameStates.PrefabEditor)
		{
			return;
		}
		Player player = PlayerManager.Instance.Players[0];
		foreach (ItemObjectSunbeam item in ItemManager.Instance.ItemsThatCanHaveASunbeam)
		{
			bool flag = item.Item.Root.Layer == player.GetLotLayer(item.Item.Root.LotPlacedOnGUID);
			if (flag && item.Sunbeam == null)
			{
				item.Sunbeam = SunbeamManager.Instance.GetNewSunbeam();
				item.Sunbeam.ItemObjectSunbeam = item;
			}
			else if (!flag && item.Sunbeam != null)
			{
				SunbeamManager.Instance.PutBackSunbeamObjectToPool(item.Sunbeam);
				item.Sunbeam = null;
			}
			if (flag)
			{
				SunbeamManagerItem sunbeam = item.Sunbeam;
				float num = 2.35f;
				ItemCubeTransform cubeTransform = item.Item.Root.CubeTransform;
				sunbeam.transform.position = cubeTransform.LocalPosition;
				sunbeam.transform.rotation = cubeTransform.transform.rotation * Quaternion.Euler(0f, 180f, 0f);
				sunbeam.transform.localScale = new Vector3(1f, 1f, num);
				Vector3 forward = sunbeam.transform.forward;
				float num2 = 0f - Vector3.SignedAngle(Vector3.ProjectOnPlane(UpdateStarOrbit.MainLightDirection, sunbeam.transform.up), forward, Vector3.up);
				float x = Mathf.Tan((float)Math.PI / 180f * num2);
				float num3 = 0f - Vector3.SignedAngle(Vector3.ProjectOnPlane(UpdateStarOrbit.MainLightDirection, sunbeam.transform.right), forward, Vector3.forward);
				float num4 = Mathf.Tan((float)Math.PI / 180f * num3);
				sunbeam.Material.SetVector("_Shear", new Vector2(x, num4) * num);
				float value = Vector3.Dot(UpdateStarOrbit.MainLightDirection, forward);
				float num5 = Mathf.InverseLerp(0.2f, 0.25f, value);
				float num6 = 1f - Mathf.InverseLerp(-0.35f, 0f, num4);
				float value2 = Mathf.Min(num5, num6);
				sunbeam.Material.SetFloat("_VisibilityRatio", value2);
				Debug.Log($"alphaSameDirection: {num5}   alphaWhenNotPointingUpward: {num6}  sunAngleY: {num3}   shearY: {num4}");
			}
		}
		for (int i = 0; i < SunbeamManager.Instance.ActiveSunbeams.Count; i++)
		{
			SunbeamManagerItem sunbeamManagerItem = SunbeamManager.Instance.ActiveSunbeams[i];
			if (sunbeamManagerItem.ItemObjectSunbeam == null)
			{
				SunbeamManager.Instance.PutBackSunbeamObjectToPool(sunbeamManagerItem);
				i--;
			}
		}
	}
}
