using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;

// NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service" in code, svc and config file together.
public class CurrencyConversionService : ICurrencyConversionService
{

    private string apiKey = "1f0637c315a31cae3e136bac5dda6596";

    string[] currencies =
    {
        "AED",
        "AFN",
        "ALL",
        "AMD",
        "ANG",
        "AOA",
        "ARS",
        "AUD",
        "AWG",
        "AZN",
        "BAM",
        "BBD",
        "BDT",
        "BGN",
        "BHD",
        "USD",
        "BTC",
        "EUR",
        "GBP",
        "MXN"
    };

    public string[] getAllCurrencies()
    {
        return currencies;
    }

    private bool currencyExists(string currency)
    {
        for (int i = 0; i < currencies.Length; i++)
        {
            if (currency == currencies[i])
            {
                return true;
            }
        }
        return false;
    }

    public async Task<float> convert(string oldCurrency, string newCurrency, float amount)
    {
        if (currencyExists(oldCurrency) && currencyExists(newCurrency))
        {
            //Start API Request
            string endpointRequest = "https://api.exchangerate.host/convert?access_key=" + apiKey + "&from=" + oldCurrency + "&to=" + newCurrency + "&amount=" + amount;
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(endpointRequest);
                    response.EnsureSuccessStatusCode();

                    string responseBody = await response.Content.ReadAsStringAsync();
                    var data = JsonSerializer.Deserialize<dynamic>(responseBody);

                    float rtn_val = float.Parse(data.result);
                    return rtn_val;

                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine("Request Error " + e.Message);
                }
                catch (JsonException e)
                {
                    Console.WriteLine("JSON parsing Error: " + e.Message);
                }
            }
        }
        return -2.0f;
    }
}

