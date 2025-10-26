using System;

namespace PsiQ.Models
{
	public class Agendamento
	{
		public int Id { get; set; }
        public String Paciente { get; set; } = string.Empty;
        public  DateOnly Data { get; set; }
        public TimeOnly Hora { get; set; }
    }
}
