namespace aspnetcore.Models
{
    public class ClientUser
    {
        public int UserId { get; set; }
        public required string UserName { get; set; }

        public required string UserEmail { get; set; }
        public required string MobileNo { get; set; }



    }
}
