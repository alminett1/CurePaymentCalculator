using CurePaymentCalculator.Models;
using CurePaymentCalculator.Options;
using Microsoft.Extensions.Options;

namespace CurePaymentCalculator.Services
{
    //One row of the breakdown: days that share the same rate
    public class InterestPeriod
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public int Days { get; set; }
        public decimal Percent { get; set; }
        public decimal Interest { get; set; }
    }

    public class InterestCalculator
    {
        private readonly SiteOptions _options;

        //Constructor
        public InterestCalculator(IOptions<SiteOptions> options) => _options = options.Value;

        //The earliest payday the rate list covers
        public DateTime FirstRateDate => _options.FederalRates.Min(r => r.StartDate);

        //Total interest for a case
        public decimal GetInterest(CureCase c) => GetPeriods(c).Sum(p => p.Interest);

        //Underpayment plus interest
        public decimal GetCurePayment(CureCase c) => c.Underpayment + GetInterest(c);

        //Compounds interest daily and groups the days by rate
        public List<InterestPeriod> GetPeriods(CureCase c)
        {
            var periods = new List<InterestPeriod>();
            decimal balance = c.Underpayment;
            decimal lastRounded = c.Underpayment;

            //Payday is day 0, so the first day of interest is the next day
            for (var day = c.Payday.Date.AddDays(1); day <= c.CurePaymentDate.Date; day = day.AddDays(1))
            {
                decimal percent = GetPercent(day);

                //Start a new row when the rate changes
                if (periods.Count == 0 || periods[^1].Percent != percent)
                    periods.Add(new InterestPeriod { From = day, Percent = percent });

                //Add one day of interest to the balance
                int daysInYear = DateTime.IsLeapYear(day.Year) ? 366 : 365;
                balance += balance * (percent / 100) / daysInYear;

                //Update the current row
                var row = periods[^1];
                row.To = day;
                row.Days++;
                decimal rounded = Math.Round(balance, 2);
                row.Interest += rounded - lastRounded;
                lastRounded = rounded;
            }
            return periods;
        }

        //Federal short-term rate in effect that day, plus 6
        private decimal GetPercent(DateTime day)
        {
            var rate = _options.FederalRates
                .Where(r => r.StartDate <= day)
                .OrderByDescending(r => r.StartDate)
                .First();
            return rate.Percent + _options.AddedPercent;
        }
    }
}