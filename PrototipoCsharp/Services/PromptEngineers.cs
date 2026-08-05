using System;
using System.Text;
using MedIALocal.Models;

namespace MedIALocal.Services
{
    public static class PromptEngineers
    {
        public static (string SystemPrompt, string UserPrompt) BuildPrompt(PatientData patient, PromptTechnique technique)
        {
            return technique switch
            {
                PromptTechnique.RoleSystemPrompt => BuildRoleSystemPrompt(patient),
                PromptTechnique.FewShotPrompt => BuildFewShotPrompt(patient),
                PromptTechnique.ChainOfThought => BuildChainOfThoughtPrompt(patient),
                PromptTechnique.StructuredJson => BuildStructuredJsonPrompt(patient),
                _ => BuildRoleSystemPrompt(patient)
            };
        }

        // TÉCNICA 1: Role / System Prompting
        private static (string SystemPrompt, string UserPrompt) BuildRoleSystemPrompt(PatientData p)
        {
            string system = @"Eres MedIA-Local, un Asistente Médico Inteligente Especialista en Triaje de Urgencias Hospitalarias.
Tu objetivo es analizar la información clínica del paciente de manera profesional, objetiva y estricta según el Sistema de Triaje Manchester.
Debes determinar la prioridad de atención entre:
- NIVEL 1 (ROJO): Emergencia Inmediata / Riesgo vital.
- NIVEL 2 (AMARILLO): Urgencia Alta / Evaluar en menos de 15 min.
- NIVEL 3 (VERDE): Urgencia Leve / Atención estándar.

Utiliza un tono clínico formal, estructurado y enfocado en la seguridad del paciente.";

            var user = new StringBuilder();
            user.AppendLine($"--- FICHA DE INGRESOS DE PACIENTE ---");
            user.AppendLine($"Nombre: {p.Nombre}");
            user.AppendLine($"Edad: {p.Edad} años | Género: {p.Genero}");
            user.AppendLine($"Motivo de Consulta: {p.SintomaPrincipal}");
            user.AppendLine($"Tiempo de Evolución: {p.Duracion}");
            user.AppendLine($"Signos Vitales: {p.SignosVitales}");
            user.AppendLine($"Antecedentes Médicos: {p.Antecedentes}");
            if (!string.IsNullOrWhiteSpace(p.ContextoDocumento))
            {
                user.AppendLine($"--- DOCUMENTO ADJUNTO DEL EXPEDIENTE ---");
                user.AppendLine(p.ContextoDocumento);
            }
            user.AppendLine();
            user.AppendLine("Por favor, proporciona:");
            user.AppendLine("1. Nivel de Prioridad (ROJO, AMARILLO o VERDE).");
            user.AppendLine("2. Resumen del cuadro clínico.");
            user.AppendLine("3. Plan de acción de emergencia e indicaciones iniciales.");

            return (system, user.ToString());
        }

        // TÉCNICA 2: Few-Shot Prompting
        private static (string SystemPrompt, string UserPrompt) BuildFewShotPrompt(PatientData p)
        {
            string system = @"Eres un sistema experto en triaje hospitalario asistido por IA. Se te presentan ejemplos previos de clasificaciones exitosas y debes seguir exactamente el mismo patrón de respuesta.";

            var user = new StringBuilder();
            user.AppendLine("--- EJEMPLOS DE ENTRENAMIENTO (FEW-SHOT EXAMPLES) ---");
            user.AppendLine();
            user.AppendLine("EJEMPLO 1:");
            user.AppendLine("Paciente: 68 años, Masculino. Síntoma: Dolor retroesternal opresivo irradiado a brazo izquierdo, sudoración fría. PA: 160/100, FC: 115. Antecedentes: Fumador.");
            user.AppendLine("Respuesta:");
            user.AppendLine("PRIORIDAD: NIVEL 1 (ROJO - EMERGENCIA)");
            user.AppendLine("DIAGNÓSTICO PRESUNTIVO: Sospecha de Síndrome Coronario Agudo (SCA / Infarto Agudo al Miocardio).");
            user.AppendLine("ACCIÓN: Traslado inmediato a Sala de Reanimación/Shock, ECG inmediato de 12 derivaciones, vía venosa, oxígeno.");
            user.AppendLine();
            user.AppendLine("EJEMPLO 2:");
            user.AppendLine("Paciente: 24 años, Femenino. Síntoma: Fiebre de 38.2°C, odinofagia (dolor de garganta), tos seca desde hace 2 días. PA: 115/75, FC: 82.");
            user.AppendLine("Respuesta:");
            user.AppendLine("PRIORIDAD: NIVEL 3 (VERDE - URGENCIA LEVE)");
            user.AppendLine("DIAGNÓSTICO PRESUNTIVO: Faringitis / Infección de vías respiratorias superiores.");
            user.AppendLine("ACCIÓN: Consulta ambulatoria en triaje general, antipiréticos y evaluación médica estándar.");
            user.AppendLine();
            user.AppendLine("--- CASO ACTUAL A EVALUAR ---");
            user.AppendLine($"Paciente: {p.Nombre}, {p.Edad} años, {p.Genero}.");
            user.AppendLine($"Síntoma Principal: {p.SintomaPrincipal} (Evolución: {p.Duracion}).");
            user.AppendLine($"Signos Vitales: {p.SignosVitales}.");
            user.AppendLine($"Antecedentes: {p.Antecedentes}.");
            if (!string.IsNullOrWhiteSpace(p.ContextoDocumento))
            {
                user.AppendLine($"Contexto Expediente: {p.ContextoDocumento}");
            }
            user.AppendLine();
            user.AppendLine("Proporciona la evaluación siguiendo exactamente la estructura de los ejemplos anteriores:");

            return (system, user.ToString());
        }

        // TÉCNICA 3: Chain-of-Thought (CoT) Prompting
        private static (string SystemPrompt, string UserPrompt) BuildChainOfThoughtPrompt(PatientData p)
        {
            string system = @"Eres un médico especialista en medicina de emergencias. Para tomar decisiones seguras, debes razonar PASO A PASO de forma explícita en tu sección de pensamiento antes de emitir tu conclusión.";

            var user = new StringBuilder();
            user.AppendLine($"Evalúa al siguiente paciente utilizando razonamiento en cadena (Chain-of-Thought):");
            user.AppendLine($"Paciente: {p.Nombre} ({p.Edad} años, {p.Genero})");
            user.AppendLine($"Cuadro Principal: {p.SintomaPrincipal} ({p.Duracion})");
            user.AppendLine($"Signos Vitales: {p.SignosVitales}");
            user.AppendLine($"Antecedentes: {p.Antecedentes}");
            if (!string.IsNullOrWhiteSpace(p.ContextoDocumento))
            {
                user.AppendLine($"Detalles del documento: {p.ContextoDocumento}");
            }
            user.AppendLine();
            user.AppendLine("Sigue rigurosamente las siguientes etapas de razonamiento:");
            user.AppendLine("PASO 1 [Análisis de Signos Vitales]: Identifica cualquier parámetro alterado (Taquicardia, HTA, Desaturación).");
            user.AppendLine("PASO 2 [Identificación de Banderas Rojas / Red Flags]: Evalúa si hay síntomas de peligro inminente para la vida.");
            user.AppendLine("PASO 3 [Sinergia con Antecedentes]: Analiza cómo la edad y patologías previas aumentan el riesgo.");
            user.AppendLine("PASO 4 [Conclusión de Triaje]: Asigna el nivel (ROJO, AMARILLO o VERDE) y justifica la decisión final.");

            return (system, user.ToString());
        }

        // TÉCNICA 4: Structured Output (JSON Prompting)
        private static (string SystemPrompt, string UserPrompt) BuildStructuredJsonPrompt(PatientData p)
        {
            string system = @"Eres una API clínica que responde EXCLUSIVAMENTE en formato JSON válido. No incluyas explicaciones introductorias ni texto fuera del objeto JSON.";

            var user = new StringBuilder();
            user.AppendLine($"Analiza la siguiente información y retorna un JSON con la estructura exacta especificada:");
            user.AppendLine($"Paciente: {p.Nombre}, {p.Edad} años, {p.Genero}. Sintoma: {p.SintomaPrincipal}, Signos: {p.SignosVitales}, Antecedentes: {p.Antecedentes}");
            if (!string.IsNullOrWhiteSpace(p.ContextoDocumento))
            {
                user.AppendLine($"Expediente: {p.ContextoDocumento}");
            }
            user.AppendLine();
            user.AppendLine(@"Estructura JSON requerida:
{
  ""triage_level"": ""ROJO|AMARILLO|VERDE"",
  ""triage_score"": 1,
  ""primary_diagnosis_hypothesis"": ""Descripción corta"",
  ""vital_signs_status"": ""ESTABLE|ALTERADO|CRÍTICO"",
  ""immediate_actions"": [""Accion 1"", ""Accion 2""],
  ""clinical_summary"": ""Resumen ejecutivo de 2 oraciones""
}");

            return (system, user.ToString());
        }
    }
}
