namespace Kindergarten11.Models
{
	public class AddressInfo
	{
		public string City { get; set; }
		public string Street { get; set; }
		public string HouseNumber { get; set; }
		public override string ToString()
		{
			return $"{City}, ул. {Street}, д. {HouseNumber}";
		}
	}
}