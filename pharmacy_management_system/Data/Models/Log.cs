namespace pharmacy_management_system.Data.Models
{
    public class Log
    {
        public int id {  get; set; }

        public string userId { get; set; }

        public virtual AppUser? appUser { get; set; }

        public string Action {  get; set; }

        public string Detailes { get; set; }

        public DateTime DateTime { get; set; } 
    }
}
