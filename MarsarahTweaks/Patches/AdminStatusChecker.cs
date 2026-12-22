using MarsarahTweaks.Managers;

namespace MarsarahTweaks.Patches
{
	public static class AdminStatusChecker
	{
		private static readonly LogManager log = new LogManager("Admin Status Checker", LogManager.LogLevel.Warning);

		public static bool IsAdminOrHost()
		{
			log.Info($"ServerSync admin status: {ConfigManager.IsAdminOrHost}");

			if (CompatibilityManager.TryGetServerDevcommandsAdmin(out bool serverDevcommandsAdmin))
			{
				log.Info($"ServerDevcommands admin status: {serverDevcommandsAdmin}");
				return serverDevcommandsAdmin;
			}

			return ConfigManager.IsAdminOrHost;
		}
	}
}