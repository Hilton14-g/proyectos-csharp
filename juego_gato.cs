using System;

namespace ProyectosCSharp
{
    class JuegoGato
    {
        static char[,] tablero = new char[3, 3];
        static char jugadorActual = 'X';
        
        static void Main(string[] args)
        {
            Console.WriteLine("=== Juego del Gato (Tic-Tac-Toe) ===");
            Console.WriteLine("=====================================");
            
            InicializarTablero();
            bool juegoTerminado = false;
            
            while (!juegoTerminado)
            {
                Console.Clear();
                MostrarTablero();
                Console.WriteLine($"\nTurno del jugador {jugadorActual}");
                
                Console.Write("Elige fila (1-3): ");
                int fila = int.Parse(Console.ReadLine()) - 1;
                
                Console.Write("Elige columna (1-3): ");
                int columna = int.Parse(Console.ReadLine()) - 1;
                
                if (fila >= 0 && fila < 3 && columna >= 0 && columna < 3 && tablero[fila, columna] == ' ')
                {
                    tablero[fila, columna] = jugadorActual;
                    
                    if (VerificarGanador())
                    {
                        Console.Clear();
                        MostrarTablero();
                        Console.WriteLine($"\n¡¡¡Jugador {jugadorActual} ha ganado!!! 🎉");
                        juegoTerminado = true;
                    }
                    else if (VerificarEmpate())
                    {
                        Console.Clear();
                        MostrarTablero();
                        Console.WriteLine("\n¡Es un empate! 🤝");
                        juegoTerminado = true;
                    }
                    else
                    {
                        jugadorActual = jugadorActual == 'X' ? 'O' : 'X';
                    }
                }
                else
                {
                    Console.WriteLine("Movimiento inválido. Intenta de nuevo.");
                    Console.WriteLine("Presiona cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
            
            Console.WriteLine("\n¿Quieres jugar de nuevo? (s/n): ");
            string respuesta = Console.ReadLine();
            if (respuesta.ToLower() == 's')
            {
                InicializarTablero();
                jugadorActual = 'X';
                juegoTerminado = false;
                Main(new string[0]);
            }
        }
        
        static void InicializarTablero()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    tablero[i, j] = ' ';
                }
            }
        }
        
        static void MostrarTablero()
        {
            Console.WriteLine("     1   2   3");
            Console.WriteLine("   +---+---+---+");
            for (int i = 0; i < 3; i++)
            {
                Console.Write($" {i + 1} |");
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($" {tablero[i, j]} |");
                }
                Console.WriteLine("\n   +---+---+---+");
            }
        }
        
        static bool VerificarGanador()
        {
            // Verificar filas
            for (int i = 0; i < 3; i++)
            {
                if (tablero[i, 0] != ' ' && tablero[i, 0] == tablero[i, 1] && tablero[i, 1] == tablero[i, 2])
                    return true;
            }
            
            // Verificar columnas
            for (int j = 0; j < 3; j++)
            {
                if (tablero[0, j] != ' ' && tablero[0, j] == tablero[1, j] && tablero[1, j] == tablero[2, j])
                    return true;
            }
            
            // Verificar diagonales
            if (tablero[0, 0] != ' ' && tablero[0, 0] == tablero[1, 1] && tablero[1, 1] == tablero[2, 2])
                return true;
            
            if (tablero[0, 2] != ' ' && tablero[0, 2] == tablero[1, 1] && tablero[1, 1] == tablero[2, 0])
                return true;
            
            return false;
        }
        
        static bool VerificarEmpate()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (tablero[i, j] == ' ')
                        return false;
                }
            }
            return true;
        }
    }
}
