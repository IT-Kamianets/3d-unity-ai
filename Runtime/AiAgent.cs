using System;
using UnityEngine;
using UnityEngine.AI;

namespace ITKamianets.Engine.AI
{
	public enum AiState
	{
		/// <summary>Standing at home with nothing to do.</summary>
		Idle,
		/// <summary>Walking between patrol points.</summary>
		Patrol,
		/// <summary>Running at a target it has noticed.</summary>
		Chase,
		/// <summary>Close enough to the target: standing and attacking.</summary>
		Attack,
		/// <summary>Switched off by <see cref="AiAgent.Stop"/>.</summary>
		Dead,
		/// <summary>Too close to its target for a ranged attacker: stepping back while still attacking.</summary>
		Retreat,
	}

	/// <summary>
	/// A bot's mind and legs. It notices <see cref="AiTarget"/>s of another team, chases the nearest one over
	/// the NavMesh, stops at attack range and asks the game to attack (<see cref="AttackRequested"/>), gives up
	/// when the target is lost, and walks back to patrol or stand at home. What an attack does, and how hard
	/// the bot is, is up to the game.
	/// </summary>
	[RequireComponent(typeof(NavMeshAgent))]
	public sealed class AiAgent : MonoBehaviour
	{
		[Header("Who")]
		public int Team = 2;

		[Header("Senses")]
		[Tooltip("A target this close, and in sight, is noticed.")]
		public float SenseRadius = 12f;
		[Tooltip("A target further than this is lost (after Lose Seconds).")]
		public float LoseRadius = 20f;
		public float LoseSeconds = 3f;
		[Tooltip("Walls block sight, so bots do not notice you through them.")]
		public bool RequireLineOfSight = true;
		public LayerMask SightBlockers = ~0;

		[Header("Attack")]
		[Tooltip("Stops and asks to attack at this distance (ground distance to the target's position).")]
		public float AttackRange = 1.8f;
		public float AttackCooldown = 1.2f;
		[Tooltip("A ranged attacker only attacks a target it can see, and keeps moving closer until it can.")]
		public bool AttackNeedsSight;
		[Tooltip("Zero for melee. A ranged attacker steps back when its target is closer than this.")]
		public float MinDistance;

		[Header("Rhythm")]
		[Tooltip("How often the bot looks around and replans, in seconds. Higher is cheaper.")]
		public float TickInterval = 0.2f;

		[Header("When nothing is happening")]
		public Transform[] PatrolPoints;
		public float PatrolWait = 1.5f;

		/// <summary>Raised when the bot is in range and ready to attack. Do the damage in the handler.</summary>
		public event Action<AiAgent, Transform> AttackRequested;

		public AiState State { get; private set; } = AiState.Idle;
		public Transform Target { get; private set; }
		public NavMeshAgent Nav { get; private set; }

		Vector3 _home;
		float _tick;
		float _lostFor;
		float _nextAttack;
		float _waitUntil;
		bool _waiting;
		int _patrolIndex;

		void Awake()
		{
			Nav = GetComponent<NavMeshAgent>();
			_home = transform.position;
		}

		void OnEnable()
		{
			_tick = UnityEngine.Random.value * TickInterval; // bots do not all think in the same frame
		}

		/// <summary>Switches the bot off for good (it died).</summary>
		public void Stop()
		{
			State = AiState.Dead;
			Target = null;
			if (Nav != null && Nav.enabled && Nav.isOnNavMesh) Nav.isStopped = true;
		}

		/// <summary>Forget the current target, for example after a respawn.</summary>
		public void ResetMind()
		{
			Target = null;
			State = AiState.Idle;
		}

		void Update()
		{
			if (State == AiState.Dead || Nav == null || !Nav.isOnNavMesh) return;

			if ((State == AiState.Attack || State == AiState.Retreat) && Target != null) Face(Target.position);

			_tick -= Time.deltaTime;
			if (_tick > 0f) return;
			_tick = TickInterval;

			Think();
		}

		void Think()
		{
			if (Target != null && !StillValid(Target)) Target = null;

			if (Target == null)
			{
				Target = FindTarget();
				_lostFor = 0f;
			}

			if (Target != null)
			{
				var toTarget = Flat(Target.position - transform.position);
				if (toTarget.magnitude > LoseRadius)
				{
					_lostFor += TickInterval;
					if (_lostFor >= LoseSeconds)
					{
						Target = null;
						GoHome();
						return;
					}
				}
				else
				{
					_lostFor = 0f;
				}

				var distance = toTarget.magnitude;
				var inRange = distance <= AttackRange;
				// A ranged attacker needs a clear line to shoot, whether or not walls hide targets from its senses.
				if (inRange && AttackNeedsSight && !CanSee(Target)) inRange = false;

				if (inRange)
				{
					if (MinDistance > 0f && distance < MinDistance && TryRetreat(toTarget))
					{
						State = AiState.Retreat;
					}
					else
					{
						State = AiState.Attack;
						Nav.isStopped = true;
					}
					if (Time.time >= _nextAttack)
					{
						_nextAttack = Time.time + AttackCooldown;
						AttackRequested?.Invoke(this, Target);
					}
				}
				else
				{
					State = AiState.Chase;
					Nav.isStopped = false;
					Nav.SetDestination(Target.position);
				}
				return;
			}

			PatrolOrIdle();
		}

		/// <summary>Moves away from the target along the NavMesh. Returns false when there is nowhere to go.</summary>
		bool TryRetreat(Vector3 toTarget)
		{
			var away = -toTarget.normalized;
			var wanted = transform.position + away * 4f;
			if (!NavMesh.SamplePosition(wanted, out var spot, 3f, NavMesh.AllAreas)) return false;
			Nav.isStopped = false;
			Nav.SetDestination(spot.position);
			return true;
		}

		void PatrolOrIdle()
		{
			if (PatrolPoints == null || PatrolPoints.Length == 0)
			{
				if (State != AiState.Idle) GoHome();
				return;
			}

			State = AiState.Patrol;
			Nav.isStopped = false;
			if (Nav.pathPending) return;
			if (Nav.remainingDistance <= Nav.stoppingDistance + 0.3f)
			{
				// Arrived: stand for Patrol Wait, then walk to the next point.
				if (!_waiting)
				{
					_waiting = true;
					_waitUntil = Time.time + PatrolWait;
					return;
				}
				if (Time.time < _waitUntil) return;
				_waiting = false;
				_patrolIndex = (_patrolIndex + 1) % PatrolPoints.Length;
				var next = PatrolPoints[_patrolIndex];
				if (next != null) Nav.SetDestination(next.position);
			}
			else
			{
				_waiting = false;
			}
		}

		void GoHome()
		{
			if (PatrolPoints != null && PatrolPoints.Length > 0)
			{
				State = AiState.Patrol;
				return;
			}
			State = AiState.Idle;
			Nav.isStopped = false;
			Nav.SetDestination(_home);
		}

		Transform FindTarget()
		{
			AiTarget best = null;
			var bestDistance = SenseRadius;
			foreach (var candidate in AiTarget.All)
			{
				if (!candidate.Alive || candidate.Team == Team) continue;
				var distance = Flat(candidate.Position - transform.position).magnitude;
				if (distance > bestDistance) continue;
				if (RequireLineOfSight && !CanSee(candidate)) continue;
				best = candidate;
				bestDistance = distance;
			}
			return best != null ? best.transform : null;
		}

		bool CanSee(Transform target)
		{
			var marker = target.GetComponent<AiTarget>();
			if (marker != null) return CanSee(marker);
			return !Physics.Linecast(transform.position + Vector3.up * 1.2f, target.position + Vector3.up * 1.2f, out var hit, SightBlockers, QueryTriggerInteraction.Ignore)
				|| hit.transform.IsChildOf(target);
		}

		bool CanSee(AiTarget target)
		{
			var from = transform.position + Vector3.up * 1.2f;
			var to = target.Eye;
			if (!Physics.Linecast(from, to, out var hit, SightBlockers, QueryTriggerInteraction.Ignore)) return true;
			return hit.transform.IsChildOf(target.transform) || hit.transform == target.transform;
		}

		// A target that died is dropped at once: no more attacks on a corpse while the lose timer runs.
		bool StillValid(Transform target) => target != null && target.gameObject.activeInHierarchy && IsAlive(target);

		static bool IsAlive(Transform target)
		{
			var marker = target.GetComponent<AiTarget>();
			return marker == null || marker.Alive;
		}

		void Face(Vector3 point)
		{
			var direction = Flat(point - transform.position);
			if (direction.sqrMagnitude < 0.001f) return;
			var wanted = Quaternion.LookRotation(direction);
			transform.rotation = Quaternion.RotateTowards(transform.rotation, wanted, 540f * Time.deltaTime);
		}

		static Vector3 Flat(Vector3 v)
		{
			v.y = 0f;
			return v;
		}
	}
}
