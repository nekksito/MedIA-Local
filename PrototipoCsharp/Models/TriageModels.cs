using System;
using System.Collections.Generic;

namespace MedIALocal.Models
{
    public enum PromptTechnique
    {
        RoleSystemPrompt = 1,
        FewShotPrompt = 2,
        ChainOfThought = 3,
        StructuredJson = 4
    }

    public class PatientData
    {
        public string Nombre { get; set; } = "Paciente Anónimo";
        public int Edad { get; set; } = 45;
        public string Genero { get; set; } = "Masculino";
        public string SintomaPrincipal { get; set; } = "Dolor opresivo en el pecho";
        public string Duracion { get; set; } = "45 minutos";
        public string SignosVitales { get; set; } = "PA: 150/95 mmHg, FC: 110 bpm, SpO2: 94%, Temp: 36.8°C";
        public string Antecedentes { get; set; } = "Hipertensión arterial, Diabetes Tipo 2";
        public string ContextoDocumento { get; set; } = string.Empty;
    }

    public class TriageResult
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
        public DateTime FechaHora { get; set; } = DateTime.Now;
        public PatientData Paciente { get; set; }
        public PromptTechnique TecnicaUsada { get; set; }
        public string NivelPrioridad { get; set; } = "DESCONOCIDO";
        public string CodigoColor { get; set; } = "BLANCO";
        public string RazonamientoClinico { get; set; } = string.Empty;
        public string Recomendaciones { get; set; } = string.Empty;
        public string RespuestaRawIA { get; set; } = string.Empty;
        public bool UsomodeloOllama { get; set; } = true;
        public string ModeloUtilizado { get; set; } = "llama3";
        public double TiempoProcesamientoSegundos { get; set; }
    }
}
