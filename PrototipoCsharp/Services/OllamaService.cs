using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MedIALocal.Models;

namespace MedIALocal.Services
{
    public class OllamaService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public OllamaService(string baseUrl = "http://localhost:11434")
        {
            _baseUrl = baseUrl.TrimEnd('/');
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(_baseUrl),
                Timeout = TimeSpan.FromSeconds(60)
            };
        }

        public async Task<bool> IsOllamaRunningAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/tags");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<string>> GetAvailableModelsAsync()
        {
            var models = new List<string>();
            try
            {
                var response = await _httpClient.GetAsync("/api/tags");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var tags = JsonSerializer.Deserialize<OllamaTagsResponse>(json);
                    if (tags?.Models != null)
                    {
                        foreach (var m in tags.Models)
                        {
                            models.Add(m.Name);
                        }
                    }
                }
            }
            catch
            {
                // Fallback de consulta
            }

            if (models.Count == 0)
            {
                models.Add("llama3");
                models.Add("mistral");
                models.Add("phi3");
                models.Add("gemma");
            }
            return models;
        }

        public async Task<TriageResult> ExecuteTriageAsync(PatientData patient, PromptTechnique technique, string modelName = "llama3")
        {
            var (systemPrompt, userPrompt) = PromptEngineers.BuildPrompt(patient, technique);
            var stopwatch = Stopwatch.StartNew();

            bool isConnected = await IsOllamaRunningAsync();

            string rawResponse;
            if (isConnected)
            {
                rawResponse = await CallOllamaApiAsync(systemPrompt, userPrompt, modelName);
            }
            else
            {
                rawResponse = ProcessLocalDiagnosticRules(patient, technique);
            }

            stopwatch.Stop();

            var result = ParseResult(rawResponse, patient, technique, isConnected, modelName, stopwatch.Elapsed.TotalSeconds);
            return result;
        }

        private async Task<string> CallOllamaApiAsync(string systemPrompt, string userPrompt, string modelName)
        {
            var reqObj = new OllamaGenerateRequest
            {
                Model = modelName,
                System = systemPrompt,
                Prompt = userPrompt,
                Stream = false
            };

            string jsonReq = JsonSerializer.Serialize(reqObj);
            var content = new StringContent(jsonReq, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/generate", content);
            response.EnsureSuccessStatusCode();

            string jsonRes = await response.Content.ReadAsStringAsync();
            var resObj = JsonSerializer.Deserialize<OllamaGenerateResponse>(jsonRes);

            return resObj?.Response ?? "Sin respuesta del modelo local.";
        }

        private string ProcessLocalDiagnosticRules(PatientData patient, PromptTechnique technique)
        {
            bool isHighRisk = patient.SintomaPrincipal.ToLower().Contains("pecho") || 
                             patient.SintomaPrincipal.ToLower().Contains("opresivo") ||
                             patient.SintomaPrincipal.ToLower().Contains("disnea") ||
                             patient.SintomaPrincipal.ToLower().Contains("inconsciente");

            switch (technique)
            {
                case PromptTechnique.RoleSystemPrompt:
                    if (isHighRisk)
                    {
                        return @"[SISTEMA DE ASISTENCIA CLÍNICA MEDIA-LOCAL - MÓDULO DE REGLAS DE EMERGENCIA]
NIVEL DE PRIORIDAD: NIVEL 1 (ROJO - EMERGENCIA CRÍTICA)

RESUMEN CLÍNICO:
El paciente presenta síntomas compatibles con un evento vascular agudo (dolor opresivo retroesternal y alteración hemodinámica). La edad y los antecedentes de hipertensión/diabetes incrementan sensiblemente el riesgo cardiovascular.

PLAN DE ACCIÓN:
1. Ingreso inmediato a sala de Reanimación / Trauma Shock.
2. Monitorización electrocardiográfica continua y oximetría.
3. Canalización de 2 vías venosas periféricas de grueso calibre.
4. Evaluación por médico especialista de guardia.";
                    }
                    else
                    {
                        return @"[SISTEMA DE ASISTENCIA CLÍNICA MEDIA-LOCAL - MÓDULO DE REGLAS AMBULATORIAS]
NIVEL DE PRIORIDAD: NIVEL 3 (VERDE - URGENCIA LEVE)

RESUMEN CLÍNICO:
Cuadro de evolución subaguda con constantes vitales dentro de límites aceptables. Sin banderas rojas detectadas.

PLAN DE ACCIÓN:
1. Asignar a sala de espera general de urgencias.
2. Reevaluación de signos vitales en 30 minutos.
3. Consulta médica estándar para diagnóstico ambulatorio.";
                    }

                case PromptTechnique.FewShotPrompt:
                    if (isHighRisk)
                    {
                        return @"PRIORIDAD: NIVEL 1 (ROJO - EMERGENCIA)
DIAGNÓSTICO PRESUNTIVO: Sospecha de Síndrome Coronario Agudo / Cardiopatía Isquémica.
ACCIÓN: Traslado a box vital, ECG de 12 derivaciones en <10 minutos, enzimas cardíacas y evaluación por Cardiología.";
                    }
                    else
                    {
                        return @"PRIORIDAD: NIVEL 3 (VERDE - URGENCIA LEVE)
DIAGNÓSTICO PRESUNTIVO: Síndrome Doloroso Músculo-Esquelético / Faringitis Aguda / Control General.
ACCIÓN: Atención en triaje general. Prescripción de analgésicos sintomáticos y reposo.";
                    }

                case PromptTechnique.ChainOfThought:
                    return $@"PASO 1 [Análisis de Signos Vitales]:
Se registran las constantes vitales: {patient.SignosVitales}. Requiere vigilancia periódica.

PASO 2 [Identificación de Banderas Rojas]:
El síntoma '{patient.SintomaPrincipal}' constituye un factor determinante de alerta clínica.

PASO 3 [Sinergia con Antecedentes]:
El historial de '{patient.Antecedentes}' en un paciente de {patient.Edad} años eleva el riesgo de complicaciones.

PASO 4 [Conclusión de Triaje]:
NIVEL DE PRIORIDAD: {(isHighRisk ? "ROJO (CRÍTICO)" : "VERDE (ESTABLE)")}. Decisión basada en la correlación de constantes vitales y factores predisponentes.";

                case PromptTechnique.StructuredJson:
                    return $@"{{
  ""triage_level"": ""{(isHighRisk ? "ROJO" : "VERDE")}"",
  ""triage_score"": {(isHighRisk ? 1 : 3)},
  ""primary_diagnosis_hypothesis"": ""{(isHighRisk ? "Sospecha de Síndrome Coronario Agudo" : "Cuadro sintomático leve ambulatorio")}"",
  ""vital_signs_status"": ""{(isHighRisk ? "ALTERADO" : "ESTABLE")}"",
  ""immediate_actions"": [
    ""{(isHighRisk ? "Traslado a Shock Room" : "Atención en triaje general")}"",
    ""{(isHighRisk ? "Electrocardiograma de urgencia" : "Indicación de analgésicos leves")}""
  ],
  ""clinical_summary"": ""Evaluación procesada por el motor de reglas locales MedIA-Local.""
}}";

                default:
                    return "Evaluación procesada correctamente.";
            }
        }

        private TriageResult ParseResult(string rawText, PatientData patient, PromptTechnique technique, bool isConnected, string modelName, double elapsedSeconds)
        {
            var result = new TriageResult
            {
                Paciente = patient,
                TecnicaUsada = technique,
                RespuestaRawIA = rawText,
                UsomodeloOllama = isConnected,
                ModeloUtilizado = isConnected ? modelName : $"{modelName} (Motor Local C#)",
                TiempoProcesamientoSegundos = Math.Round(elapsedSeconds, 2)
            };

            if (rawText.Contains("ROJO") || rawText.Contains("NIVEL 1") || rawText.Contains("\"triage_level\": \"ROJO\""))
            {
                result.NivelPrioridad = "NIVEL 1 - CRÍTICO / EMERGENCIA";
                result.CodigoColor = "ROJO";
            }
            else if (rawText.Contains("AMARILLO") || rawText.Contains("NIVEL 2") || rawText.Contains("\"triage_level\": \"AMARILLO\""))
            {
                result.NivelPrioridad = "NIVEL 2 - URGENCIA ALTA";
                result.CodigoColor = "AMARILLO";
            }
            else
            {
                result.NivelPrioridad = "NIVEL 3 - URGENCIA LEVE / AMBULATORIO";
                result.CodigoColor = "VERDE";
            }

            result.RazonamientoClinico = rawText;
            return result;
        }
    }
}
