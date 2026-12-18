using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AnseremEmailFilter.Core.Models;

namespace AnseremEmailFilter.Core.Services
{
    public class EmailProcessingService
    {

        public void Process(Email email)
        {

            bool hasAlfaException =
                email.To.Contains("s.sergeev@alfa.com") ||
                email.To.Contains("a.andreev@alfa.com") ||
                email.Copy.Contains("s.sergeev@alfa.com") ||
                email.Copy.Contains("a.andreev@alfa.com");

            if (hasAlfaException)
            {
                email.Copy = email.Copy.Replace("v.vladislavovich@alfa.com;", "");
            }

            if ((email.To.Contains("@alfa.com") || email.Copy.Contains("@alfa.com"))
                && !email.To.Contains("v.vladislavovich@alfa.com")
                && !email.Copy.Contains("v.vladislavovich@alfa.com")
                && !hasAlfaException)
            {
                email.Copy += "v.vladislavovich@alfa.com;";
            }


            bool hasTbankException =
                email.To.Contains("i.ivanov@tbank.ru") ||
                email.Copy.Contains("i.ivanov@tbank.ru");

            if (hasTbankException)
            {
                email.Copy = email.Copy.Replace("t.tbankovich@tbank.ru;", "");
                email.Copy = email.Copy.Replace("v.veronickovna@tbank.ru;", "");
            }

            if ((email.To.Contains("@tbank.ru") || email.Copy.Contains("@tbank.ru"))
                && !hasTbankException)
            {
                if (!email.To.Contains("t.tbankovich@tbank.ru")
                    && !email.Copy.Contains("t.tbankovich@tbank.ru"))
                {
                    email.Copy += "t.tbankovich@tbank.ru;";
                }

                if (!email.To.Contains("v.veronickovna@tbank.ru")
                    && !email.Copy.Contains("v.veronickovna@tbank.ru"))
                {
                    email.Copy += "v.veronickovna@tbank.ru;";
                }
            }

            if ((email.To.Contains("@vtb.ru") || email.Copy.Contains("@vtb.ru"))
                && !email.To.Contains("a.aleksandrov@vtb.ru")
                && !email.Copy.Contains("a.aleksandrov@vtb.ru"))
            {
                email.Copy += "a.aleksandrov@vtb.ru;";
            }
        }

    }
}
