using CountryStateCity.Application.Countries.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateCity.Application.Countries
{
    public interface ICountryApplication
    {
        Task<CountryDTO> CreateCountry(CreateUpdateCountryDTO country);
    }
}
