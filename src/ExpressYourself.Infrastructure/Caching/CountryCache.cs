using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;

namespace ExpressYourself.Infrastructure.Caching
{

    public interface ICountryCache
    {
        void Set(Country country);
        void Evict(CountryTwoLetterCode countryTwoLetterCode);
        Country? Get(CountryTwoLetterCode code);
    }

    public class CountryCache : ICountryCache
    {
        private readonly string _cacheKey = "country:";
        private readonly ICache _cache;


        public CountryCache(ICache cache) => _cache = cache;

        public void Set(Country country)
        {
            _cache.Set(GetHashKey(country.TwoLetterCode), country);
        }
        public void Evict(CountryTwoLetterCode countryTwoLetterCode)
        {
            _cache.Remove(GetHashKey(countryTwoLetterCode));
        }

        public Country? Get(CountryTwoLetterCode code)
            => _cache.TryGet<Country>(GetHashKey(code), out var country) ? country : null;

        private string GetHashKey(CountryTwoLetterCode twoLetterCode)
            => $"{_cacheKey}{twoLetterCode}";

    }
}

