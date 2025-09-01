using CountryStateCity.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateCity.Data.Cities
{
    public interface ICityRepository
    {
        Task<City> CreateCity(City city);
        Task<List<City>> GetAllCities();
        Task<City> GetCity(int id);
        Task<City> UpdateCity(int id, City city);
        Task DeleteCity(int id);
       /* Task UpdateCity(City city);*/
    }
}
