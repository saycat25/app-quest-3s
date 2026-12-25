using UnityEngine;

namespace QuestApp.Media
{
    public sealed class MediaImportReceiver : MonoBehaviour
    {
        public void OnMediaImported(string path)
        {
            if (AppBootstrap.Instance != null)
                AppBootstrap.Instance.HandleMediaImported(path);
        }

        public void OnMediaImportCancelled(string unused)
        {
            if (AppBootstrap.Instance != null)
                AppBootstrap.Instance.HandleMediaImportMessage("Importação cancelada.");
        }

        public void OnMediaImportError(string message)
        {
            if (AppBootstrap.Instance != null)
                AppBootstrap.Instance.HandleMediaImportMessage("Falha na importação: " + message);
        }
    }
}
