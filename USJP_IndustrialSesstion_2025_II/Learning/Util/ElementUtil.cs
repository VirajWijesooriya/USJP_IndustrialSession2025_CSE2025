using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USJP_IndustrialSesstion_2025_II.Learning.Util
{
    internal class ElementUtil
    {
        public static bool IsElementDisplayed(IWebElement element)
        {
            try
            {
                return element != null && element.Displayed;
            }
            catch
            {
                return false;
            }
        }
    }
}
