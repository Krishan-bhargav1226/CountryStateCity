using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateCity.Application.DTO
{
    public class CreateUpdateCityDTO
    {
        public int CityId { get; set; }

        public string CityName { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
