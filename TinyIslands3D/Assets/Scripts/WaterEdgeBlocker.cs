using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class WaterEdgeBlocker : MonoBehaviour
{
	#region Fields

	[Header("Water Detection Settings")]
	[SerializeField] private float _margin = 0.4f;
	[SerializeField] private float _originHeight = 0.5f;
	[SerializeField] private float _checkDepth = 3f;

	private readonly string _waterTag = "Water";
	private CharacterController _characterController;
	private Vector3 _previousPosition;
	#endregion

	#region Unity Callbacks
	private void Awake()
	{
		_characterController = GetComponent<CharacterController>();
	}

	private void Start()
	{
		_previousPosition = transform.position;
	}

	private void LateUpdate()
	{
		if (!_characterController.enabled || transform.parent != null)
		{

			_previousPosition = transform.position;
			return;
		}

		Vector3 delta = transform.position - _previousPosition;
		delta.y = 0f;

		if (delta.sqrMagnitude > 0.000001f
			&& !IsWater(_previousPosition)
			&& IsWater(transform.position + delta.normalized * _margin))
		{
			_characterController.Move(-delta);
		}

		_previousPosition = transform.position;
	}
	#endregion

	#region Private Methods
	private bool IsWater(Vector3 position)
	{
		Vector3 origin = position + Vector3.up * _originHeight;

		if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, _originHeight + _checkDepth,
				~0, QueryTriggerInteraction.Ignore))
		{
			return hit.collider.CompareTag(_waterTag);
		}
		return false;
	}
	#endregion
}