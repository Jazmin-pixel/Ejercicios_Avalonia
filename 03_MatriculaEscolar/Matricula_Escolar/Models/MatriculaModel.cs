using System;
using System.Collections.Generic;
using System.Text;

namespace Matricula_Escolar.Models
{
    public class MatriculaModel
    {
        // PASO 1
        public string NombresEstudiante { get; set; } = string.Empty;
        public string ApellidosEstudiante { get; set; } = string.Empty;
        public string Nie { get; set; } = string.Empty;
        public string GradoInscripcion { get; set; } = "1° Grado";

        // PASO 2
        public string Parentesco { get; set; } = "Madre";
        public string DuiAcudiente { get; set; } = string.Empty;
        public string NombresAcudiente { get; set; } = string.Empty;
        public string ApellidosAcudiente { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string LugarTrabajo { get; set; } = string.Empty;
        public string DireccionLaboral { get; set; } = string.Empty;
        public bool AutorizoRecoger { get; set; } = true;
        public bool EsContactoEmergencia { get; set; } = true;

        // PASO 3
        public bool PartidaNacimiento { get; set; }
        public bool FotosEstudiante { get; set; }
        public bool ConstanciaConducta { get; set; }
        public bool CertificadoGradoAnterior { get; set; }
    }
}
