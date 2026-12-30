namespace CurrencyExchangeApp
{
    public interface IPage { string Title { get; } }

    // الأساس المشترك للصفحات. ليس abstract حتى يفتحه مصمم Visual Studio
    public class PageForm : RtlForm, IPage
    {
        public virtual string Title { get { return ""; } }
    }
}
