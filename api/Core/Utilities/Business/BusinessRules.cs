using Core.Utilities.Result;

namespace Core.Utilities.Business
{
    public static class BusinessRules
    {
        /// <summary>
        /// Kuralları sırayla çalıştırır; ilk başarısız kuralın sonucunu döner.
        /// Hepsi geçerse başarılı sonuç döner.
        /// </summary>
        public static IResult Run(params IResult[] logics)
        {
            foreach (var logic in logics)
            {
                if (logic != null && !logic.Success)
                {
                    return logic;
                }
            }
            return new SuccessResult();
        }
    }
}
