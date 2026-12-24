using GenericExtensions;
using UnityEngine;

namespace ManagedLifecycle
{
	using static Time;

	public class UpdateManager : MonoBehaviour
	{
		private static UpdateManager s_instance;
		private static UpdateManager instance => 
			s_instance != null ? s_instance : new GameObject().AddComponent<UpdateManager>();

		private readonly DenseSet<ITickable> tickables = new();
		private readonly DenseSet<ILateTickable> lateTickables = new();
		private readonly DenseSet<IFixedTickable> fixedTickables = new();

		private void Awake()
		{
			if (s_instance != null && s_instance != this)
			{
				Destroy(this.gameObject);
				return;
			}

			s_instance = this;

			DontDestroyOnLoad(gameObject);
		}

		private void Update()
		{
			var count = tickables.Count;

			for (var i = 0; i < count; i++)
				tickables[i].Tick(deltaTime);
		}

		private void LateUpdate()
		{
			var count = lateTickables.Count;

			for (var i = 0; i < count; i++)
				lateTickables[i].LateTick(deltaTime);
		}

		private void FixedUpdate()
		{
			var count = fixedTickables.Count;

			for (var i = 0; i < count; i++)
				fixedTickables[i].FixedTick(fixedDeltaTime);
		}

		#region registration methods

		public static bool Register(ITickable tickable)
		{
			if (instance.tickables.Contains(tickable))
				return false;

			instance.tickables.Add(tickable);
			return true;
		}

		public static bool Register(ILateTickable tickable)
		{
			if (instance.lateTickables.Contains(tickable))
				return false;

			instance.lateTickables.Add(tickable);
			return true;
		}

		public static bool Register(IFixedTickable tickable)
		{
			if (instance.fixedTickables.Contains(tickable))
				return false;

			instance.fixedTickables.Add(tickable);
			return true;
		}

		public static bool Unregister(ITickable tickable)
		{
			if (s_instance == null)
				return true;

			if (!instance.tickables.Contains(tickable))
				return false;

			instance.tickables.Remove(tickable);
			return true;
		}

		public static bool Unregister(ILateTickable tickable)
		{
			if (s_instance == null)
				return true;

			if (!instance.lateTickables.Contains(tickable))
				return false;

			instance.lateTickables.Remove(tickable);
			return true;
		}

		public static bool Unregister(IFixedTickable tickable)
		{
			if (s_instance == null)
				return true;

			if (!instance.fixedTickables.Contains(tickable))
				return false;

			instance.fixedTickables.Remove(tickable);
			return true;
		}

		#endregion
	}
}