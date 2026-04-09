namespace Kindergarten11.Models
{
	public class ScheduleInfo
	{
		public string TeacherName { get; set; }
		public string RoomNumber { get; set; }
		public override string ToString()
		{
			return $"Воспитатель: {TeacherName}, комн. {RoomNumber}";
		}
	}
}