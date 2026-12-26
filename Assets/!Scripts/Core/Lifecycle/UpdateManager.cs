using GenericExtensions;
using UnityEngine;

using Object = UnityEngine.Object;

namespace ManagedLifecycle
{
	using static Time;
	using static ConditionalLogger;

	public class UpdateManager : MonoBehaviour
	{
		private static UpdateManager s_instance;
		private static UpdateManager Instance => 
			s_instance != null ? s_instance : new GameObject("UpdateManager").AddComponent<UpdateManager>();

		private readonly DenseSet<IBaseTickable> baseTickables = new();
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
			var initCount = baseTickables.Count;
			var dt = deltaTime;

			for (var i = 0; i < initCount; i++)
				baseTickables[i].Tick(dt);
		}

		private void LateUpdate()
		{
			var count = lateTickables.Count;
			var dt = deltaTime;

			for (var i = 0; i < count; i++)
				lateTickables[i].LateTick(dt);
		}

		private void FixedUpdate()
		{
			var count = fixedTickables.Count;
			var fixedDt = fixedDeltaTime;

			for (var i = 0; i < count; i++)
				fixedTickables[i].FixedTick(fixedDt);
		}

		private void OnDestroy()
		{
			if (s_instance = this)
				s_instance = null;
		}

		#region registration methods

		public static bool Register(ITickable tickable)
		{
			var isRegistered = false;

			if (tickable is IBaseTickable obj)
				isRegistered |= AddToCollection(Instance.baseTickables, obj);

			if (tickable is ILateTickable objLate)
				isRegistered |= AddToCollection(Instance.lateTickables, objLate);

			if (tickable is IFixedTickable objFixed)
				isRegistered |= AddToCollection(Instance.fixedTickables, objFixed);

			return isRegistered;
		}

		public static bool Unregister(ITickable tickable)
		{
			if (s_instance == null)
				return false;

			var isRegistered = false;

			if (tickable is IBaseTickable obj)
				isRegistered |= RemoveFromCollection(Instance.baseTickables, obj);

			if (tickable is ILateTickable objLate)
				isRegistered |= RemoveFromCollection(Instance.lateTickables, objLate);

			if (tickable is IFixedTickable objFixed)
				isRegistered |= RemoveFromCollection(Instance.fixedTickables, objFixed);

			return isRegistered;
		}

		private static bool AddToCollection<T>(DenseSet<T> collection, T obj)
		{
			if (collection.Contains(obj))
			{
				WarningLog($"Element {obj} already in collection {collection}");
				return false;
			}

			collection.Add(obj);
			return true;
		}

		private static bool RemoveFromCollection<T>(DenseSet<T> collection, T obj)
		{
			if (!collection.Contains(obj))
			{
				WarningLog($"Element {obj} already not in collection {collection}");
				return false;
			}

			collection.Remove(obj);
			return true;
		}

		#endregion
	}
}