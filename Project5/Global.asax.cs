using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using System.Net.Http;

namespace Project5
{
	public class Global : System.Web.HttpApplication
	{

		protected void Application_Start(object sender, EventArgs e)
		{
			Application["currCurrency"] = "USD";

			Dictionary<string, double> usdRates = new Dictionary<string, double>();
			Project5.currencyConvertService.CurrencyConversionServiceClient client = new Project5.currencyConvertService.CurrencyConversionServiceClient();
			usdRates["USD"] = 1;
            try
            {
                usdRates["EUR"] = client.convert("USD", "EUR", 1);
                usdRates["GBP"] = client.convert("USD", "GBP", 1);
            }
            catch (Exception)
            {
                usdRates["EUR"] = .88;
                usdRates["GBP"] = .74;
            }
            finally
            {
                client.Close();
            }
            // Save the dictionary into Application[]
            Application["usdRates"] = usdRates;
        }
		
		protected void Session_Start(object sender, EventArgs e) 
		{

		}

		protected void Application_BeginRequest(object sender, EventArgs e) 
		{

		}

		protected void Application_AuthenticateRequest(object sender, EventArgs e) 
		{

		}

		protected void Application_Error(object sender, EventArgs e) 
		{

		}

		protected void Session_End(object sender, EventArgs e) 
		{

		}

		protected void Application_End(object sender, EventArgs e) 
		{

		}
	}
}
