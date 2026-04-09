namespace Kindergarten11.Models
{
	public class LocationInfo
	{
		public string Building { get; set; }
		public string Floor { get; set; }
		public string Wing { get; set; }
		public override string ToString()
		{
			return $"Корпус {Building}, {Floor} этаж, {Wing} крыло";
		}
	}
}