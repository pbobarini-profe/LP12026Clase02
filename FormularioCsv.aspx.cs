using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LP12026Clase02
{
    public partial class FormularioCsv : System.Web.UI.Page
    {
        public List<Comentarios> comentarios;
        protected void Page_Load(object sender, EventArgs e)
        {
            comentarios = new List<Comentarios>();
            string ruta = Server.MapPath("Archivo.txt");
            if (File.Exists(ruta))
            {
                StreamReader streamReader = new StreamReader(ruta);
                string[] texto = streamReader.ReadToEnd().Split('\n');
                streamReader.Close();
                int contador = 0;
                foreach (string linea in texto)
                {
                    contador++;
                    if (contador % 3 == 0)
                    {
                        Comentarios comentario = new Comentarios
                        {
                            Nombre = texto[contador - 3],
                            FechaNacimiento = texto[contador - 2],
                            Comentario = texto[contador - 1]
                        };
                        comentarios.Add(comentario);
                    }
                }
            }
    }

        protected void Button1_Click(object sender, EventArgs e)
        {
            //Prueba;2000-01-01;Comentario de prueba
            //List<string> texto = new List<string>();
            //for (int i = 0; i < comentarios.Count; i++)
            //{
            //    string linea = $"{comentarios[i].Nombre};{comentarios[i].FechaNacimiento};{comentarios[i].Comentario}";
            //    texto.Add(linea.Replace("\r", ""));
            //}
            //File.WriteAllLines(Server.MapPath("Archivo.csv"), texto);

            //Refactorizar función usando StreamWriter
            StreamWriter streamWriter = new StreamWriter(Server.MapPath("Archivo.csv"), true);
            foreach (Comentarios comentario in comentarios)
            {
                string linea = $"{comentario.Nombre};{comentario.FechaNacimiento};{comentario.Comentario}";
                streamWriter.WriteLine(linea.Replace("\r", ""));
            }
            streamWriter.Close();
        }
    }
}