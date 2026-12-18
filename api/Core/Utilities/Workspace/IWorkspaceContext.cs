namespace Core.Utilities.Workspace
{
    /// <summary>
    /// İsteğin hangi veritabanı ve dosya deposuyla çalışacağını söyler.
    /// Tek kurulumda sabit yollar döner; demo kurulumunda her ziyaretçinin
    /// kendi çalışma alanına işaret eder.
    /// </summary>
    public interface IWorkspaceContext
    {
        /// <summary>SQLite veritabanı dosyasının tam yolu.</summary>
        string DatabasePath { get; }

        /// <summary>Yüklenen dosyaların yazıldığı kök klasör.</summary>
        string FilesRoot { get; }
    }
}
