using GenericExtensions;
using System.Collections.Generic;
using UnityEngine;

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

		private readonly Dictionary<IBaseTickable, bool> baseTickablePendingChanges = new();
		private readonly Dictionary<ILateTickable, bool> lateTickablePendingChanges = new();
		private readonly Dictionary<IFixedTickable, bool> fixedTickablePendingChanges = new();

		private static bool isBaseTickLoopProcessing = false;
		private static bool isLateTickLoopProcessing = false;
		private static bool isFixedTickLoopProcessing = false;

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
			isBaseTickLoopProcessing = true;

			for (var i = 0; i < initCount; i++)
				try { baseTickables[i].Tick(dt); }
				catch (System.Exception ex)
				{ 
					ErrorLog($"Update error at object: {baseTickables[i]}\n{ex}"); 
				}

			foreach (var change in baseTickablePendingChanges)
				PendChanges(baseTickables, change.Key, change.Value);
			baseTickablePendingChanges.Clear();

			isBaseTickLoopProcessing = false;
		}

		private void LateUpdate()
		{
			var initCount = lateTickables.Count;
			var dt = deltaTime;
			isLateTickLoopProcessing = true;

			for (var i = 0; i < initCount; i++)
				try { lateTickables[i].LateTick(dt); }
				catch (System.Exception ex)
				{ 
					ErrorLog($"LateUpdate error at object: {lateTickables[i]}\n{ex}"); 
				}

			foreach (var change in lateTickablePendingChanges)
				PendChanges(lateTickables, change.Key, change.Value);
			lateTickablePendingChanges.Clear();

			isLateTickLoopProcessing = false;
		}

		private void FixedUpdate()
		{
			var initCount = fixedTickables.Count;
			var fixedDt = fixedDeltaTime;
			isFixedTickLoopProcessing = true;

			for (var i = 0; i < initCount; i++)
				try { fixedTickables[i].FixedTick(fixedDt); }
				catch (System.Exception ex) 
				{ 
					ErrorLog($"FixedUpdate error at object: {fixedTickables[i]}\n{ex}"); 
				}

			foreach (var change in fixedTickablePendingChanges)
				PendChanges(fixedTickables, change.Key, change.Value);
			fixedTickablePendingChanges.Clear();

			isFixedTickLoopProcessing = false;
		}

		private void OnDestroy()
		{
			if (s_instance == this)
				s_instance = null;
		}

		#region registration methods

		private static void PendChanges<T>(DenseSet<T> collection, T obj, bool resCondition)
		{
			if (resCondition)
				AddToCollection(collection, obj);
			else
				RemoveFromCollection(collection, obj);
		}

		public static void Register(ITickable tickable)
		{
			var instance = Instance;

			if (tickable is IBaseTickable obj)
			{
				var pendingChanges = instance.baseTickablePendingChanges;

				if (isBaseTickLoopProcessing)
					pendingChanges[obj] = true;
				else
					AddToCollection(instance.baseTickables, obj);
			}

			if (tickable is ILateTickable objLate)
			{
				var pendingChanges = instance.lateTickablePendingChanges;

				if (isLateTickLoopProcessing)
					pendingChanges[objLate] = true;
				else
					AddToCollection(instance.lateTickables, objLate);
			}

			if (tickable is IFixedTickable objFixed)
			{
				var pendingChanges = instance.fixedTickablePendingChanges;

				if (isFixedTickLoopProcessing)
					pendingChanges[objFixed] = true;
				else
					AddToCollection(instance.fixedTickables, objFixed);
			}
		}

		public static void Unregister(ITickable tickable)
		{
			if (s_instance == null)
				return;

			var instance = Instance;

			if (tickable is IBaseTickable obj)
			{
				var pendingChanges = instance.baseTickablePendingChanges;

				if (isBaseTickLoopProcessing)
					pendingChanges[obj] = false;
				else
					RemoveFromCollection(instance.baseTickables, obj);
			}

			if (tickable is ILateTickable objLate)
			{
				var pendingChanges = instance.lateTickablePendingChanges;

				if (isLateTickLoopProcessing)
					pendingChanges[objLate] = false;
				else
					RemoveFromCollection(instance.lateTickables, objLate);
			}

			if (tickable is IFixedTickable objFixed)
			{
				var pendingChanges = instance.fixedTickablePendingChanges;

				if (isFixedTickLoopProcessing)
					pendingChanges[objFixed] = false;
				else
					RemoveFromCollection(instance.fixedTickables, objFixed);
			}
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