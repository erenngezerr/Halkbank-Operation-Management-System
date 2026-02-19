using Halkbank.OperationManagement.Business.Abstract;
using Halkbank.OperationManagement.Entities.ComplexTypes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.Business.Concrete.Services
{
    public class ExchangeService : IExchangeService
    {

        private const string apiUrl_USD = "https://v6.exchangerate-api.com/v6/YOUR_API_KEY_HERE/latest/USD";

        public async Task<(decimal Usd, decimal Eur, decimal Gbp)> GetRatesAsync()
        {

            using(HttpClient client = new HttpClient())
            {

                try
                {
                    var response = await client.GetStringAsync(apiUrl_USD); //Cevabı Alıyoruz

                    var rates = JsonConvert.DeserializeObject<ExchangeRateResponse>(response); //Gelen JSON'u Entities Katmanındaki Response'ye Atıyoruz.

                    if(rates != null && rates.conversion_rates != null)
                    {
                        decimal usdToTry = rates.conversion_rates["TRY"]; //1 DOLAR KAÇ TL
                        decimal usdToEur = rates.conversion_rates["EUR"]; //1 DOLAR KAÇ EUR
                        decimal usdToGbp = rates.conversion_rates["GBP"]; //1 DOLAR KAÇ GBP

                        return (usdToTry, usdToTry / usdToEur, usdToTry / usdToGbp);   
                    }
                }
                catch
                {
                    return (0, 0, 0);
                }
            }
            return (0, 0, 0);
        }
    }
}
