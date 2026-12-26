namespace ManagedLifecycle
{
	public interface IBaseTickable : ITickable
	{
		public void Tick(float deltaTime);
	}
}