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
        }

    }
}
