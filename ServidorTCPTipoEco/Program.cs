using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ServidorTCPTipoEco
{
    class Program
    {
        static void Main(string[] args)
        {
            TcpClient manejoCliente;
            TcpListener servidor;

            // Buffer de recepción de 512 bytes
            byte[] bufferRx = new byte[512];

            // Buffer para enviar datos de vuelta (eco)
            byte[] bufferTx;
            int datosLeidos;
            string datos;

            // Crear un punto local que escuche en cualquier IP (Any) y puerto 11000
            IPEndPoint puntoLocal = new IPEndPoint(IPAddress.Any, 11000);

            // Crear el servidor TCP (TcpListener)
            servidor = new TcpListener(puntoLocal);

            Console.WriteLine("El servidor está escuchando...");

            // Iniciar el servidor, puede aceptar hasta 5 clientes en cola
            servidor.Start(5);

            // Bucle infinito para aceptar conexiones
            while (true)
            {
                // Aceptar un cliente conectado
                manejoCliente = servidor.AcceptTcpClient();
                Console.WriteLine("El servidor ha aceptado a un cliente...");

                // Obtener el flujo de red para comunicar con el cliente
                NetworkStream flujo = manejoCliente.GetStream();

                // Leer datos del cliente y responder con un eco
                do
                {
                    datosLeidos = flujo.Read(bufferRx, 0, bufferRx.Length);

                    if (datosLeidos > 0)
                    {
                        // Convertir bytes recibidos a texto
                        datos = Encoding.ASCII.GetString(bufferRx, 0, datosLeidos);

                        Console.WriteLine("Mensaje Recibido");
                        Console.WriteLine("Se recibió: \n{0}", datos);

                        // Enviar el mismo mensaje de vuelta (eco)
                        bufferTx = Encoding.ASCII.GetBytes(datos);
                        Console.WriteLine("Mensaje Enviado");
                        flujo.Write(bufferTx, 0, bufferTx.Length);
                    }

                } while (datosLeidos > 0); // Leer hasta que el cliente cierre la conexión
            }
        }
    }

}