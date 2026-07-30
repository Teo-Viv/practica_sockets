// ************************************************************************
// Práctica 03: Programación de Sockets en C# (UDP, TCP, Eco y Chat P2P)
// Autores: Mateo Vivas / Alexander Bustillos
// Fecha de realización: 22/05/2025
// Fecha de entrega: 29/05/2025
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
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chat
{
    public partial class Form2 : Form
    {

        public string nombre;
        UdpClient cliente;
        IPEndPoint sitioRemoto;
        public Form2()
        {
            InitializeComponent();
            // Permite que varios sockets se puedan enlazar al mismo puerto UDP
            cliente = new UdpClient();
            cliente.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            cliente.Client.Bind(new IPEndPoint(IPAddress.Any, 1800));
            sitioRemoto = new IPEndPoint(IPAddress.Any, 0);
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtMensajeParaEnviar.Text))
            {
                string datos = nombre + " dice >> " + txtMensajeParaEnviar.Text;
                EnviarMensaje(datos);
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            txtMensaje.Text = nombre + " se ha unido a la sala...";
            Thread hiloTrabajador = new Thread(RecepcionMensajes);
            hiloTrabajador.Start();
            txtMensajeParaEnviar.Focus();
        }

        private void txtMensaje_KeyDown(object sender, KeyEventArgs e)
        {
            e.SuppressKeyPress = true;
        }

        private void txtMensajeParaEnvio_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!string.IsNullOrEmpty(txtMensajeParaEnviar.Text))
                {
                    string datos = nombre + " dice >> " + txtMensajeParaEnviar.Text;
                    EnviarMensaje(datos);
                }
            }
        }

        private void FrmMensaje_FormClosing(object sender, FormClosingEventArgs e)
        {
            string datos = nombre + " ha salido...";
            EnviarMensaje(datos);
        }

        private void EnviarMensaje(string datos)
        {
            UdpClient envio = new UdpClient();
            Byte[] mensaje = Encoding.ASCII.GetBytes(datos);
            IPEndPoint remoto = new IPEndPoint(IPAddress.Broadcast, 1800);
            envio.Send(mensaje, mensaje.Length, remoto);
            envio.Close();

            txtMensajeParaEnviar.Clear();
            txtMensajeParaEnviar.Focus();
        }

        private void RecepcionMensajes()
        {
            try
            {
                while (true)
                {
                    Byte[] buferRx = cliente.Receive(ref sitioRemoto);
                    string mensaje = Encoding.ASCII.GetString(buferRx);

                    if (mensaje == nombre + " ha salido...")
                    {
                        break;
                    }
                    else
                    {
                        if (mensaje.Contains(nombre + " dice >> "))
                        {
                            mensaje = mensaje.Replace(nombre + " dice >> ", "Yo: >> ");
                        }
                        PresentarMensaje(mensaje);
                    }
                }
                Thread.CurrentThread.Abort();
                Application.Exit();
            }
            catch (ThreadAbortException)
            {
                Application.Exit();
            }
        }

        private void PresentarMensaje(string mensaje)
        {
            if (this.InvokeRequired)
                this.Invoke(new MethodInvoker(delegate () { PresentarMensaje(mensaje); }));
            else
            {
                txtMensaje.Text = txtMensaje.Text + Environment.NewLine + mensaje;
                txtMensaje.SelectionStart = txtMensaje.TextLength;
                txtMensaje.ScrollToCaret();
                txtMensaje.Refresh();
            }
        }

    }
}
