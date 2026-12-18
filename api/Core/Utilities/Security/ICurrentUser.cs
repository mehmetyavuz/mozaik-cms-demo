namespace Core.Utilities.Security
{
    /// <summary>İsteği yapan kullanıcının token'dan okunan bilgileri.</summary>
    public interface ICurrentUser
    {
        string UserName { get; }

        /// <summary>Kullanıcının giriş yaptığı sitenin alan adı.</summary>
        string Domain { get; }
    }
}
