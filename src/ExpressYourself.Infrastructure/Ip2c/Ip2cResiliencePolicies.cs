using Polly;
using Polly.Timeout;

namespace ExpressYourself.Infrastructure.Ip2c
{
    public static class Ip2cResiliencePolicies
    {
        public static IAsyncPolicy<HttpResponseMessage> Combined()
        {
            var retry = Policy
            .Handle<HttpRequestException>()
            .Or<TimeoutRejectedException>() // kane ta timeouts na ksanaginontai retry.
            .OrResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
            .WaitAndRetryAsync(3, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt))); // se kathe attempt poy tha kanei tha exei ena delay 2, 4, 8 secs ana prospathia 


            var circuitBreaker = Policy
            .Handle<HttpRequestException>()
            .Or<TimeoutRejectedException>() // to idio gia auto opos sto retry
            .OrResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
            .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30)); // an apotuxei 5 fores meta apo autes ths fores
                                                               //ksana prospathise se 30s

            var timeout = Policy.TimeoutAsync<HttpResponseMessage>(TimeSpan.FromSeconds(10)); // se kathe time-out ksanaprospathise ksana se 10s

            return Policy.WrapAsync(retry, circuitBreaker, timeout);
        }
    }
}
