using System;

namespace TransporteUrbano
{
    // Clase abstracta Vehiculo
    abstract class Vehiculo
    {
        // Propiedades públicas
        public string Placa { get; private set; }
        public int CapacidadPasajeros { get; private set; }
        public double VelocidadMaxima { get; private set; }
        public double KmRecorridos { get; private set; }

        // Constructor
        public Vehiculo(string placa, int capacidad, double velocidad)
        {
            Placa = placa;
            CapacidadPasajeros = capacidad;
            VelocidadMaxima = velocidad;
            KmRecorridos = 0;
        }

        // Método para recorrer kilómetros
        public void RecorrerKilometros(double km)
        {
            if (km > 0)
                KmRecorridos += km;
        }

        // Métodos abstractos
        public abstract double CalcularCostoViaje();
        public abstract void MostrarInformacion();
    }

    // Clase BusUrbano
    class BusUrbano : Vehiculo
    {
        private double tarifaPorKm;

        public BusUrbano(string placa, int capacidad, double velocidad, double tarifa)
            : base(placa, capacidad, velocidad)
        {
            tarifaPorKm = tarifa;
        }

        public override double CalcularCostoViaje()
        {
            return KmRecorridos * tarifaPorKm;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("===== BUS URBANO =====");
            Console.WriteLine($"Placa: {Placa}");
            Console.WriteLine($"Capacidad: {CapacidadPasajeros} pasajeros");
            Console.WriteLine($"Velocidad Máxima: {VelocidadMaxima} km/h");
            Console.WriteLine($"Kilómetros recorridos: {KmRecorridos} km");
            Console.WriteLine($"Costo total del viaje: L {CalcularCostoViaje():F2}");
            Console.WriteLine();
        }
    }

    // Clase Taxi
    class Taxi : Vehiculo
    {
        private double tarifaBase;
        private double tarifaPorKm;

        public Taxi(string placa, int capacidad, double velocidad, double tarifaBase, double tarifaKm)
            : base(placa, capacidad, velocidad)
        {
            this.tarifaBase = tarifaBase;
            tarifaPorKm = tarifaKm;
        }

        public override double CalcularCostoViaje()
        {
            return tarifaBase + (KmRecorridos * tarifaPorKm);
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("===== TAXI =====");
            Console.WriteLine($"Placa: {Placa}");
            Console.WriteLine($"Capacidad: {CapacidadPasajeros} pasajeros");
            Console.WriteLine($"Velocidad Máxima: {VelocidadMaxima} km/h");
            Console.WriteLine($"Kilómetros recorridos: {KmRecorridos} km");
            Console.WriteLine($"Costo total del viaje: L {CalcularCostoViaje():F2}");
            Console.WriteLine();
        }
    }

    // Clase BicicletaElectrica
    class BicicletaElectrica : Vehiculo
    {
        private double costoEnergiaPorKm;

        public BicicletaElectrica(string placa, int capacidad, double velocidad, double costoEnergia)
            : base(placa, capacidad, velocidad)
        {
            costoEnergiaPorKm = costoEnergia;
        }

        public override double CalcularCostoViaje()
        {
            return KmRecorridos * costoEnergiaPorKm;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("===== BICICLETA ELÉCTRICA =====");
            Console.WriteLine($"Placa: {Placa}");
            Console.WriteLine($"Capacidad: {CapacidadPasajeros} pasajero");
            Console.WriteLine($"Velocidad Máxima: {VelocidadMaxima} km/h");
            Console.WriteLine($"Kilómetros recorridos: {KmRecorridos} km");
            Console.WriteLine($"Costo total del viaje: L {CalcularCostoViaje():F2}");
            Console.WriteLine();
        }
    }

    // Clase Program
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nombre: Rony Daniel Vásquez Vásquez");
            Console.WriteLine("Número de cuenta: 20231930060");
            Console.WriteLine("====================================\n");

            BusUrbano bus = new BusUrbano("BUS123", 40, 80, 2.5);
            Taxi taxi = new Taxi("TAXI456", 4, 120, 5, 1.5);
            BicicletaElectrica bici = new BicicletaElectrica("BICI789", 1, 25, 0.8);

            // Simulación de viajes
            bus.RecorrerKilometros(10);
            taxi.RecorrerKilometros(10);
            bici.RecorrerKilometros(10);

            bus.RecorrerKilometros(30);
            taxi.RecorrerKilometros(30);
            bici.RecorrerKilometros(30);

            bus.MostrarInformacion();
            taxi.MostrarInformacion();
            bici.MostrarInformacion();

            Console.WriteLine("Fin de la simulación de viajes.");
            Console.ReadLine();
        }
    }
}
