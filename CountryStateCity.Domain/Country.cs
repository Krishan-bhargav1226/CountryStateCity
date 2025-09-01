using System.ComponentModel.DataAnnotations;

namespace CountryStateCity.Domain;

public class Country
{
    [Key]
    public int Id { get; set; }

    public string Name { get; set; }

    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }

}
