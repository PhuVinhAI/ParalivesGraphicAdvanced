using UnityEngine;
using UnityEngine.EventSystems;

public class SuperRaycastCamera : MonoBehaviour
{
	public static SuperRaycastCamera self;

	[HideInInspector]
	public RaycastHitRenderer hitInfo;

	[HideInInspector]
	public Renderer hovered;

	[HideInInspector]
	public bool hit;

	[HideInInspector]
	public Ray ray;

	[HideInInspector]
	public Vector3 point = Vector3.zero;

	[HideInInspector]
	public Vector3 normal = Vector3.up;

	[HideInInspector]
	public bool movingCamera;

	[HideInInspector]
	public Transform cursor;

	public bool USE_BUMPMAP = true;

	public bool USE_HEIGHT = true;

	[Range(0f, 0.3f)]
	public float HEIGHTMAP_SCALE = 0.025f;

	public LayerMask layerMask = -1;

	public float speedScaleFast = 2.5f;

	public float speedScaleSlow = 0.25f;

	public float rayDistance = 100f;

	public bool drawGizmos = true;

	public bool canMoveCamera = true;

	public bool castRay = true;

	private Camera cam;

	private Vector3 grabPoint;

	private float grabDistance;

	private Vector3 lastMousePos;

	public float maxSpeed = 1f;

	public float defaultPivotDistance = 5f;

	[HideInInspector]
	public Vector3 rayDirection => ray.direction;

	public Vector3 rightNormal => cursor.right;

	public Vector3 upNormal => cursor.up;

	private void Start()
	{
		self = this;
		cam = Camera.main;
		GameObject gameObject = new GameObject();
		gameObject.name = "Super Raycast Camera Cursor";
		cursor = gameObject.transform;
	}

	private void Update()
	{
		EventSystem current = EventSystem.current;
		if (!(current != null) || !current.IsPointerOverGameObject())
		{
			if (castRay)
			{
				Raycast();
			}
			if (canMoveCamera)
			{
				MoveCamera();
			}
		}
	}

	private void OnDrawGizmos()
	{
		if (drawGizmos && Application.isPlaying)
		{
			Gizmos.color = new Color(1f, 1f, 1f, 0.5f);
			Gizmos.DrawSphere(grabPoint, Vector3.Distance(base.transform.position, grabPoint) * 0.05f);
			if (hit)
			{
				float num = Vector3.Distance(base.transform.position, point);
				Gizmos.color = new Color(0f, 0.5f, 1f, 0.5f);
				Gizmos.matrix = Matrix4x4.TRS(point, Quaternion.LookRotation(normal), Vector3.one);
				Gizmos.DrawCube(Vector3.zero, new Vector3(num * 0.05f, num * 0.05f, num * 0.01f));
				Gizmos.matrix = Matrix4x4.identity;
				Bounds bounds = hitInfo.renderer.bounds;
				Gizmos.DrawWireCube(bounds.center, bounds.size);
				Gizmos.DrawWireCube(bounds.center, bounds.size + bounds.size * 0.02f);
			}
		}
	}

	public bool Raycast(Ray ray, out RaycastHitRenderer hitInfo, float maxDistance = float.MaxValue)
	{
		return SuperRaycast.Raycast(ray, out hitInfo, float.MaxValue, layerMask);
	}

	public void MoveAndOffset(Renderer renderer, Vector3 destination)
	{
		Transform root = renderer.transform.root;
		Vector3 position = root.position;
		Vector3 vector = Vector3.Normalize(destination - position);
		Ray obj = new Ray(position - vector, vector);
		float num = Vector3.Distance(position, destination);
		if (SuperRaycast.Raycast(obj, out var raycastHitRenderer, num + 1.5f, layerMask))
		{
			OffsetObjectFromHitPoint(raycastHitRenderer.point, -vector, renderer);
		}
		else
		{
			root.position = destination;
		}
	}

	public void OffsetObjectFromHitPoint(Vector3 point, Vector3 dir, Renderer renderer, float extra = 0f)
	{
		Transform root = renderer.transform.root;
		Ray ray = new Ray(point, dir);
		_ = root.position;
		root.position = point + dir * 2f;
		if (SuperRaycast.Raycast(ray, renderer, out var raycastHitRenderer))
		{
			float num = 2f - Vector3.Distance(point, raycastHitRenderer.point);
			root.position = point + dir * (num + extra);
		}
		else
		{
			root.position = point;
		}
	}

	public void OffsetObjectFromHitPoint(Renderer renderer, float extra = 0f)
	{
		OffsetObjectFromHitPoint(point, normal, renderer, extra);
	}

	private void Raycast()
	{
		SuperRaycast.USE_BUMPMAP = USE_BUMPMAP;
		SuperRaycast.USE_HEIGHTMAP = USE_HEIGHT;
		SuperRaycast.HEIGHTMAP_SCALE = HEIGHTMAP_SCALE;
		ray = cam.ScreenPointToRay(Input.mousePosition);
		if (SuperRaycast.Raycast(ray, out hitInfo, float.MaxValue, layerMask))
		{
			SuperRaycast.LineTest(hitInfo.renderer, hitInfo.point, hitInfo.point - hitInfo.normal, out hitInfo);
			hit = true;
			point = hitInfo.point;
			normal = hitInfo.normal;
			hovered = hitInfo.renderer;
			if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2) || Input.mouseScrollDelta.y != 0f)
			{
				grabPoint = point;
			}
		}
		else
		{
			hit = false;
			point = base.transform.position + ray.direction * defaultPivotDistance;
			normal = ray.direction;
			hovered = null;
			if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1) || Input.GetMouseButtonUp(2) || Input.mouseScrollDelta.y != 0f)
			{
				grabPoint = point;
			}
		}
		cursor.position = point;
		cursor.up = normal;
	}

	private void MoveCamera()
	{
		movingCamera = false;
		if (Input.GetMouseButtonDown(1))
		{
			movingCamera = true;
			lastMousePos = Input.mousePosition;
		}
		if (Input.GetMouseButton(1))
		{
			movingCamera = true;
			Vector3 vector = lastMousePos - Input.mousePosition;
			lastMousePos = Input.mousePosition;
			float num = (Input.GetKey(KeyCode.LeftShift) ? speedScaleFast : (Input.GetKey(KeyCode.LeftControl) ? speedScaleSlow : 1f));
			base.transform.RotateAround(grabPoint, base.transform.up, (0f - vector.x) * 0.2f * num);
			base.transform.RotateAround(grabPoint, base.transform.right, vector.y * 0.2f * num);
			Vector3 eulerAngles = base.transform.eulerAngles;
			eulerAngles.z = 0f;
			base.transform.eulerAngles = eulerAngles;
		}
		if (Input.GetMouseButtonDown(2))
		{
			movingCamera = true;
			grabDistance = Vector3.Distance(grabPoint, base.transform.position);
			lastMousePos = Input.mousePosition;
		}
		if (Input.GetMouseButton(2))
		{
			movingCamera = true;
			Vector3 vector2 = lastMousePos - Input.mousePosition;
			lastMousePos = Input.mousePosition;
			float num2 = (Input.GetKey(KeyCode.LeftShift) ? speedScaleFast : (Input.GetKey(KeyCode.LeftControl) ? speedScaleSlow : 1f));
			base.transform.position += base.transform.up * Mathf.Clamp(vector2.y * grabDistance * 0.005f * num2, 0f - maxSpeed, maxSpeed) + base.transform.right * Mathf.Clamp(vector2.x * grabDistance * 0.005f * num2, 0f - maxSpeed, maxSpeed);
		}
		if (Input.mouseScrollDelta.y != 0f)
		{
			movingCamera = true;
			Vector3 vector3 = Vector3.Normalize(grabPoint - base.transform.position);
			float num3 = Mathf.Clamp(Vector3.Distance(grabPoint, base.transform.position) * 0.1f, 0.001f, 2f);
			bool flag = !hit || Input.GetKey(KeyCode.LeftControl);
			bool key = Input.GetKey(KeyCode.LeftShift);
			num3 *= (key ? speedScaleFast : (flag ? speedScaleSlow : 1f));
			base.transform.position += vector3 * Mathf.Clamp(Input.mouseScrollDelta.y * num3, 0f - maxSpeed, maxSpeed);
		}
	}
}
