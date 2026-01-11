using System;
using System.IO;
using System.Text.Json;

namespace SlnGestionRH.Diagnostics
{
    internal static class AgentDebugLogger
    {
        private const string LogPath = @"c:\Users\intel\source\repos\SlnGestionRH\.cursor\debug.log";

        public static void Log(string hypothesisId, string location, string message, object data, string runId = "pre-fix")
        {
            try
            {
                var payload = new
                {
                    sessionId = "debug-session",
                    runId,
                    hypothesisId,
                    location,
                    message,
                    data,
                    timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
                };

                File.AppendAllText(LogPath, JsonSerializer.Serialize(payload) + Environment.NewLine);
            }
            catch
            {
                // L'instrumentation ne doit pas interrompre l'exécution.
            }
        }
    }
}

