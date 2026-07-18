using System.Collections.Generic;
using UnityEngine;

public class MoldingObject : MonoBehaviour
{
	public SegmentWallSectionObject WallSection;

	public List<MoldingObjectRenderer> Visuals = new List<MoldingObjectRenderer>();

	public MoldingData Data;
}
