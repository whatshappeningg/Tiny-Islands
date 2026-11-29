using UnityEngine;
using System;

public class EventSystem : MonoBehaviour
{
	#region Properties
	#endregion

	#region Fields
	[SerializeField] private RaftSensors _raftSensors;
	[SerializeField] private RaftController _raftController;
	[SerializeField] private SharkController _shark;
	[SerializeField] private GameModeController _gameModeController;
	[SerializeField] private InteractionSystem _interactionSystem;
	[SerializeField] private Inventory _inventory;

	#endregion

	#region Unity Callbacks
	void Start()
	{
		_shark.OnAttack += OnTakeDamage;
		_interactionSystem.OnInteracted += OnInteracted;

	}

	#endregion

	#region Public Methods
	#endregion

	#region Private Methods
	private void OnTakeDamage(float damage)
	{
		_raftSensors.TakeDamage(damage);
	}
	private void OnInteracted(IInteractable target, InteractionOption option)
	{
		switch (option.Action)
		{
			case InteractionType.collect:
				OnCollect(target);
				break;

			case InteractionType.dash:
				if (_inventory.UseResource(ObjectType.pearl))
					_raftController.Dash();
				break;

			case InteractionType.embark:
			case InteractionType.disembark:
				OnChangeGameMode();
				break;

			case InteractionType.repair:
				if (_inventory.UseResource(ObjectType.wood))
					_raftSensors.Repair(5);
				break;

			case InteractionType.fire:
				if (target is Component component && component.GetComponentInParent<CannonController>() is CannonController cannon)
					cannon.CanFire();
				break;
		}
	}
	private void OnCollect(IInteractable target)
	{
		if (target is Item item)
		{
			_inventory.AddRecolectable(item.Type, item.Count);
			Destroy(item.gameObject);
		}
	}
	private void OnChangeGameMode()
	{
		_gameModeController.SwitchGameMode();
	}

	#endregion

}