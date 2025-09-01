using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateCity.Application.Countries.DTO
{
    public class CreateUpdateCountryDTO
    {
        /*[Required(ErrorMessage = "Name is Required !!!")]
        [MaxLength(10, ErrorMessage = "len is greater then 10")]*/
        public string Name { get; set; }
        
    }
}
