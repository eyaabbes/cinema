namespace ASPCoreFirstApp.Models
{
    public class CustomerViewModel
    {   //cest c quo on veut recuperer
        public string Name { get; set; } = "";
        public string? Email { get; set; }
        public string MembershipName { get; set; } = "";
        public int DiscountPercent { get; set; }
    }
}