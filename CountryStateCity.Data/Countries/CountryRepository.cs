using CountryStateCity.Data.Data;
using CountryStateCity.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateCity.Data.Countries
{
    public class CountryRepository : ICountryRepository
    {
        private readonly ProjectContext _context;
        public CountryRepository(ProjectContext context)
        {
            _context = context;

        }
        public async Task<Country> CreateCountry(Country country)
        {
            _context.Add(country);
             await _context.SaveChangesAsync();

            return country;
        }
        public async Task<List<Country>> GetAllCountries()
        {
            return await _context.Countries.ToListAsync();
        }
        public async Task<Country> GetCountry(int id )
        {
            return await _context.Countries.FindAsync(id);
        }
      
        public async Task<Country> UpdateCountry(int id, Country input)
        {
            Country country = await _context.Countries.FindAsync(id);
            if (country != null)
            {
                country.Name = input.Name;
                country.UpdatedDate = DateTime.Now;
                _context.Update(country);
                await _context.SaveChangesAsync();
            }
            return country;
        }
        public async Task DeleteCountry(int id) { 
            Country country = _context.Countries.Find(id);
            if (country != null) 
            {
                _context.Remove(country);
                await _context.SaveChangesAsync();
            }
        

        }


    }
}
