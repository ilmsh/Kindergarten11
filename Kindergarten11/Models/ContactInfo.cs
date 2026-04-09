namespace Kindergarten11.Models
{
	public class ContactInfo
	{
		public string Phone { get; set; }
		public string Email { get; set; }
		public override string ToString()
		{
			return $"Тел: {Phone}, Email: {Email}";
		}
	}
}