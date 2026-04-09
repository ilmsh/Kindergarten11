namespace Kindergarten11.Models
{
	public class WorkInfo
	{
		public string Experience { get; set; }
		public string Education { get; set; }
		public string Category { get; set; }
		public override string ToString()
		{
			return $"Опыт: {Experience}, {Education}, {Category}";
		}
	}
}