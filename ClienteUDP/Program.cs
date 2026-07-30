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

namespace ClienteUDP
{
    class Program
    {
        static void Main(string[] args)
        {
            /*bool terminado = false;
            UdpClient cliente = new UdpClient();

            // IP y puerto del servidor
            IPAddress servidorIP = IPAddress.Parse("127.0.0.1");
            IPEndPoint puntoExtremo = new IPEndPoint(servidorIP, 11000);

            Console.WriteLine("Ingrese el texto a transmitir a {0}", servidorIP);
            Console.WriteLine("Para finalizar solo presione ENTER sin texto");*/

            // Entrada del usuario para IP y puerto
            Console.Write("Ingrese la dirección IP del servidor: ");
            string ipInput = Console.ReadLine();

            Console.Write("Ingrese el puerto del servidor: ");
            int puerto = int.Parse(Console.ReadLine());

            bool terminado = false;
            UdpClient cliente = new UdpClient();

            // Convertir a IPAddress e IPEndPoint
            IPAddress servidorIP = IPAddress.Parse(ipInput);
            IPEndPoint puntoExtremo = new IPEndPoint(servidorIP, puerto);

            Console.WriteLine($"\nPara finalizar solo presione ENTER sin escribir texto.");

            while (!terminado)
            {
                Console.WriteLine("Ingrese texto y presione ENTER para enviar:");
                string textoParaEnvio = Console.ReadLine();

                if (textoParaEnvio.Length == 0)
                {
                    terminado = true;
                }
                else
                {
                    Console.WriteLine("Se están enviando datos a la dirección IP: {0}, puerto {1}", puntoExtremo.Address, puntoExtremo.Port);
                    byte[] bufferTx = Encoding.ASCII.GetBytes(textoParaEnvio);
                    cliente.Send(bufferTx, bufferTx.Length, puntoExtremo);

                    // Recibe respuesta del servidor
                    IPEndPoint puntoServidor = new IPEndPoint(IPAddress.Any, 0);
                    byte[] bufferRx = cliente.Receive(ref puntoServidor);
                    string respuesta = Encoding.ASCII.GetString(bufferRx);
                    Console.WriteLine("Respuesta del servidor: {0}", respuesta);
                }
            }

            cliente.Close();
        }
    }

}

