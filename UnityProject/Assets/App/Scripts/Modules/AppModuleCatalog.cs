using System.Collections.Generic;

namespace QuestApp.Modules
{
    public enum AppModuleId
    {
        Media,
        Device,
        Information,
        Integrations
    }

    public sealed class AppModuleDefinition
    {
        public AppModuleId Id { get; }
        public string Title { get; }
        public string Status { get; }
        public string Description { get; }

        public AppModuleDefinition(AppModuleId id, string title, string status, string description)
        {
            Id = id;
            Title = title;
            Status = status;
            Description = description;
        }
    }

    public static class AppModuleCatalog
    {
        private static readonly IReadOnlyList<AppModuleDefinition> Modules =
            new List<AppModuleDefinition>
            {
                new AppModuleDefinition(
                    AppModuleId.Media,
                    "MÍDIA",
                    "EM IMPLEMENTAÇÃO",
                    "Importa e reproduz arquivos MP3, WAV e OGG do armazenamento privado do aplicativo; streaming e biblioteca avançada ainda não estão disponíveis."),

                new AppModuleDefinition(
                    AppModuleId.Device,
                    "DISPOSITIVO",
                    "PARCIAL",
                    "Monitor de dispositivo e dados de desempenho expostos pelo Unity e pelo runtime XR, sem presumir acesso a métricas privadas."),

                new AppModuleDefinition(
                    AppModuleId.Information,
                    "INFORMAÇÕES",
                    "LOCAL / OFFLINE",
                    "Data, hora, fuso e informações locais disponíveis sem conexão com a internet."),

                new AppModuleDefinition(
                    AppModuleId.Integrations,
                    "INTEGRAÇÕES",
                    "OPCIONAL",
                    "Conectores externos isolados do funcionamento principal do aplicativo.")
            };

        public static IReadOnlyList<AppModuleDefinition> All => Modules;

        public static AppModuleDefinition Find(AppModuleId id)
        {
            for (int i = 0; i < Modules.Count; i++)
            {
                if (Modules[i].Id == id)
                    return Modules[i];
            }

            return null;
        }
    }
}
