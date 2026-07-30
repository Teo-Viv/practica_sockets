// ************************************************************************
// Práctica 03: Programación de Sockets en C# (UDP, TCP, Eco y Chat P2P)
// Autores: Mateo Vivas / Alexander Bustillos
// Fecha de realización: 22/04/2026
// Fecha de entrega: 29/04/2026
// Resultados Obtenidos:
//
// ?? 1. Resoluci�n de Nombres con la Clase Dns:
// Se implement� una aplicaci�n de consola en C# orientada a la resoluci�n de nombres de dominio utilizando la clase Dns del
// espacio de nombres System.Net. A trav�s del m�todo Dns.GetHostAddresses, fue posible obtener las direcciones IP asociadas
// a un dominio, mientras que Dns.GetHostName permiti� identificar el nombre del equipo local. Los resultados fueron validados
// mediante la herramienta nslookup, confirmando que el proceso de consulta DNS desde C# se ejecuta correctamente y permite
// verificar la conectividad y traducci�n de nombres en una red.
//
// ?? 2. Comunicaci�n Cliente�Servidor mediante UDP:
// Se desarroll� una aplicaci�n cliente-servidor basada en el protocolo UDP, donde el servidor escucha permanentemente en el
// puerto 11000 y el cliente env�a mensajes introducidos desde la consola. Para la transmisi�n se utiliz� la clase UdpClient y el
// m�todo Send, codificando los mensajes en ASCII. El servidor ejecuta un bucle infinito que recibe los datagramas y muestra en
// pantalla tanto la IP del remitente como el contenido del mensaje. Este ejercicio permiti� comprender el funcionamiento de la
// comunicaci�n sin conexi�n y la naturaleza no confiable del protocolo UDP.
//
// ?? 3. Env�o de Datos Binarios con UDP:
// Se construy� una aplicaci�n que permite enviar distintos tipos de datos (entero, doble, booleano y cadena) entre cliente y
// servidor. En el lado del cliente se emple� la clase BitConverter para convertir los valores a arreglos de bytes antes de su env�o,
// mientras que el servidor decodific� la informaci�n recibida mediante los mismos m�todos de conversi�n y codificaci�n ASCII.
// La correcta reconstrucci�n de los datos evidenci� c�mo C# permite manejar tipos primitivos en transmisi�n binaria sobre UDP.
//
// ?? 4. Configuraci�n de Timeout en la Recepci�n (ReceiveTimeout):
// Se desarroll� un programa que muestra el tiempo de espera por defecto en la recepci�n de datos (ReceiveTimeout) de un
// objeto UdpClient. Posteriormente, se ajust� dicho valor a 3000 milisegundos mediante la funci�n SetSocketOption aplicada al
// socket subyacente. Este experimento permiti� explorar configuraciones de bajo nivel, entendiendo c�mo se controla la
// temporizaci�n de lectura en la comunicaci�n y la prevenci�n de bloqueos prolongados.
//
// ?? 5. Chat P2P con Interfaz Gr�fica (GUI) usando UDP y Broadcast:
// Se elabor� una aplicaci�n de chat punto a punto con interfaz gr�fica desarrollada en Windows Forms. La comunicaci�n se
// realiz� utilizando UDP y la t�cnica de broadcast para que todos los clientes conectados en la red local pudieran enviar y recibir
// mensajes simult�neamente. El sistema cuenta con dos formularios: uno para el inicio de sesi�n (login) y otro para la sala de
// chat. La recepci�n de mensajes se ejecuta en un hilo secundario para evitar bloqueos de la interfaz, y se emplearon delegados
// para actualizar de manera segura los componentes gr�ficos. Adem�s, se implementaron eventos clave como FrmMensaje_Load,
// btnEnviar_Click y FrmClosing, que gestionan la conexi�n inicial, el env�o de mensajes y el cierre del formulario, respectivamente.
//
// ?? 6. Cliente y Servidor TCP:
// En esta secci�n se implement� una comunicaci�n basada en el protocolo TCP. El servidor utiliza la clase TcpListener para
// escuchar en el puerto 11000 y aceptar conexiones entrantes, mientras que el cliente se conecta mediante TcpClient y env�a
// mensajes codificados como arreglos de bytes a trav�s de NetworkStream. El servidor muestra en consola los datos recibidos y
// el cliente cierra la conexi�n tras completar la transmisi�n. Este ejercicio permiti� observar la fiabilidad del protocolo TCP y su
// orientaci�n a la conexi�n.
//
// ?? 7. Servidor TCP de Tipo Eco:
// Se implement� un servidor TCP con comportamiento de eco, es decir, que reenv�a al cliente exactamente el mismo mensaje que
// recibe. El cliente env�a una cadena de texto, la recibe nuevamente desde el servidor y la muestra por consola. Este ejercicio
// permiti� comprobar la correcta comunicaci�n bidireccional bajo TCP, validando la integridad y confiabilidad del flujo de datos.
//
// Conclusiones:
// El desarrollo de esta pr�ctica permiti� comprender de forma integral el funcionamiento de los sockets en C#, tanto en entornos
// orientados a conexi�n (TCP) como en aquellos sin conexi�n (UDP). Se reforzaron conceptos esenciales sobre codificaci�n de
// datos, transmisi�n de informaci�n binaria y uso de flujos de red. Adem�s, la implementaci�n de sistemas de chat y servidores
// de eco evidenci� la importancia del manejo de hilos, la sincronizaci�n entre procesos y la actualizaci�n segura de interfaces
// gr�ficas. Se consolid� el uso de clases fundamentales como TcpClient, TcpListener, UdpClient y NetworkStream, as� como las
// configuraciones asociadas a los sockets.
//
// Recomendaciones:
// � Ampliar la funcionalidad del servidor TCP para soportar m�ltiples clientes de manera concurrente, empleando hilos o el
//   modelo asincr�nico con async/await para mejorar la escalabilidad.
// � Incorporar validaciones de entrada en la interfaz gr�fica que impidan el env�o de mensajes vac�os o datos inv�lidos.
// � Implementar persistencia de datos utilizando bases de datos ligeras (como SQLite) o frameworks ORM (como Entity Framework),
//   para almacenar el historial de mensajes y usuarios.
// � Documentar exhaustivamente cada clase, m�todo y proceso del c�digo, de manera que se facilite su mantenimiento,
//   depuraci�n y futura expansi�n.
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
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chat
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtNombreUsuario.Focus();
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtNombreUsuario.Text))
            {
                UdpClient cliente = new UdpClient();
                Byte[] buferTx = Encoding.ASCII.GetBytes(txtNombreUsuario.Text + " ha entrado a la sala...");

                IPEndPoint sitioRemoto = new IPEndPoint(IPAddress.Broadcast, 1800);
                cliente.Send(buferTx, buferTx.Length, sitioRemoto);
                cliente.Close();

                this.Hide();
                Form2 formMensaje = new Form2();
                formMensaje.nombre = txtNombreUsuario.Text;
                formMensaje.Show();
            }
        }

        private void txtNombreUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnConectar_Click(sender, e);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
