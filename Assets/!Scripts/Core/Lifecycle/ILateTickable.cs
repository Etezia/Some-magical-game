namespace ManagedLifecycle
{
	public interface ILateTickable : ITickable
	{
		public void LateTick(float deltaTime);
	}
}