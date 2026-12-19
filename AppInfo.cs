namespace CurePaymentCalculator
{
    //Holds the app version shown by /health
    public class AppInfo
    {
        public string Version { get; }

        public AppInfo(string version) => Version = version;
    }
}
