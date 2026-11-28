using ITKamianets.Engine.Combat;
using UnityEngine;

namespace ITKamianets.Engine.AI
{
	/// <summary>
	/// Joins a <see cref="Health"/> to the AI on the same object, so the game does not have to: the <see cref="AiTarget"/> is alive
	/// exactly while the health is, its team follows the health's team, and an <see cref="AiAgent"/> stops when its own health runs
	/// out (and wakes again after <see cref="Health.Restore"/>). Compiled only when <c>3d-unity-combat</c> is installed.
	/// </summary>
	[RequireComponent(typeof(Health))]
	public sealed class AiHealthLink : MonoBehaviour
	{
		[Tooltip("Copy the health's team to the AiTarget and AiAgent on this object.")]
		public bool ShareTeam = true;

		Health _health;
		AiTarget _target;
		AiAgent _agent;
		bool _wasAlive;

		void Awake()
		{
			_health = GetComponent<Health>();
			_target = GetComponent<AiTarget>();
			_agent = GetComponent<AiAgent>();
		}

		void OnEnable()
		{
			_health.Died += OnDied;
			Sync(force: true);
		}

		void OnDisable()
		{
			_health.Died -= OnDied;
		}

		void OnDied(Health health, DamageInfo info) => Sync(force: true);

		// Health has no "restored" event: notice coming back to life here.
		void Update() => Sync(force: false);

		void Sync(bool force)
		{
			var alive = _health.IsAlive;
			if (!force && alive == _wasAlive) return;
			_wasAlive = alive;

			if (_target != null)
			{
				_target.Alive = alive;
				if (ShareTeam) _target.Team = _health.Team;
			}

			if (_agent != null)
			{
				if (ShareTeam) _agent.Team = _health.Team;
				if (!alive) _agent.Stop();
				else if (_agent.State == AiState.Dead) _agent.ResetMind();
			}
		}
	}
}
