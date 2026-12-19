namespace CurePaymentCalculator.Options
{
    public class SiteOptions
    {
        public string SiteName { get; set; } = "Cure Payment Calculator";

        //Feature flag: shows or hides the interest breakdown table
        public bool ShowInterestBreakdown { get; set; } = false;

        //Added to the federal short-term rate
        public decimal AddedPercent { get; set; } = 6;

        public List<FederalRate> FederalRates { get; set; } = new();
    }

    //The federal short-term rate and the date it took effect
    public class FederalRate
    {
        public DateTime StartDate { get; set; }
        public decimal Percent { get; set; }
    }
}