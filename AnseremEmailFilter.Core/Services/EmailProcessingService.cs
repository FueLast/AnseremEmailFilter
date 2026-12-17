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
            if ((email.To.Contains("@alfa.com") || email.Copy.Contains("@alfa.com"))
                && !email.To.Contains("v.vladislavovich@alfa.com")
                && !email.Copy.Contains("v.vladislavovich@alfa.com"))
            {
                email.Copy += "v.vladislavovich@alfa.com;";
            }
        }

    }
}
