namespace Clinica
{
    class Program
    {
        static void Main(string[] args)
        {
            // Crea la agenda
            Agenda agenda = new Agenda();

            // Carga los horarios disponibles
            agenda.CargarHorarios();

            // Pacientes de ejemplo
            agenda.AgregarPaciente(new Paciente(1, "Gabriela Pérez", 30));
            agenda.AgregarPaciente(new Paciente(2, "Mauricio López", 25));
            agenda.AgregarPaciente(new Paciente(3, "Andrea Gómez", 40));

            // Trnos de ejemplo
            agenda.AgendarTurno(1, "10/06/2026", "08:00");
            agenda.AgendarTurno(2, "10/06/2026", "10:00");
            agenda.AgendarTurno(3, "11/06/2026", "14:00");

            int opcion;

            do
            {
                // Menú principal del sistema
                System.Console.WriteLine("---------CLÍNICA UEA FUTURO---------");
                System.Console.WriteLine("1. Ver Pacientes");
                System.Console.WriteLine("2. Ver Turnos");
                System.Console.WriteLine("3. Buscar Paciente");
                System.Console.WriteLine("4. Ver Matriz de Horarios");
                System.Console.WriteLine("0. Salir");
                System.Console.Write("Seleccione una opción: ");
                string? opcionInput = System.Console.ReadLine();
                if (!int.TryParse(opcionInput, out opcion))
                {
                    opcion = -1;
                }

                switch (opcion)
                {
                    case 1:
                        agenda.MostrarPacientes();
                        break;
                    case 2:
                        agenda.MostrarTurnos();
                        break;
                    case 3:
                        System.Console.Write("Ingrese ID del paciente: ");
                        string? idInput = System.Console.ReadLine();
                        if (!int.TryParse(idInput, out int id))
                        {
                            id = -1;
                        }
                        agenda.BuscarPaciente(id);
                        break;
                    case 4:
                        agenda.MostrarHorarios();
                        break;
                }
            } while (opcion != 0);
        }
    }
}