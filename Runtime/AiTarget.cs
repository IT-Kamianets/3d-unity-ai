using System.Collections.Generic;
using UnityEngine;

namespace ITKamianets.Engine.AI
{
	/// <summary>
	/// Marks something bots may hunt: the player, a rival, a caravan. A bot only notices targets on a
	/// different team from its own. The game sets <see cref="Alive"/> to false when the target dies.
	/// </summary>
	public sealed class AiTarget : MonoBehaviour
	{
		public static readonly List<AiTarget> All = new List<AiTarget>();

		public int Team;
		public bool Alive = true;

		/// <summary>Where a bot should aim and where it checks it can see you from, above the feet.</summary>
		public float EyeHeight = 1.2f;

		public Vector3 Position => transform.position;
		public Vector3 Eye => transform.position + Vector3.up * EyeHeight;

		void OnEnable() => All.Add(this);
		void OnDisable() => All.Remove(this);
	}
}
