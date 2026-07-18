using System.Collections.Generic;
using UnityEngine;

public class MoveLotData
{
	public List<ObjectToMove> LotInMovement;

	public Vector3 InitialPosition;

	public Quaternion InitialRotation;

	public int FirstID = -1;

	public int LastID;

	public bool IsPremade;

	public int Cost;
}
