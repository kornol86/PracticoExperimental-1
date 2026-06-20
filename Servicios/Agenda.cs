namespace Clinica
{
    public class Agenda
    {
        // Lista de pacientes registrados
        private Paciente[] pacientes = new Paciente[10];

        // Lista de turnos registrados
        private RegistroTurno[] turnos = new RegistroTurno[20];

        // Matriz para almacenar horarios disponibles
        private string[,] horarios = new string[5, 4];

        // Contador de pacientes registrados
        private int contadorPacientes = 0;

        // Contador de turnos registrados
        private int contadorTurnos = 0;

        public void AgregarPaciente(Paciente p)
        {
            // Verifica si aún hay espacio para registrar más pacientes
            if (contadorPacientes < pacientes.Length)
            {
                pacientes[contadorPacientes] = p;
                contadorPacientes++;
            }
            else
            {
                // Mensaje cuando ya no hay espacio disponible
                System.Console.WriteLine("No hay espacio para más pacientes.");
            }
        }

        public void AgendarTurno(int idPaciente, string fecha, string hora)
        {
            // Verifica si aún hay espacio para registrar más turnos
            if (contadorTurnos < turnos.Length)
            {
                turnos[contadorTurnos].IdPaciente = idPaciente;
                turnos[contadorTurnos].Fecha = fecha;
                turnos[contadorTurnos].Hora = hora;
                contadorTurnos++;
            }
            else
            {
                // Mensaje cuando ya no hay espacio disponible
                System.Console.WriteLine("No hay espacio para más turnos.");
            }
        }

        public void MostrarPacientes()
        {
            // Imprime la lista de pacientes
            System.Console.WriteLine("LISTA DE PACIENTES");

            for (int i = 0; i < contadorPacientes; i++)
            {
                pacientes[i].Mostrar();
            }
        }

        public void MostrarTurnos()
        {
            // Imprime la lista de turnos
            System.Console.WriteLine("TURNOS REGISTRADOS");

            for (int i = 0; i < contadorTurnos; i++)
            {
                turnos[i].Mostrar();
            }
        }

        public void BuscarPaciente(int id)
        {
            // Indica si el paciente fue encontrado
            bool encontrado = false;

            for (int i = 0; i < contadorPacientes; i++)
            {
                if (pacientes[i].Id == id)
                {
                    // Muestra la información del paciente encontrado
                    pacientes[i].Mostrar();
                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                // Mensaje cuando no se encuentra el paciente
                System.Console.WriteLine("Paciente no encontrado.");
            }
        }

        public void CargarHorarios()
        {
            // Nombres de los días de atención
            string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes" };

            // Horas disponibles
            string[] horas = { "08:00", "10:00", "14:00", "16:00" };

            for (int i = 0; i < dias.Length; i++)
            {
                for (int j = 0; j < horas.Length; j++)
                {
                    // Guarda cada combinación de día y hora
                    horarios[i, j] = $"{dias[i]} - {horas[j]}";
                }
            }
        }

        public void MostrarHorarios()
        {
            // Imprime la matriz de horarios
            System.Console.WriteLine("MATRIZ DE HORARIOS");

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    System.Console.Write(horarios[i, j] + "\t");
                }
                System.Console.WriteLine();
            }
        }
    }
}