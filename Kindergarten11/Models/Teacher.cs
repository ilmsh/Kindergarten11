using System;
using System.ComponentModel;

namespace Kindergarten11.Models
{
	[Serializable]
	public class Teacher
	{
		[DisplayName("ID")]
		public int Id { get; set; }

		[DisplayName("Имя")]
		public string Name { get; set; }

		[DisplayName("Возраст")]
		public int Age { get; set; }

		[DisplayName("Контакты")]
		public ContactInfo Contact { get; set; }

		[DisplayName("Работа")]
		public WorkInfo Work { get; set; }
	}
}