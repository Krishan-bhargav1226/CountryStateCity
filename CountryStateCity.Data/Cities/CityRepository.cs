using CountryStateCity.Data.Data;
using CountryStateCity.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateCity.Data.Cities
{
    public class CityRepository:ICityRepository
    {    
        
            private readonly ProjectContext _context;

            public CityRepository(ProjectContext context)
            {
                _context = context;
            }

            public async Task<City> CreateCity(City city)
            {
                _context.Add(city);
                await _context.SaveChangesAsync();
                return city;
            }

            public async Task<List<City>> GetAllCities()
            {
                return await _context.Cities.ToListAsync();
            }

            public async Task<City> GetCity(int id)
            {
                return await _context.Cities.FindAsync(id);
            }

            public async Task<City> UpdateCity(int id, City input)
            {
                City city = await _context.Cities.FindAsync(id);
                if (city != null)
                {
                    city.CityName = input.CityName;
                    city.CityId = input.CityId; 
                    city.UpdatedDate = DateTime.Now;
                    _context.Update(city);
                    await _context.SaveChangesAsync();
                }
                return city;
            }

            public async Task DeleteCity(int id)
            {
                City city = await _context.Cities.FindAsync(id);
                if (city != null)
                {
                    _context.Remove(city);
                    await _context.SaveChangesAsync();
                }
            }
        }
    }

