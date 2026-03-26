using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LP12026Clase02
{
    public partial class FormularioVer : System.Web.UI.Page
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
                    if (contador % 3 == 0) {
                        Comentarios comentario = new Comentarios
                        {
                            Nombre = texto[contador-3],
                            FechaNacimiento = texto[contador-2],
                            Comentario = texto[contador-1]
                        };
                        comentarios.Add(comentario);
                    } 
                }
                foreach (Comentarios comentario in comentarios)
                {
                    Label1.Text+= ($"<p>{comentario.Nombre} - {comentario.FechaNacimiento} - {comentario.Comentario}</p>");
                }
            }
        }
    }
}