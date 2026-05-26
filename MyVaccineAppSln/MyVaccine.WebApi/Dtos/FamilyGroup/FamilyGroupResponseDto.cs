namespace MyVaccine.WebApi.Dtos.FamilyGroup
{
    public class FamilyGroupResponseDto
    {
        public int FamilyGroupId { get; set; }
        public string Name { get; set; }
        public List<int> UserIds { get; set; }  // Esto es List<int>, no List<User>
    }
}