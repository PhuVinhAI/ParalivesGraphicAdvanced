using UnityEngine;

namespace TriLibCore.Fbx;

public class FBXNodeAttribute : FBXObject
{
	private FBXNode _node;

	public FBXNodeAttribute(FBXDocument document, FBXNode fbxNode, long objectId, string name, string objectClass)
		: base(document, name, objectId, objectClass)
	{
		_node = fbxNode;
		base.ObjectType = FBXObjectType.NodeAttribute;
		if (objectId > -1)
		{
			LoadDefinition();
		}
	}

	public void ApplyNodeAttributes(FBXLight fbxLight, FBXProcessor processor)
	{
		if (_node.Valid)
		{
			if (base.Document.NodeAttributeDefinition != null)
			{
				ApplyNodeAttributesInternal(base.Document.NodeAttributeDefinition._node.GetNodeByName(processor.PropertiesName));
			}
			ApplyNodeAttributesInternal(_node.GetNodeByName(processor.PropertiesName));
		}
		void ApplyNodeAttributesInternal(FBXNode properties)
		{
			if (properties.NodesCount > 0)
			{
				foreach (FBXNode item in properties)
				{
					FBXProperties properties2 = item.Properties;
					switch (properties2.GetStringValue(0))
					{
					case "Color":
					{
						FBXLight fBXLight5 = fbxLight;
						properties2 = item.Properties;
						fBXLight5.Color = properties2.GetColorValue(4);
						break;
					}
					case "LightType":
						properties2 = item.Properties;
						switch ((FBXLight.EType)properties2.GetIntValue(4))
						{
						case FBXLight.EType.ePoint:
							fbxLight.LightType = LightType.Point;
							break;
						case FBXLight.EType.eDirectional:
							fbxLight.LightType = LightType.Directional;
							break;
						case FBXLight.EType.eSpot:
							fbxLight.LightType = LightType.Spot;
							break;
						case FBXLight.EType.eArea:
							fbxLight.LightType = LightType.Area;
							break;
						}
						break;
					case "Intensity":
					{
						FBXLight fBXLight4 = fbxLight;
						properties2 = item.Properties;
						fBXLight4.Intensity = properties2.GetFloatValue(4) / 100f;
						break;
					}
					case "InnerAngle":
					{
						FBXLight fBXLight3 = fbxLight;
						properties2 = item.Properties;
						fBXLight3.InnerSpotAngle = properties2.GetFloatValue(4);
						break;
					}
					case "OuterAngle":
					{
						FBXLight fBXLight2 = fbxLight;
						properties2 = item.Properties;
						fBXLight2.OuterSpotAngle = properties2.GetFloatValue(4);
						break;
					}
					case "AreaLightShape":
						properties2 = item.Properties;
						switch ((FBXLight.EAreaLightShape)properties2.GetIntValue(4))
						{
						case FBXLight.EAreaLightShape.eRectangle:
							fbxLight.LightType = LightType.Area;
							break;
						case FBXLight.EAreaLightShape.eSphere:
							fbxLight.LightType = LightType.Disc;
							break;
						}
						break;
					case "FarAttenuationEnd":
					{
						FBXLight fBXLight = fbxLight;
						properties2 = item.Properties;
						fBXLight.Range = properties2.GetFloatValue(4);
						break;
					}
					}
				}
			}
		}
	}

	public void ApplyNodeAttributes(FBXCamera fbxCamera, FBXProcessor processor)
	{
		if (_node.Valid)
		{
			if (base.Document.NodeAttributeDefinition != null)
			{
				ApplyNodeAttributesInternal(base.Document.NodeAttributeDefinition._node.GetNodeByName(processor.PropertiesName));
			}
			ApplyNodeAttributesInternal(_node.GetNodeByName(processor.PropertiesName));
		}
		void ApplyNodeAttributesInternal(FBXNode properties)
		{
			if (properties.NodesCount > 0)
			{
				foreach (FBXNode item in properties)
				{
					FBXProperties properties2 = item.Properties;
					switch (properties2.GetStringValue(0))
					{
					case "AspectRatioMode":
					{
						FBXCamera fBXCamera14 = fbxCamera;
						properties2 = item.Properties;
						fBXCamera14.AspectRatioMode = (FBXCamera.EAspectRatioMode)properties2.GetIntValue(4);
						break;
					}
					case "AspectWidth":
					{
						FBXCamera fBXCamera13 = fbxCamera;
						properties2 = item.Properties;
						fBXCamera13.AspectWidth = properties2.GetFloatValue(4);
						break;
					}
					case "AspectHeight":
					{
						FBXCamera fBXCamera12 = fbxCamera;
						properties2 = item.Properties;
						fBXCamera12.AspectHeight = properties2.GetFloatValue(4);
						break;
					}
					case "Position":
					{
						properties2 = item.Properties;
						Vector3 vector3Value3 = properties2.GetVector3Value(4);
						fbxCamera.Position = vector3Value3;
						break;
					}
					case "UpVector":
					{
						properties2 = item.Properties;
						Vector3 vector3Value2 = properties2.GetVector3Value(4);
						fbxCamera.UpVector = vector3Value2;
						break;
					}
					case "InterestPosition":
					{
						properties2 = item.Properties;
						Vector3 vector3Value = properties2.GetVector3Value(4);
						fbxCamera.InterestPosition = vector3Value;
						break;
					}
					case "NearPlane":
					{
						FBXCamera fBXCamera11 = fbxCamera;
						properties2 = item.Properties;
						fBXCamera11.NearClipPlane = properties2.GetFloatValue(4);
						break;
					}
					case "FarPlane":
					{
						FBXCamera fBXCamera10 = fbxCamera;
						properties2 = item.Properties;
						fBXCamera10.FarClipPlane = properties2.GetFloatValue(4);
						break;
					}
					case "BackgroundColor":
					{
						FBXCamera fBXCamera9 = fbxCamera;
						properties2 = item.Properties;
						fBXCamera9.BackgroundColor = properties2.GetColorValue(4);
						break;
					}
					case "FieldOfViewX":
					{
						FBXCamera fBXCamera8 = fbxCamera;
						properties2 = item.Properties;
						fBXCamera8.FieldOfViewX = properties2.GetFloatValue(4);
						break;
					}
					case "FieldOfViewY":
					{
						FBXCamera fBXCamera7 = fbxCamera;
						properties2 = item.Properties;
						fBXCamera7.FieldOfViewY = properties2.GetFloatValue(4);
						break;
					}
					case "FieldOfView":
					{
						FBXCamera fBXCamera6 = fbxCamera;
						properties2 = item.Properties;
						fBXCamera6.FieldOfViewDefault = properties2.GetFloatValue(4);
						break;
					}
					case "CameraProjectionType":
					{
						properties2 = item.Properties;
						FBXCamera.EProjectionType intValue2 = (FBXCamera.EProjectionType)properties2.GetIntValue(4);
						fbxCamera.Ortographic = intValue2 == FBXCamera.EProjectionType.eOrthogonal;
						break;
					}
					case "OrthoZoom":
					{
						FBXCamera fBXCamera5 = fbxCamera;
						properties2 = item.Properties;
						fBXCamera5.OrtographicSize = properties2.GetFloatValue(4);
						break;
					}
					case "ApertureMode":
					{
						properties2 = item.Properties;
						FBXCamera.EApertureMode intValue = (FBXCamera.EApertureMode)properties2.GetIntValue(4);
						fbxCamera.ApertureMode = intValue;
						switch (intValue)
						{
						case FBXCamera.EApertureMode.eHorizontal:
							fbxCamera.FieldOfViewAxis = Camera.FieldOfViewAxis.Horizontal;
							break;
						case FBXCamera.EApertureMode.eVertical:
							fbxCamera.FieldOfViewAxis = Camera.FieldOfViewAxis.Vertical;
							break;
						}
						break;
					}
					case "ViewCameraToLookAt":
					{
						FBXCamera fBXCamera4 = fbxCamera;
						properties2 = item.Properties;
						fBXCamera4.ViewCameraToLookAt = properties2.GetIntValue(4) > 0;
						break;
					}
					case "Roll":
					{
						FBXCamera fBXCamera3 = fbxCamera;
						properties2 = item.Properties;
						fBXCamera3.Roll = properties2.GetFloatValue(4);
						break;
					}
					case "FocalLength":
					{
						FBXCamera fBXCamera2 = fbxCamera;
						properties2 = item.Properties;
						fBXCamera2.FocalLength = properties2.GetFloatValue(4);
						break;
					}
					case "GateFit":
						properties2 = item.Properties;
						switch ((FBXCamera.EGateFit)properties2.GetIntValue(4))
						{
						case FBXCamera.EGateFit.eFitNone:
							fbxCamera.GateFitMode = Camera.GateFitMode.None;
							break;
						case FBXCamera.EGateFit.eFitVertical:
							fbxCamera.GateFitMode = Camera.GateFitMode.Vertical;
							break;
						case FBXCamera.EGateFit.eFitHorizontal:
							fbxCamera.GateFitMode = Camera.GateFitMode.Horizontal;
							break;
						case FBXCamera.EGateFit.eFitFill:
							fbxCamera.GateFitMode = Camera.GateFitMode.Fill;
							break;
						case FBXCamera.EGateFit.eFitOverscan:
							fbxCamera.GateFitMode = Camera.GateFitMode.Overscan;
							break;
						}
						break;
					case "PixelAspectRatio":
					{
						FBXCamera fBXCamera = fbxCamera;
						properties2 = item.Properties;
						fBXCamera.PixelAspectRatio = properties2.GetFloatValue(4);
						break;
					}
					}
				}
			}
		}
	}
}
