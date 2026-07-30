// ************************************************************************
// Práctica 03: Programación de Sockets en C# (UDP, TCP, Eco y Chat P2P)
// Autores: Mateo Vivas / Alexander Bustillos
// Fecha de realización: 22/04/2026
// Fecha de entrega: 29/04/2026
// Resultados Obtenidos:
//
// 🔸 1. Resolución de Nombres con la Clase Dns:
// Se implementó una aplicación de consola en C# orientada a la resolución de nombres de dominio utilizando la clase Dns del
// espacio de nombres System.Net. A través del método Dns.GetHostAddresses, fue posible obtener las direcciones IP asociadas
// a un dominio, mientras que Dns.GetHostName permitió identificar el nombre del equipo local. Los resultados fueron validados
// mediante la herramienta nslookup, confirmando que el proceso de consulta DNS desde C# se ejecuta correctamente y permite
// verificar la conectividad y traducción de nombres en una red.
//
// 🔹 2. Comunicación Cliente–Servidor mediante UDP:
// Se desarrolló una aplicación cliente-servidor basada en el protocolo UDP, donde el servidor escucha permanentemente en el
// puerto 11000 y el cliente envía mensajes introducidos desde la consola. Para la transmisión se utilizó la clase UdpClient y el
// método Send, codificando los mensajes en ASCII. El servidor ejecuta un bucle infinito que recibe los datagramas y muestra en
// pantalla tanto la IP del remitente como el contenido del mensaje. Este ejercicio permitió comprender el funcionamiento de la
// comunicación sin conexión y la naturaleza no confiable del protocolo UDP.
//
// 🔸 3. Envío de Datos Binarios con UDP:
// Se construyó una aplicación que permite enviar distintos tipos de datos (entero, doble, booleano y cadena) entre cliente y
// servidor. En el lado del cliente se empleó la clase BitConverter para convertir los valores a arreglos de bytes antes de su envío,
// mientras que el servidor decodificó la información recibida mediante los mismos métodos de conversión y codificación ASCII.
// La correcta reconstrucción de los datos evidenció cómo C# permite manejar tipos primitivos en transmisión binaria sobre UDP.
//
// 🔹 4. Configuración de Timeout en la Recepción (ReceiveTimeout):
// Se desarrolló un programa que muestra el tiempo de espera por defecto en la recepción de datos (ReceiveTimeout) de un
// objeto UdpClient. Posteriormente, se ajustó dicho valor a 3000 milisegundos mediante la función SetSocketOption aplicada al
// socket subyacente. Este experimento permitió explorar configuraciones de bajo nivel, entendiendo cómo se controla la
// temporización de lectura en la comunicación y la prevención de bloqueos prolongados.
//
// 🔸 5. Chat P2P con Interfaz Gráfica (GUI) usando UDP y Broadcast:
// Se elaboró una aplicación de chat punto a punto con interfaz gráfica desarrollada en Windows Forms. La comunicación se
// realizó utilizando UDP y la técnica de broadcast para que todos los clientes conectados en la red local pudieran enviar y recibir
// mensajes simultáneamente. El sistema cuenta con dos formularios: uno para el inicio de sesión (login) y otro para la sala de
// chat. La recepción de mensajes se ejecuta en un hilo secundario para evitar bloqueos de la interfaz, y se emplearon delegados
// para actualizar de manera segura los componentes gráficos. Además, se implementaron eventos clave como FrmMensaje_Load,
// btnEnviar_Click y FrmClosing, que gestionan la conexión inicial, el envío de mensajes y el cierre del formulario, respectivamente.
//
// 🔹 6. Cliente y Servidor TCP:
// En esta sección se implementó una comunicación basada en el protocolo TCP. El servidor utiliza la clase TcpListener para
// escuchar en el puerto 11000 y aceptar conexiones entrantes, mientras que el cliente se conecta mediante TcpClient y envía
// mensajes codificados como arreglos de bytes a través de NetworkStream. El servidor muestra en consola los datos recibidos y
// el cliente cierra la conexión tras completar la transmisión. Este ejercicio permitió observar la fiabilidad del protocolo TCP y su
// orientación a la conexión.
//
// 🔸 7. Servidor TCP de Tipo Eco:
// Se implementó un servidor TCP con comportamiento de eco, es decir, que reenvía al cliente exactamente el mismo mensaje que
// recibe. El cliente envía una cadena de texto, la recibe nuevamente desde el servidor y la muestra por consola. Este ejercicio
// permitió comprobar la correcta comunicación bidireccional bajo TCP, validando la integridad y confiabilidad del flujo de datos.
//
// Conclusiones:
// El desarrollo de esta práctica permitió comprender de forma integral el funcionamiento de los sockets en C#, tanto en entornos
// orientados a conexión (TCP) como en aquellos sin conexión (UDP). Se reforzaron conceptos esenciales sobre codificación de
// datos, transmisión de información binaria y uso de flujos de red. Además, la implementación de sistemas de chat y servidores
// de eco evidenció la importancia del manejo de hilos, la sincronización entre procesos y la actualización segura de interfaces
// gráficas. Se consolidó el uso de clases fundamentales como TcpClient, TcpListener, UdpClient y NetworkStream, así como las
// configuraciones asociadas a los sockets.
//
// Recomendaciones:
// • Ampliar la funcionalidad del servidor TCP para soportar múltiples clientes de manera concurrente, empleando hilos o el
//   modelo asincrónico con async/await para mejorar la escalabilidad.
// • Incorporar validaciones de entrada en la interfaz gráfica que impidan el envío de mensajes vacíos o datos inválidos.
// • Implementar persistencia de datos utilizando bases de datos ligeras (como SQLite) o frameworks ORM (como Entity Framework),
//   para almacenar el historial de mensajes y usuarios.
// • Documentar exhaustivamente cada clase, método y proceso del código, de manera que se facilite su mantenimiento,
//   depuración y futura expansión.
//
// ************************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ServidorUDPBinario
{
    class Program
    {
        static void Main(string[] args)
        {
            IPEndPoint miIp = new IPEndPoint(IPAddress.Any, 8080);
            UdpClient local = new UdpClient(miIp);

            Console.WriteLine("Esperando datos...");

            IPEndPoint remoto = new IPEndPoint(IPAddress.Any, 0);

            byte[] data1 = local.Receive(ref remoto);
            int p1 = BitConverter.ToInt32(data1, 0);
            Console.WriteLine("1er dato = {0}", p1);

            byte[] data2 = local.Receive(ref remoto);
            double p2 = BitConverter.ToDouble(data2, 0);
            Console.WriteLine("2do dato = {0}", p2);

            byte[] data3 = local.Receive(ref remoto);
            int p3 = BitConverter.ToInt32(data3, 0);
            Console.WriteLine("3er dato = {0}", p3);

            byte[] data4 = local.Receive(ref remoto);
            bool p4 = BitConverter.ToBoolean(data4, 0);
            Console.WriteLine("4to dato = {0}", p4.ToString());

            byte[] data5 = local.Receive(ref remoto);
            string p5 = Encoding.ASCII.GetString(data5);
            Console.WriteLine("5to dato = {0}", p5);

            local.Close();
            Console.ReadLine();
        }

    }
}
