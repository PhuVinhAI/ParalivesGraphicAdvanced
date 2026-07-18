using UnityEngine;

public class NodeSegmentZoneBaseObject : MonoBehaviour
{
	public int Layer;

	public int Cluster = -1;

	public bool IsSnappable;

	public float PlacementTime;

	public int PlacementPlayer = -1;

	public int PlacedAtHeight;

	private ulong _lotPlacedOnGUID;

	private Transform _transform;

	private int _instanceID;

	public virtual SegmentTypes SegmentType => SegmentTypes.Null;

	public int InstanceID
	{
		get
		{
			return _instanceID;
		}
		set
		{
			string[] array = base.gameObject.name.Split('_');
			base.gameObject.name = array[0] + "_" + value;
			_instanceID = value;
		}
	}

	public bool InvisibleBecauseOfLayers { get; set; }

	public bool InvisibleBecauseOfCamera { get; set; }

	public bool InvisibleBecauseOfWallMode { get; set; }

	public bool InvisibleBecauseOfLotLoading { get; set; }

	public int CameraVisibilityBitmask { get; set; }

	public ulong LotPlacedOnGUID
	{
		get
		{
			return _lotPlacedOnGUID;
		}
		set
		{
			if (SegmentType != SegmentTypes.LotPerimeter)
			{
				_lotPlacedOnGUID = value;
			}
		}
	}

	public ulong GlobalLotPlacedOnGUID { get; set; }

	public bool IsSpecialLot { get; set; }

	public Vector3 Position
	{
		get
		{
			return _transform.localPosition;
		}
		set
		{
			_transform.localPosition = value;
		}
	}

	private void Awake()
	{
		_transform = base.transform;
	}
}
