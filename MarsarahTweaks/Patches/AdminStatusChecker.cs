using MarsarahTweaks.Managers;

namespace MarsarahTweaks.Patches
{
	public static class AdminStatusChecker
	{
		private static readonly LogManager log = new LogManager("Admin Status Checker", LogManager.LogLevel.Warning);

		public static bool IsAdminOrHost()
		{
			if (ZNet.instance == null) return false;
			
			bool isHost = ZNet.instance.IsServer();
			bool vanillaAdmin = ZNet.instance.LocalPlayerIsAdminOrHost();
			bool serverSyncAdmin = ConfigManager.IsAdminOrHost;
			bool hasServerDevcommandsAdmin = CompatibilityManager.TryGetServerDevcommandsAdmin(out bool serverDevcommandsAdmin);

			log.Info($"Host: {isHost}");
			log.Info($"Current server dedicated: {ZNet.instance.IsCurrentServerDedicated()}");
			log.Info($"Vanilla admin status: {vanillaAdmin}");
			log.Info($"ServerSync admin status: {serverSyncAdmin}");
			log.Info($"Server Devcommands status available: {hasServerDevcommandsAdmin}");
			log.Info($"Server Devcommands admin status: {serverDevcommandsAdmin}");

			if (isHost) return true;

			if (hasServerDevcommandsAdmin)
			{
				return serverDevcommandsAdmin;
			}

			return serverSyncAdmin;
		}
	}
}