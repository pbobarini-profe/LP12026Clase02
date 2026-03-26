using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LP12026Clase02
{
    public partial class FormularioCarga : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            //StreamWriter streamWriter = new StreamWriter(Server.MapPath("Archivo.txt"), true);
            //streamWriter.WriteLine(nombre.Text);
            //streamWriter.WriteLine(fechaNacimiento.Text);
            //streamWriter.WriteLine(comentario.Text);
            //streamWriter.Close();

            //Refactorizado función usando using
            using (StreamWriter streamWriter2 = new StreamWriter(Server.MapPath("Archivo.txt"), true))
            {
                streamWriter2.WriteLine(nombre.Text);
                streamWriter2.WriteLine(fechaNacimiento.Text);
                streamWriter2.WriteLine(comentario.Text);
            }
        }
    }
}