using Core.Utilities.Workspace;
using Microsoft.AspNetCore.Http;

namespace WebApi.Demo
{
    /// <summary>
    /// İsteğe bağlı çalışma alanı. Ara katman bir çalışma alanı belirlediyse onu,
    /// belirlemediyse şablon veritabanını gösterir.
    /// </summary>
    public class RequestWorkspaceContext : IWorkspaceContext
    {
        public const string ItemKey = "cms.workspace";

        private readonly IHttpContextAccessor _accessor;
        private readonly StoragePaths _paths;
        private readonly WorkspaceStore _store;

        public RequestWorkspaceContext(IHttpContextAccessor accessor, StoragePaths paths, WorkspaceStore store)
        {
            _accessor = accessor;
            _paths = paths;
            _store = store;
        }

        private string WorkspaceId => _accessor.HttpContext?.Items[ItemKey] as string;

        public string DatabasePath => WorkspaceId == null ? _paths.TemplateDatabase : _store.DatabasePath(WorkspaceId);

        public string FilesRoot => WorkspaceId == null ? _paths.FilesRoot : _store.FilesRoot(WorkspaceId);
    }
}
