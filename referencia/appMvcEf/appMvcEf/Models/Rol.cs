namespace appMvcEf.Models
{
    public class Rol
    {
        public int RolId { get; set; }
        public string RolName { get; set; }
        public ICollection<User>? Users { get; set; }
    }
}
