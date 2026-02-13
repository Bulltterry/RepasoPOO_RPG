using System;
//Este es un rpg no lineal en donde puesdes crear tu propia historia... En albio oline jaja
namespace  Tarea1personajes
{
      
    // CLASE BASE ABSTRACCIÓN + HERENCIA
    // Representa un personaje general del juego
    
    class Personaje
    {
        // ENCAPSULACIÓN
        // get permite leer
        // protected set solo permite modificar dentro de la clase o hijas

        public string Nombre{get; set;}
        public int Vida {get; protected set;}
        public int Ataque {get; protected set;}
        public string Clase{get; set;}

        // Constructor base

        public Personaje(string nombre, int vida, int ataque, string clase)
        {
            Nombre = nombre;
            Vida = vida;
            Ataque = ataque;
            Clase = clase;
        }

        // POLIMORFISMO
        // virtual permite que clases hijas cambien este comportamiento

        public virtual int Atacar()
        {
            Random r = new Random();
            return r.Next(10, Ataque + 1);
        }

        // Metodo comun a todos los personajes

        public void Curarse()
        {
            Random r = new Random();
            int cura = r.Next(10, 21);
            Vida += cura;
            Console.WriteLine("Tu heroe se ha curado" + cura + "puntos de vida");
        }

        // Metodo para recibir daño

        public void RecibirDaño(int daño)
        {
         Vida -= daño;
         if (Vida < 0) Vida = 0;  
        } 

        // Metodo logico para saber si sigue vivo

        public bool Vivo() => Vida > 0;

    }

    
    // CLASES HIJAS HERENCIA
    // Cada clase hereda atributos y metodos de Personaje
    
    
    class Guerrero : Personaje
    {
        public Guerrero(string nombre) : base(nombre, 120, 35, "Guerrero") { }
    }

    class Mago : Personaje
    {
        public Mago(string nombre) : base(nombre, 90, 45, "Mago") { }
    }

    class Arquero : Personaje
    {
        public Arquero(string nombre) : base(nombre, 100, 30, "Arquero") { }
    }

    class ReyDemonio : Personaje
    {
        public ReyDemonio() : base("Rey Demonio", 150, 40, "Jefe Final") { }

        // override cambia el comportamiento del metodo heredado
        public override int Atacar()
        {
            Random r = new Random();
            return r.Next(15, Ataque + 1);
        }
    }
    
    // CLASE PRINCIPAL
    // Controla el flujo del programa
    
    class Program
    {
        static void Main()
        {
            // HISTORIA (INTERFAZ NARRATIVA)
            Console.WriteLine("====================================");
            Console.WriteLine("           EPISODIO FINAL            ");
            Console.WriteLine("====================================\n");

            Console.WriteLine("Durante siglos el mundo vivio en paz.");
            Console.WriteLine("Sin embargo despues de 1000 años, el Rey Demonio desperto de su prision.");
            Console.WriteLine("Y atormento el mundo que conosomos, muchos heroes calleron en batalla");
            Console.WriteLine("Pero hoy es el dia en que eso terminara, solo  un heroe puede detenerlo.\n");

            // MENU DE SELECCION
            Console.WriteLine("Seleccione el tipo de heroe:\n");
            Console.WriteLine("1. Guerrero  = Alta vida y ataque equilibrado");
            Console.WriteLine("2. Mago      = Ataque alto pero menos vida");
            Console.WriteLine("3. Arquero   = Rapidez y precision");

            Console.Write("\nOpcion: ");
            int op = int.Parse(Console.ReadLine());

            Console.Write("Nombre del heroe: ");
            string nombre = Console.ReadLine();

            // POLIMORFISMO
            // variable tipo Personaje puede guardar cualquier clase hija

            Personaje heroe;

            switch (op)
            {
                case 1: heroe = new Guerrero(nombre); break;
                case 2: heroe = new Mago(nombre); break;
                case 3: heroe = new Arquero(nombre); break;
                default: heroe = new Guerrero(nombre); break;
            }

            // Se crea el enemigo

            ReyDemonio boss = new ReyDemonio();

            Console.WriteLine("\nEl heroe " + heroe.Clase + " " + heroe.Nombre + " entra al castillo.");
            Console.WriteLine("Luego de enfrentarse a sus Generales al fin te encuentras con");
            Console.WriteLine("El Rey Demonio, aparece frente a ti .");
            Console.WriteLine("Rie, ja ja ja, HASTA QUE APARECES heroe");

            
            // BUCLE DE COMBATE LOGICA DEL JUEGO
            
            while (heroe.Vivo() && boss.Vivo())
            {
                Console.WriteLine("\n----------- ESTADO ACTUAL -----------");
                Console.WriteLine("Vida Heroe: " + heroe.Vida);
                Console.WriteLine("Vida Rey Demonio: " + boss.Vida);

                Console.WriteLine("\n1. Atacar");
                Console.WriteLine("2. Curarse");
                Console.Write("Accion: ");

                int accion = int.Parse(Console.ReadLine());

                if (accion == 1)
                {
                    int daño = heroe.Atacar();
                    boss.RecibirDaño(daño);
                    Console.WriteLine("El heroe ataco y causo " + daño + " de daño.");
                }
                else if (accion == 2)
                {
                    heroe.Curarse();
                }
                else
                {
                    Console.WriteLine("Accion invalida. Pierde el turno.");
                }

                if (!boss.Vivo()) break;

                Console.WriteLine("\nTurno del Rey Demonio.");
                int dañoBoss = boss.Atacar();
                heroe.RecibirDaño(dañoBoss);
                Console.WriteLine("El Rey Demonio ataco e hizo " + dañoBoss + " de daño.");
            }

            // RESULTADO FINAL
            Console.WriteLine("\n============== RESULTADO FINAL ==============");

            if (heroe.Vivo())
         {
            Console.WriteLine("\nEl Rey Demonio cae de rodillas, debilitado.");
            Console.WriteLine("Su poder oscuro comienza a desvanecerse lentamente.");
            Console.WriteLine("\nRey Demonio: Esto... no puede ser...");
            Console.WriteLine("Rey Demonio: ¿Derrotado por un simple mortal...?");

            Console.WriteLine("\nEl castillo oscuro empieza a derrumbarse.");
            Console.WriteLine("La luz vuelve al cielo y el viento sopla con calma.");

            Console.WriteLine("\nEl heroe " + heroe.Nombre + " ha derrotado al Rey Demonio.");
            Console.WriteLine("La paz regresa al mundo y su nombre sera recordado por generaciones.");

            Console.WriteLine("\nFIN VERDADERO: EL SALVADOR DEL MUNDO");
        }
        else
        {
            Console.WriteLine("\nEl heroe cae al suelo sin fuerzas.");
            Console.WriteLine("El Rey Demonio observa en silencio y luego rie.");

            Console.WriteLine("\nRey Demonio: El destino del mundo estaba decidido desde el principio.");

            Console.WriteLine("\nLas sombras cubren el cielo.");
            Console.WriteLine("Las ciudades caen una por una.");
            Console.WriteLine("La esperanza desaparece.");

            Console.WriteLine("\nEl nombre del heroe sera olvidado...");
            Console.WriteLine("Y el mundo entrara en una era eterna de oscuridad.");

            Console.WriteLine("\nFINAL OSCURO: EL MUNDO HA CAIDO");
            
            Console.WriteLine("GAME OVER");
        
            }
        }
    }
}