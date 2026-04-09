namespace Kindergarten11.Models
{
	public class ParentInfo
	{
		public string MotherName { get; set; }
		public string FatherName { get; set; }
		public override string ToString()
		{
			return $"Мама: {MotherName}, Папа: {FatherName}";
		}
	}
}