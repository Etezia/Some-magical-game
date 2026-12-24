namespace ManagedLifecycle
{
	public interface ILateTickable
	{
		public void LateTick(float deltaTime);
	}
}