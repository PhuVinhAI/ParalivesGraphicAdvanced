using UnityEngine;

namespace TriLibCore.Samples;

public class AvatarController : AbstractInputSystem
{
	private const float MaxSpeed = 2f;

	private const float Acceleration = 5f;

	private const float Friction = 2f;

	private const float RotationSpeed = 60f;

	public CharacterController CharacterController;

	public Animator Animator;

	public GameObject InnerAvatar;

	private Vector3 _cameraOffset;

	private float _speed;

	private Vector3 _cameraHeightOffset;

	private float _currentVelocity;

	public static AvatarController Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
		_cameraHeightOffset = new Vector3(0f, CharacterController.height * 0.8f, 0f);
		_cameraOffset = Camera.main.transform.position - base.transform.position;
	}

	private void Update()
	{
		Vector3 direction = new Vector3(GetAxis("Horizontal"), 0f, GetAxis("Vertical"));
		Vector3 forward = Camera.main.transform.TransformDirection(direction);
		forward.y = 0f;
		forward.Normalize();
		Vector3 vector = ((forward.magnitude > 0f) ? Quaternion.LookRotation(forward).eulerAngles : base.transform.rotation.eulerAngles);
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		eulerAngles.y = Mathf.SmoothDampAngle(eulerAngles.y, vector.y, ref _currentVelocity, Time.deltaTime * 60f * direction.magnitude);
		base.transform.rotation = Quaternion.Euler(eulerAngles);
		_speed += direction.magnitude * 10f * Time.deltaTime;
		_speed -= 4f * Time.deltaTime;
		_speed = Mathf.Clamp(_speed, 0f, 2f);
		CharacterController.SimpleMove(base.transform.forward * _speed);
		Animator.SetFloat("SpeedFactor", _speed / 2f);
		Vector3 vector2 = Quaternion.AngleAxis(AssetViewerBase.Instance.CameraAngle.x, Vector3.up) * Quaternion.AngleAxis(0f - AssetViewerBase.Instance.CameraAngle.y, Vector3.right) * _cameraOffset;
		Camera.main.transform.position = base.transform.position + _cameraHeightOffset + vector2;
		Camera.main.transform.LookAt(base.transform.position + _cameraHeightOffset);
	}
}
