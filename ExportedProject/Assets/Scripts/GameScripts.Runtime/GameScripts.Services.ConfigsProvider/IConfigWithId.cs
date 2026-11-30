namespace GameScripts.Services.ConfigsProvider
{
	public interface IConfigWithId<out TId> : IConfig
	{
		TId Id { get; }
	}
}
