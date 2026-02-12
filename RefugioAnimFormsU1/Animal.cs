using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RefugioAnimFormsU1
{
    public class Animal
    {
        public string Nombre { get; set; } = "";
        public int Edad { get; set; }

        public string Especie { get; set; } = "";

        public override string ToString()
        {
            return $"[{Especie}] {Nombre} - {Edad} años"; 
        }

    }

    public class Perro : Animal
    {
        public Perro(string n, int e)
        {
            Nombre = n;
            Edad = e;
            Especie = "Perro";

        }
    }

    public class  Gato : Animal
    {
        public Gato(string n, int e)
        {
            Nombre = n;
            Edad = e;
            Especie = "Gato";
        }
    }

    public class Tortuga : Animal
    {
        public Tortuga(string n, int e)
        {
            Nombre = n;
            Edad = e;
            Especie = "Tortuga";
        }
    }   

    public class Conejo : Animal
    {
        public Conejo(string n, int e)
        {
            Nombre = n;
            Edad = e;
            Especie = "Conejo";
        }
    }   

    public class Hamster : Animal
    {
        public Hamster(string n, int e)
        {
            Nombre = n;
            Edad = e;
            Especie = "Hamster";
        }
    }   

    public class Loro : Animal
    {
        public Loro(string n, int e)
        {
            Nombre = n;
            Edad = e;
            Especie = "Loro";
        }
    }   
}
