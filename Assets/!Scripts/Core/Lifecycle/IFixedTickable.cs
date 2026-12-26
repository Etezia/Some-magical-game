namespace ManagedLifecycle
{
	public interface IFixedTickable : ITickable
	{
		public void FixedTick(float fixedDeltaTime);
	}
}