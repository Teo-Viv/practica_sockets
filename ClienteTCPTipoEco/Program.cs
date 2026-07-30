using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ClientTCPTipoEco
{
    class Program
    {
        static void Main(string[] args)
        {
            // Mensaje que enviará el cliente
            string datos = "##--##--##----****----##--##--##";

            // Crear el punto remoto con la IP del servidor y el puerto 11000
            IPEndPoint remoto = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 11000);

            // Crear el cliente TCP
            TcpClient cliente = new TcpClient();

            // Buffer para recibir la respuesta (eco)
            byte[] bufferRx = new byte[512];

            int indicador;

            // Conectar al servidor
            cliente.Connect(remoto);

            if (cliente.Connected)
            {
                // Obtener el flujo de red para enviar y recibir datos
                NetworkStream flujo = cliente.GetStream();

                // Enviar el mensaje al servidor
                byte[] bufferTx = Encoding.ASCII.GetBytes(datos);
                flujo.Write(bufferTx, 0, bufferTx.Length);

                // Recibir la respuesta del servidor (eco)
                do
                {
                    indicador = flujo.Read(bufferRx, 0, bufferRx.Length);

                    if (indicador > 0)
                    {
                        datos = Encoding.ASCII.GetString(bufferRx, 0, indicador);
                        Console.WriteLine("Mensaje Recibido");
                        Console.WriteLine("Se recibió: \n{0}", datos);
                    }

                } while (indicador > 0); // Leer hasta que el servidor cierre el flujo

                // Cerrar conexión TCP
                cliente.Close();
            }
        }
    }

}