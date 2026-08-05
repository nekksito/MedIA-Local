# Diapositivas de la Presentación — Trabajo Final INF-4350

**Asignatura**: INF-4350 - Tecnologías de la Inteligencia Artificial  
**Docente**: Prof. Luis Javier Fortuna Uribe  
**Universidad**: Universidad Federico Henríquez y Carvajal (UFHEC) — Campus Metropolitano  
**Sustentante**: Sebastián Alexander Luciano Aquino (MT-2024-00100)  
**Usuario GitHub**: `@nekksito`  
**Proyecto**: MedIA-Local: Sistema de Triaje Médico Preliminar con IA Local (Ollama & C#)

---

## 📊 DIAPOSITIVA 1: PORTADA
* **Título**: MedIA-Local: Sistema Inteligente de Triaje Médico Preliminar con IA Local
* **Subtítulo**: Propuesta Conceptual y Prototipo Funcional en C# (.NET 8.0) con Ollama
* **Institución**: Universidad Federico Henríquez y Carvajal (UFHEC) — Campus Metropolitano
* **Asignatura**: INF-4350 - Tecnologías de la Inteligencia Artificial
* **Sustentante**: Sebastián Alexander Luciano Aquino (Matrícula: MT-2024-00100)
* **Docente**: Prof. Luis Javier Fortuna Uribe
* **Fecha**: Agosto, 2026

---

## 📊 DIAPOSITIVA 2: EL PROBLEMA Y EL CONTEXTO
* **Problemática**:
  - Saturación constante en salas de urgencias hospitalarias.
  - Tiempos prolongados de espera para la evaluación de triaje inicial.
  - Fatiga operacional del personal asistencial en turnos nocturnos.
* **El Desafío de Privacidad**:
  - Los modelos en la nube (OpenAI, Anthropic) no pueden usarse con datos de salud sensibles por regulaciones HIPAA.
  - Necesidad imperativa de procesamiento **100% privado y local**.

---

## 📊 DIAPOSITIVA 3: SOLUCIÓN PROPUESTA (MedIA-Local)
* **Arquitectura Técnica**:
  - **Front-end / Orquestador**: Aplicación C# (.NET 8.0) interactiva.
  - **Motor de Inferencia de IA**: Ollama REST API (Modelos Llama 3 / Mistral) ejecutándose localmente en port 11434.
* **Flujo de Datos**:
  1. Captura de Síntomas + Signos Vitales + Antecedentes.
  2. Aplicación de Prompt Engineering.
  3. Procesamiento en GPU/CPU local.
  4. Generación de Prioridad de Triaje (Nivel 1 Rojo / Nivel 2 Amarillo / Nivel 3 Verde).

---

## 📊 DIAPOSITIVA 4: TÉCNICAS DE PROMPT ENGINEERING
* **1. Role / System Prompting**: Asignación de rol especialista en medicina de emergencias.
* **2. Few-Shot Prompting**: Ejemplos guiados de casos clínicos de alta vs baja complejidad.
* **3. Chain-of-Thought (CoT)**: Razonamiento transparente en 4 etapas (Signos Vitales → Banderas Rojas → Antecedentes → Conclusión).
* **4. Structured JSON Output**: Extracción en formato JSON estándar para integración con registros electrónicos hospitalarios (EHR).

---

## 📊 DIAPOSITIVA 5: BENEFICIOS, RIESGOS Y ÉTICA
* **Beneficios**:
  - Privacidad absoluta (Cumplimiento HIPAA).
  - Continuidad operacional sin Internet.
  - Reducción del tiempo de triaje.
* **Riesgos y Mitigación**:
  - Riesgo de alucinaciones → Mitigado con Chain-of-Thought.
* **Marco Ético**:
  - Principio **Human-in-the-Loop**: La IA apoya, el médico decide.

---

## 📊 DIAPOSITIVA 6: DEMOSTRACIÓN DEL PROTOTIPO C#
* **Puntos clave de la demostración**:
  - Interfaz de consola rica con ANSI styling desarrollada en .NET 8.0.
  - Carga de expediente de paciente desde archivo `.txt`.
  - Comparativa directa entre las 4 técnicas de Prompting.
  - Exportación de reportes en formato JSON.

---

## 📊 DIAPOSITIVA 7: CONCLUSIONES
* La Inteligencia Artificial Local mediante Ollama y C# demuestra ser una solución robusta, económica y segura para el sector salud.
* El Prompt Engineering es la clave para lograr respuestas clínicas precisas, estructuradas y auditables.
* El proyecto sienta las bases para una modernización digital respetuosa de la privacidad de los pacientes.
