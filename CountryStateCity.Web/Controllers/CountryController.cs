using CountryStateCity.Application.Countries.DTO;
using CountryStateCity.Data.Countries;
using CountryStateCity.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Metrics;

namespace CountryStateCity.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ICountryRepository _country; 
        public CountryController(ICountryRepository country)
        {
            _country = country;
        }
        [HttpPost]
        public async Task<int> Post(CreateUpdateCountryDTO input)
        {
            var country = new Country();
            country.Name = input.Name;
            country.CreatedDate=DateTime.Now;

            await _country.CreateCountry(country);
            return country.Id;
        }
        [HttpGet]
        public async Task<List<Country>>GetAll() 
        {
            return await _country.GetAllCountries();
        }
        [HttpGet("{id}")]
        public async Task<Country> Get(int id)
        {
            return await _country.GetCountry(id);

        }
        [HttpPut("{id}")]
        public async Task Put(int id, CreateUpdateCountryDTO input)
        {
            var country = await _country.GetCountry(id);
            country.Name = input.Name;
            country.UpdatedDate = DateTime.Now;
        }
        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await _country.DeleteCountry(id);

        }
    }
}

