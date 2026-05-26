using System.Collections.Generic;

namespace MyVaccine.WebApi.Dtos.Vaccine
{
    public class VaccineResponseDto
    {
        public int VaccineId { get; set; }
        public string Name { get; set; }
        public List<int> CategoryIds { get; set; }
        public bool RequiresBooster { get; set; }
    }
}