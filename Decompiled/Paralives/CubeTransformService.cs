using UnityEngine;

public class CubeTransformService : MonoBehaviour
{
	public static Vector3 GetAnchoredLocalPosition(ItemObject item, ItemCubeTransform cubeTransform)
	{
		Vector3 localPosition = cubeTransform.LocalPosition;
		Vector3 finalSize = cubeTransform.FinalSize;
		Vector3 vector = new Vector3(finalSize.x * (0.5f - cubeTransform.Pivot.x), finalSize.y * (0.5f - cubeTransform.Pivot.y), finalSize.z * (0.5f - cubeTransform.Pivot.z));
		localPosition += vector;
		Transform transform = null;
		if (item.transform.parent != null)
		{
			transform = item.transform.parent;
		}
		if (finalSize.y <= 0.0001f)
		{
			localPosition.y += 0.0001f;
		}
		if (transform == null || transform.GetComponent<ItemCubeTransform>() == null)
		{
			return localPosition;
		}
		Vector3 averageAnchor = GetAverageAnchor(cubeTransform);
		Transform parent = ((transform.parent != null) ? transform.parent : null);
		ItemCubeTransform component = transform.GetComponent<ItemCubeTransform>();
		if (component == null)
		{
			return localPosition;
		}
		Vector3 anchoredSize = GetAnchoredSize(parent, component);
		Vector3 result = new Vector3(anchoredSize.x * (averageAnchor.x - 0.5f), anchoredSize.y * (averageAnchor.y - 0.5f), anchoredSize.z * (averageAnchor.z - 0.5f));
		if (cubeTransform.MinAnchor.x != cubeTransform.MaxAnchor.x)
		{
			result.x -= 0.5f * (cubeTransform.MaxAnchorPos.x - cubeTransform.MinAnchorPos.x);
		}
		else
		{
			result.x += localPosition.x;
		}
		if (cubeTransform.MinAnchor.y != cubeTransform.MaxAnchor.y)
		{
			result.y -= 0.5f * (cubeTransform.MaxAnchorPos.y - cubeTransform.MinAnchorPos.y);
		}
		else
		{
			if (component.Item.Root.IsResizable && component.Item.Root.ResizableAxes[1])
			{
				if (component.Item.Root.IsCeilingItem)
				{
					result.y = anchoredSize.y * (0f - averageAnchor.y);
				}
				else if (component.Item.Root.IsWallItem)
				{
					result.y = anchoredSize.y * averageAnchor.y - component.FinalSize.y / 2f;
				}
				else
				{
					result.y = anchoredSize.y * averageAnchor.y;
				}
			}
			result.y += localPosition.y;
		}
		if (cubeTransform.MinAnchor.z != cubeTransform.MaxAnchor.z)
		{
			result.z -= 0.5f * (cubeTransform.MaxAnchorPos.z - cubeTransform.MinAnchorPos.z);
		}
		else
		{
			result.z += localPosition.z;
		}
		return result;
	}

	public static Vector3 GetAverageAnchor(ItemCubeTransform cubeTransform)
	{
		return 0.5f * (cubeTransform.MinAnchor + cubeTransform.MaxAnchor);
	}

	public static Vector3 GetAnchoredSize(Transform parent, ItemCubeTransform cubeTransform)
	{
		if (cubeTransform == null)
		{
			return Vector3.zero;
		}
		if (parent == null)
		{
			return cubeTransform.Size;
		}
		if (cubeTransform.MinAnchor.x == cubeTransform.MaxAnchor.x && cubeTransform.MinAnchor.y == cubeTransform.MaxAnchor.y && cubeTransform.MinAnchor.z == cubeTransform.MaxAnchor.z)
		{
			return cubeTransform.Size;
		}
		if (cubeTransform.Item.IsRoot())
		{
			return cubeTransform.Size;
		}
		Vector3 zero = Vector3.zero;
		ItemMeshReference component = parent.GetComponent<ItemMeshReference>();
		if (component != null)
		{
			AssetMesh assetMesh = (AssetMesh)AssetManager.Instance.GetAsset(component.AssetMesh);
			if (component.HasMetadataPadding && assetMesh != null)
			{
				zero += new Vector3(assetMesh.PaddingXMin, assetMesh.PaddingYMin, assetMesh.PaddingZMin);
				zero += new Vector3(assetMesh.PaddingXMax, assetMesh.PaddingYMax, assetMesh.PaddingZMax);
			}
			if (component.HasUserPadding)
			{
				zero += component.Item.Root.MeshReferences[component.Item.GUID].CurrentPadding;
			}
		}
		Vector3 anchoredSize = GetAnchoredSize((parent.parent != null) ? parent.parent : null, parent.GetComponent<ItemCubeTransform>());
		if (cubeTransform.MinAnchor.x == cubeTransform.MaxAnchor.x)
		{
			anchoredSize.x = cubeTransform.Size.x;
		}
		else
		{
			anchoredSize.x -= cubeTransform.MinAnchorPos.x + cubeTransform.MaxAnchorPos.x + anchoredSize.x * cubeTransform.MinAnchor.x + anchoredSize.x * (1f - cubeTransform.MaxAnchor.x);
		}
		if (cubeTransform.MinAnchor.y == cubeTransform.MaxAnchor.y)
		{
			anchoredSize.y = cubeTransform.Size.y;
		}
		else
		{
			anchoredSize.y -= cubeTransform.MinAnchorPos.y + cubeTransform.MaxAnchorPos.y + anchoredSize.y * cubeTransform.MinAnchor.y + anchoredSize.y * (1f - cubeTransform.MaxAnchor.y);
		}
		if (cubeTransform.MinAnchor.z == cubeTransform.MaxAnchor.z)
		{
			anchoredSize.z = cubeTransform.Size.z;
		}
		else
		{
			anchoredSize.z -= cubeTransform.MinAnchorPos.z + cubeTransform.MaxAnchorPos.z + anchoredSize.z * cubeTransform.MinAnchor.z + anchoredSize.z * (1f - cubeTransform.MaxAnchor.z);
		}
		return anchoredSize - zero;
	}
}
