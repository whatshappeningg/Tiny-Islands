using DG.Tweening;
using UnityEngine;

public class RaftBridge : MonoBehaviour
{
	#region Properties
	#endregion

	#region Fields
	[Header("Bridge Settings")]
	[SerializeField] private Transform _bridge;
	[SerializeField] private Collider _bridgeCollider;

	[Header("Movement Settings")]
	[SerializeField] private float _slideDuration = 1f;
	[SerializeField] private float _autoRetractDelay = 20f;

	[Header("Anchors")]
	[SerializeField] private Transform _front;
	[SerializeField] private Transform _back;
	[SerializeField] private Transform _left;
	[SerializeField] private Transform _right;

	[Header("Island Detection")]
	[SerializeField] private LayerMask _islandLayer;
	[SerializeField] private float _detectionRadius = 8.5f;
	[SerializeField] private float _castRadius = 0.5f;
	[SerializeField] private float _castHeight = 0f;
	[SerializeField] private float _reachTolerance = 0.5f;

	[Header("Player Check")]
	[SerializeField] private float _playerCheckHalfHeight = 1.5f;

	private float _bridgeHalfWidth;
	private float _bridgeLength;
	private Transform[] _anchors;
	private Vector3 _retractedLocalPosition;
	private Tween _slideTween;
	private Tween _retractTimer;
	private bool _isDeployed;
	#endregion

	#region Unity Callbacks
	void Awake()
	{
		_anchors = new[] { _front, _back, _left, _right };

		_bridgeLength = _bridge.localScale.z;
		_bridgeHalfWidth = _bridge.localScale.x * 0.5f;

		_bridgeCollider.enabled = false;
		_bridge.gameObject.SetActive(false);
	}

	void OnDestroy()
	{
		_slideTween?.Kill();
		_retractTimer?.Kill();
	}

	void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.green;
		Gizmos.DrawWireSphere(transform.position, _detectionRadius);

		Gizmos.color = Color.yellow;
		foreach (Transform anchor in new[] { _front, _back, _left, _right })
		{
			if (anchor == null) continue;
			Vector3 origin = anchor.position + Vector3.up * _castHeight;
			Gizmos.DrawLine(origin, origin + anchor.forward * (_bridgeLength + _reachTolerance));
		}
	}
	#endregion

	#region Public Methods
	public bool TryDeploy()
	{
		if (_isDeployed) return true;

		Transform anchor = FindBestAnchor();
		if (anchor == null) return false;

		_isDeployed = true;
		_retractTimer?.Kill();
		_slideTween?.Kill();

		Transform parent = _bridge.parent;
		Vector3 extendedLocalPosition = parent.InverseTransformPoint(anchor.position);
		Vector3 outwardLocal = parent.InverseTransformDirection(anchor.forward);
		_retractedLocalPosition = extendedLocalPosition - outwardLocal * _bridgeLength * 2.5f;

		_bridge.gameObject.SetActive(true);
		_bridge.rotation = anchor.rotation;
		_bridge.localPosition = _retractedLocalPosition;
		_bridgeCollider.enabled = false;

		_slideTween = _bridge
			.DOLocalMove(extendedLocalPosition, _slideDuration)
			//.SetEase(Ease.OutBounce)
			.OnComplete(() => _bridgeCollider.enabled = true);

		_retractTimer = DOVirtual.DelayedCall(_autoRetractDelay, TryAutoRetract);
		return true;
	}

	public void Retract()
	{
		_retractTimer?.Kill();
		if (!_isDeployed) return;

		_isDeployed = false;
		_slideTween?.Kill();
		_bridgeCollider.enabled = false;

		_slideTween = _bridge
			.DOLocalMove(_retractedLocalPosition, _slideDuration)
			.SetEase(Ease.InBounce)
			.OnComplete(() => _bridge.gameObject.SetActive(false));
	}
	#endregion

	#region Private Methods
	private Transform FindBestAnchor()
	{
		if (!Physics.CheckSphere(transform.position, _detectionRadius, _islandLayer, QueryTriggerInteraction.Ignore))
			return null;

		Transform best = null;
		float bestDistance = float.MaxValue;
		float range = _bridgeLength + _reachTolerance;

		foreach (Transform anchor in _anchors)
		{
			if (anchor == null) continue;

			Vector3 origin = anchor.position + Vector3.up * _castHeight;
			if (Physics.SphereCast(origin, _castRadius, anchor.forward, out RaycastHit hit, range,
					_islandLayer, QueryTriggerInteraction.Ignore)
				&& hit.distance < bestDistance)
			{
				bestDistance = hit.distance;
				best = anchor;
			}
		}

		return best;
	}

	private void TryAutoRetract()
	{
		if (IsPlayerOnBridge())
		{
			_retractTimer = DOVirtual.DelayedCall(2f, TryAutoRetract);
			return;
		}

		Retract();
	}
	private bool IsPlayerOnBridge()
	{
		Vector3 halfExtents = new(_bridgeHalfWidth, _playerCheckHalfHeight, _bridgeLength * 0.5f);
		Vector3 center = _bridge.position
					+ _bridge.forward * (_bridgeLength * 0.5f)
					+ Vector3.up * halfExtents.y;

		foreach (Collider collider in Physics.OverlapBox(center, halfExtents, _bridge.rotation))
		{
			if (collider.CompareTag("Player")) return true;
		}

		return false;
	}
	#endregion
}