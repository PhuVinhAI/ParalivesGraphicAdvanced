using System;
using System.Runtime.InteropServices;
using TriLibCore.Utils;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace TriLibCore.Gltf.Draco;

public class DracoMeshLoader
{
	private enum DataType
	{
		DT_INVALID,
		DT_INT8,
		DT_UINT8,
		DT_INT16,
		DT_UINT16,
		DT_INT32,
		DT_UINT32,
		DT_INT64,
		DT_UINT64,
		DT_FLOAT32,
		DT_FLOAT64,
		DT_BOOL
	}

	private enum AttributeType
	{
		INVALID = -1,
		POSITION,
		NORMAL,
		COLOR,
		TEX_COORD,
		GENERIC
	}

	public struct DracoData
	{
		public int dataType;

		public IntPtr data;
	}

	public struct DracoAttribute
	{
		public int attributeType;

		public int dataType;

		public int numComponents;

		public int uniqueId;
	}

	public struct DracoMesh
	{
		public int numFaces;

		public int numVertices;

		public int numAttributes;
	}

	[DllImport("dracodec_unity")]
	private unsafe static extern void ReleaseDracoMesh(DracoMesh** mesh);

	[DllImport("dracodec_unity")]
	private unsafe static extern void ReleaseDracoAttribute(DracoAttribute** attr);

	[DllImport("dracodec_unity")]
	private unsafe static extern void ReleaseDracoData(DracoData** data);

	[DllImport("dracodec_unity")]
	private unsafe static extern int DecodeDracoMesh(byte[] buffer, int length, DracoMesh** mesh);

	[DllImport("dracodec_unity")]
	private unsafe static extern bool GetAttribute(DracoMesh* mesh, int index, DracoAttribute** attr);

	[DllImport("dracodec_unity")]
	private unsafe static extern bool GetAttributeByType(DracoMesh* mesh, AttributeType type, int index, DracoAttribute** attr);

	[DllImport("dracodec_unity")]
	private unsafe static extern bool GetAttributeByUniqueId(DracoMesh* mesh, int unique_id, DracoAttribute** attr);

	[DllImport("dracodec_unity")]
	private unsafe static extern bool GetMeshIndices(DracoMesh* mesh, DracoData** indices);

	[DllImport("dracodec_unity")]
	private unsafe static extern bool GetAttributeData(DracoMesh* mesh, DracoAttribute* attr, DracoData** data);

	public unsafe GltfTempGeometryGroup CreateUnityMesh(DracoMesh* dracoMesh)
	{
		_ = *dracoMesh;
		int[] array = new int[dracoMesh->numFaces * 3];
		Vector3[] array2 = new Vector3[dracoMesh->numVertices];
		Vector2[] array3 = null;
		Vector3[] array4 = null;
		Color[] array5 = null;
		DracoData* ptr = default(DracoData*);
		GetMeshIndices(dracoMesh, &ptr);
		int num = DataTypeSize((DataType)ptr->dataType);
		int* source = (int*)(void*)ptr->data;
		UnsafeUtility.MemCpy(UnsafeUtility.AddressOf(ref array[0]), source, array.Length * num);
		ReleaseDracoData(&ptr);
		DracoAttribute* ptr2 = null;
		GetAttributeByType(dracoMesh, AttributeType.POSITION, 0, &ptr2);
		DracoData* ptr3 = null;
		GetAttributeData(dracoMesh, ptr2, &ptr3);
		num = DataTypeSize((DataType)ptr3->dataType) * ptr2->numComponents;
		UnsafeUtility.MemCpy(UnsafeUtility.AddressOf(ref array2[0]), (void*)ptr3->data, dracoMesh->numVertices * num);
		ReleaseDracoData(&ptr3);
		ReleaseDracoAttribute(&ptr2);
		if (GetAttributeByType(dracoMesh, AttributeType.NORMAL, 0, &ptr2))
		{
			DracoData* ptr4 = null;
			if (GetAttributeData(dracoMesh, ptr2, &ptr4))
			{
				num = DataTypeSize((DataType)ptr4->dataType) * ptr2->numComponents;
				array4 = new Vector3[dracoMesh->numVertices];
				UnsafeUtility.MemCpy(UnsafeUtility.AddressOf(ref array4[0]), (void*)ptr4->data, dracoMesh->numVertices * num);
				Debug.Log("Decoded mesh normals.");
				ReleaseDracoData(&ptr4);
				ReleaseDracoAttribute(&ptr2);
			}
		}
		if (GetAttributeByType(dracoMesh, AttributeType.TEX_COORD, 0, &ptr2))
		{
			DracoData* ptr5 = null;
			if (GetAttributeData(dracoMesh, ptr2, &ptr5))
			{
				num = DataTypeSize((DataType)ptr5->dataType) * ptr2->numComponents;
				array3 = new Vector2[dracoMesh->numVertices];
				UnsafeUtility.MemCpy(UnsafeUtility.AddressOf(ref array3[0]), (void*)ptr5->data, dracoMesh->numVertices * num);
				Debug.Log("Decoded mesh texcoords.");
				ReleaseDracoData(&ptr5);
				ReleaseDracoAttribute(&ptr2);
			}
		}
		if (GetAttributeByType(dracoMesh, AttributeType.COLOR, 0, &ptr2))
		{
			DracoData* ptr6 = null;
			if (GetAttributeData(dracoMesh, ptr2, &ptr6))
			{
				num = DataTypeSize((DataType)ptr6->dataType) * ptr2->numComponents;
				array5 = new Color[dracoMesh->numVertices];
				UnsafeUtility.MemCpy(UnsafeUtility.AddressOf(ref array5[0]), (void*)ptr6->data, dracoMesh->numVertices * num);
				Debug.Log("Decoded mesh colors.");
				ReleaseDracoData(&ptr6);
				ReleaseDracoAttribute(&ptr2);
			}
		}
		if (GetAttributeByType(dracoMesh, AttributeType.GENERIC, 0, &ptr2))
		{
			DracoData* ptr7 = null;
			if (GetAttributeData(dracoMesh, ptr2, &ptr7))
			{
				num = DataTypeSize((DataType)ptr7->dataType) * ptr2->numComponents;
				UnsafeUtility.MemCpy(UnsafeUtility.AddressOf(ref (new byte[dracoMesh->numVertices * num])[0]), (void*)ptr7->data, dracoMesh->numVertices * num);
				Debug.Log("Decoded mesh generic data.");
				ReleaseDracoData(&ptr7);
				ReleaseDracoAttribute(&ptr2);
			}
		}
		GltfTempGeometryGroup gltfTempGeometryGroup = new GltfTempGeometryGroup();
		for (int i = 0; i < array2.Length; i++)
		{
			Vector3 value = array2[i];
			value = RightHandToLeftHandConverter.ConvertVector(value);
			array2[i] = value;
		}
		gltfTempGeometryGroup.Vertices = array2;
		Array.Reverse((Array)array);
		gltfTempGeometryGroup.IndicesList = array;
		if (array3 != null)
		{
			for (int j = 0; j < array3.Length; j++)
			{
				Vector2 vector = array3[j];
				vector.y = 1f - vector.y;
				array3[j] = vector;
			}
			gltfTempGeometryGroup.UVsList = array3;
		}
		if (array4 != null)
		{
			for (int k = 0; k < array4.Length; k++)
			{
				Vector3 value2 = array4[k];
				value2 = RightHandToLeftHandConverter.ConvertVector(value2);
				array4[k] = value2;
			}
			gltfTempGeometryGroup.NormalsList = array4;
		}
		if (array5 != null)
		{
			gltfTempGeometryGroup.ColorsList = array5;
		}
		return gltfTempGeometryGroup;
	}

	private int DataTypeSize(DataType dt)
	{
		switch (dt)
		{
		case DataType.DT_INT8:
		case DataType.DT_UINT8:
			return 1;
		case DataType.DT_INT16:
		case DataType.DT_UINT16:
			return 2;
		case DataType.DT_INT32:
		case DataType.DT_UINT32:
			return 4;
		case DataType.DT_INT64:
		case DataType.DT_UINT64:
			return 8;
		case DataType.DT_FLOAT32:
			return 4;
		case DataType.DT_FLOAT64:
			return 8;
		case DataType.DT_BOOL:
			return 1;
		default:
			return -1;
		}
	}

	public unsafe int ConvertDracoMeshToGltfGeometryGroup(byte[] encodedData, out GltfTempGeometryGroup geometryGroup)
	{
		DracoMesh* ptr = null;
		if (DecodeDracoMesh(encodedData, encodedData.Length, &ptr) <= 0)
		{
			geometryGroup = null;
			return -1;
		}
		geometryGroup = CreateUnityMesh(ptr);
		int numFaces = ptr->numFaces;
		ReleaseDracoMesh(&ptr);
		return numFaces;
	}

	public static GltfTempGeometryGroup DracoDecompressorCallback(byte[] encodedData)
	{
		new DracoMeshLoader().ConvertDracoMeshToGltfGeometryGroup(encodedData, out var geometryGroup);
		return geometryGroup;
	}
}
