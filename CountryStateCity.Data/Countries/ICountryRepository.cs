using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CountryStateCity.Domain;

namespace CountryStateCity.Data.Countries
{
    public interface ICountryRepository
    {
    Task<Country> CreateCountry(Country country);
    Task<List<Country>> GetAllCountries();  
    Task<Country> GetCountry(int id);
    Task<Country> UpdateCountry(int id,Country country);
        Task DeleteCountry(int id);
    }
}
