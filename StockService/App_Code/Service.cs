using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using Newtonsoft.Json.Linq;
using System.Net.Http;

// NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service" in code, svc and config file together.
public class Service : IService
{
    public double GetStockPrice(string symbol)
    {
        symbol = symbol.Trim().ToUpper();
        string apiKey = "57c8afb292aa42b7adec6fabbe294897";
        string urlprice = "https://api.twelvedata.com/price?symbol=" + symbol + "&apikey=" + apiKey;
        

        try
        {
            HttpClient client = new HttpClient();
            string jsonp = client.GetStringAsync(urlprice).GetAwaiter().GetResult();

            JObject datap = JObject.Parse(jsonp);
            string price = datap["price"] != null ? datap["price"].ToString() : null;

            return double.Parse(price);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return -1;
        }
    }
}
