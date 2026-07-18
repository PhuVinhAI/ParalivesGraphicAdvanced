using System.Collections.Generic;
using UnityEngine;

public class CurrentConstraintGroup
{
	public ulong Identifier;

	public ulong ConstraintGroupGUID;

	public GameObject RootObject;

	public List<CurrentConstraint> CurrentConstraints = new List<CurrentConstraint>();
}
