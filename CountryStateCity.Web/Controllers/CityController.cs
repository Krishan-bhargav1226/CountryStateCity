using CountryStateCity.Application.DTO;
using CountryStateCity.Data.Cities;
using CountryStateCity.Data.Countries;
using CountryStateCity.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CountryStateCity.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        private readonly ICityRepository _city;
        public CityController(ICityRepository city)
        {
            _city = city;
        }
        [HttpPost]
        public async Task<int> Post(CreateUpdateCityDTO input)
        {
            var city = new City();
            city.CityName = input.CityName;
            city.UpdatedDate = DateTime.Now;

            await _city.CreateCity(city);
            return city.CityId;
        }
        [HttpGet]
        public async Task<List<City>> GetAll()
        {
            return await _city.GetAllCities();
        }

        [HttpGet("{id}")]
        public async Task<City> Get(int id)
        {
            return await _city.GetCity(id);
        }

        [HttpPut("{id}")]
        public async Task Put(int id, CreateUpdateCityDTO input)
        {
            var city = await _city.GetCity(id);
            if (city != null)
            {
                city.CityName = input.CityName;
                city.UpdatedDate = DateTime.Now;


            }
        }
        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await _city.DeleteCity(id);

        }
    }
}
