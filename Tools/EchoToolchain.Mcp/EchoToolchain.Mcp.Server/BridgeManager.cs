using Echo.Mcp.Bridge;

namespace Echo.Mcp.Server
{
	public static class BridgeManager
	{
		private static EchoBridge? s_Instance;

		public static async Task<EchoBridge> GetBridgeAsync()
		{
			if (s_Instance != null)
				return s_Instance;

			s_Instance = new EchoBridge();
			await s_Instance.ConnectAsync();

			return s_Instance;
		}

		public static void Dispose()
		{
			s_Instance?.Dispose();
			s_Instance = null;
		}
	}
}
