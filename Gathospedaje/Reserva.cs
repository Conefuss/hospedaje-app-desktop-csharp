using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Gathospedaje
{
    [Serializable]
    public class Reserva : IComparable
    {
        bool original;
        long nroReserva;
        string direccion;
        int numeroPropiedad;
        int numeroInquilinos;
        string datosInquilino;
        DateTime fechaReserva;
        DateTime checkIn;
        DateTime checkOut;
        double costoPorDia;
        double costoTotal;
        int habitacion;
        Propiedad propiedad;
        Cliente cliente;

        public Propiedad Propiedad
        {
            get { return propiedad; }
            set { propiedad = value; }
        }

        public Cliente Cliente
        {
            get { return cliente; }
            set { cliente = value; }
        }
        public int Habitacion
        {
            get { return habitacion; }
            set { habitacion = value; }
        }
        public int NumeroPropiedad
        {
            get { return numeroPropiedad; }
            set { numeroPropiedad = value; }
        }
        public Reserva(long nroReserva)
        {
            this.nroReserva = nroReserva;
        }

        public DateTime CheckIn
        {
            get { return checkIn; }
            set { checkIn = value; }
        }

        public DateTime CheckOut
        {
            get { return checkOut; }
            set { checkOut = value; }
        }

        public double CostoTotal
        {
            get { return costoTotal; }
        }

        public long NroReserva { get { return nroReserva; } set { nroReserva = value; } }

        public int NumeroInquilinos { get => numeroInquilinos; set => numeroInquilinos = value; }
        public DateTime FechaReserva { get => fechaReserva; set => fechaReserva = value; }
        public bool Original { get => original; set => original = value; }

        public Reserva(long nroReserva, string direccion, int nroP, int nroI, string datosI, DateTime cI, DateTime cO, double costoD, double costoT)
        {
            this.nroReserva = IDReserva.GetID();
            this.direccion = direccion;
            this.numeroPropiedad = nroP;
            this.numeroInquilinos = nroI;
            this.datosInquilino = datosI;
            this.fechaReserva = DateTime.Now;
            this.checkIn = cI;
            this.checkOut = cO;
            this.costoPorDia = costoD;
            this.costoTotal = costoT;
            habitacion = -1;
            original = true;
        }

        public Reserva(Propiedad prop, Cliente clien, int nroI, DateTime fecha, DateTime ci, DateTime co, int hab)
        {

            List<DateTime> dias = new List<DateTime>();
            DateTime aux = ci;
            propiedad = prop;

            int indice = ((Hotel)propiedad).BuscarHabitacion(hab);

            

            while (aux.ToShortDateString() != co.ToShortDateString())
            {
                dias.Add(aux);
                aux = aux.AddDays(1);
            }
            dias.Add(aux);
            foreach (DateTime d in dias)
            {
                foreach (DateTime t in ((Hotel)propiedad).Habitaciones[indice].CalendarioReservas)
                {
                    if (d.ToShortDateString() == t.ToShortDateString())
                    {

                        throw new FechaNoDisponibleException("Las fechas ya estan reservadas");
                    }
                }
            }

            propiedad = prop;
            ((Hotel)propiedad).Habitaciones[indice].CalendarioReservas.AddRange(dias);
            cliente = clien;
            nroReserva = IDReserva.GetID();
            
            direccion = prop.Direccion;
            numeroPropiedad = prop.Numero;
            numeroInquilinos = nroI;
            datosInquilino = clien.ToString();
            fechaReserva = fecha;
            checkIn = ci;
            checkOut = co;
            costoPorDia = prop.Valor;
            habitacion = hab;
            costoTotal = CalcularCosto();
            original = true;
        }

        public int CalcularDias()
        {
            int contador = 1;
            DateTime aux = checkIn;
            
            while (aux.ToShortDateString() != checkOut.ToShortDateString())
            {
                
                aux = aux.AddDays(1);
                contador++;
            }

            return contador;
        }

        public Reserva(Propiedad prop, Cliente clien, int nroI, DateTime fecha, DateTime ci, DateTime co)
        {
            List<DateTime> dias = new List<DateTime>();
            DateTime aux = ci;
            propiedad = prop;

            while (aux.ToShortDateString() != co.ToShortDateString())
            {
                dias.Add(aux);
                aux = aux.AddDays(1);
            }
            dias.Add(aux);

            foreach (DateTime d in dias)
            {
                foreach (DateTime t in ((Casa)propiedad).CalendarioReservas)
                {
                    if (d.ToShortDateString() == t.ToShortDateString()                       )
                    {

                        throw new FechaNoDisponibleException("Las fechas ya estan reservadas");
                    }
                }
            }

            propiedad = prop;

            foreach (DateTime dt in dias)
            {
                ((Casa)prop).CalendarioReservas.Add(dt);
            }

            cliente = clien;
            nroReserva = IDReserva.GetID();
            direccion = prop.Direccion;
            numeroPropiedad = prop.Numero;
            numeroInquilinos = nroI;
            datosInquilino = clien.ToString();
            fechaReserva = fecha;
            checkIn = ci;
            checkOut = co;
            costoPorDia = prop.Valor;

            costoTotal = CalcularCosto();
            original = true;
        }

        public Reserva(long nroReserva, string direccion, int nroP, int nroI, string datosI, DateTime cI, DateTime cO, double costoD, double costoT, int habitacion)
        {
            nroReserva = IDReserva.GetID();
            this.direccion = direccion;
            this.numeroPropiedad = nroP;
            this.numeroInquilinos = nroI;
            this.datosInquilino = datosI;
            this.fechaReserva = DateTime.Now;
            this.checkIn = cI;
            this.checkOut = cO;
            this.costoPorDia = costoD;
            this.costoTotal = costoT;
            this.habitacion = habitacion;
            original = true;

        }


        public double CalcularCosto()
        {

            int dias = CalcularDias();

            double costo = 0;

            if (propiedad is Hotel)
            {

                int indice = ((Hotel)propiedad).BuscarHabitacion(habitacion);
                if (((Hotel)propiedad).Estrellas == 2)
                {
                    switch (((Hotel)propiedad).Habitaciones[indice].Capacidad)
                    {
                        case 1:
                            {
                                costo = ((((Hotel)propiedad).Valor * dias) * 1.03);
                            }
                            break;
                        case 2:
                            {
                                costo = ((((Hotel)propiedad).Valor * dias * 1.8) * 1.03);
                            }
                            break;

                        case 3:
                            {
                                costo = ((((Hotel)propiedad).Valor * dias * 2.5) * 1.03);

                            }
                            break;
                    }

                }
                else
                {
                    switch (((Hotel)propiedad).Habitaciones[indice].Capacidad)
                    {
                        case 1:
                            {
                                costo = ((((Hotel)propiedad).Valor * dias * 1.4) * 1.03);
                            }
                            break;
                        case 2:
                            {
                                costo = ((((Hotel)propiedad).Valor * dias * 1.8 * 1.4) * 1.03);
                            }
                            break;

                        case 3:
                            {
                                costo = ((((Hotel)propiedad).Valor * dias * 2.5 * 1.4) * 1.03);

                            }
                            break;
                    }
                }
            }

            if (propiedad is Casa)
            {
                if (propiedad is CasaFinDeSemana)
                {

                    costo = propiedad.Valor * 3;


                }
                else
                {
                    int diferencia = dias - ((Casa)propiedad).PlazoMinimo;
                    costo = (propiedad.Valor * dias) - (propiedad.Valor * 0.10 * diferencia);
                }

            }

            return costo;
        }

        public int CompareTo(object obj)
        {
            return this.nroReserva.CompareTo(((Reserva)obj).nroReserva);
        }

        public override string ToString()
        {

            if (propiedad is Hotel)
            {
                return $"{propiedad.Numero};{cliente.Cuil};{numeroInquilinos};{fechaReserva};{checkIn};{checkOut};" +
                    $"{habitacion}";
            }
            else
            {
                return $"{propiedad.Numero};{cliente.Cuil};{numeroInquilinos};{fechaReserva};{checkIn};{checkOut};";

            }
        }

    }
}
