using System;
using System.ComponentModel;

namespace Kindergarten11.Models
{
	[Serializable]
	public class Group
	{
		[DisplayName("ID")]
		public int Id { get; set; }

		[DisplayName("Название")]
		public string Name { get; set; }

		[DisplayName("Количество детей")]
		public int ChildCount { get; set; }

		[DisplayName("Расписание")]
		public ScheduleInfo ScheduleInfo { get; set; }

		[DisplayName("Расположение")]
		public LocationInfo Location { get; set; }
	}
}