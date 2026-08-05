# Guion Detallado de Grabación de Video — Presentación de Proyecto Final

**Asignatura**: INF-4350 - Tecnologías de la Inteligencia Artificial  
**Estudiante**: Sebastián Alexander Luciano Aquino  
**Matrícula**: MT-2024-00100  
**Docente**: Prof. Luis Javier Fortuna Uribe  
**Institución**: Universidad Federico Henríquez y Carvajal (UFHEC) — Campus Metropolitano  
**Título del Trabajo**: MedIA-Local: Sistema Inteligente de Triaje Médico Preliminar y Asistencia Clínica con IA Local (Ollama)  
**Duración Estimada**: 5 a 7 Minutos  
**Modalidad de Grabación**: Grabación de pantalla con cámara web (Loom, OBS Studio, Zoom o Teams).

---

## 🎬 Estructura del Video Minuto a Minuto

### ⏱️ Minuto 0:00 - 0:45 | Introducción y Presentación Personal
* **En pantalla**: Diapositiva 1 (Portada de la presentación con logo de UFHEC).
* **Guion de presentación**:
  > "Saludos cordiales al profesor Luis Javier Fortuna Uribe y a todos los presentes. Mi nombre es **Sebastián Alexander Luciano Aquino**, matrícula **MT-2024-00100**, estudiante de la asignatura **INF-4350: Tecnologías de la Inteligencia Artificial** en la Universidad UFHEC, Campus Metropolitano.
  > El día de hoy tengo el honor de presentarles mi trabajo final titulado **'MedIA-Local: Sistema Inteligente de Triaje Médico Preliminar y Asistencia Clínica con IA Local'**."

---

### ⏱️ Minuto 0:45 - 1:45 | 1. Problema Seleccionado y Contexto
* **En pantalla**: Diapositiva 2 (Saturación de salas de urgencias y privacidad de datos).
* **Guion de presentación**:
  > "En el sector salud, las salas de urgencias hospitalarias enfrentan a diario la saturación y los tiempos prolongados de espera para el triaje inicial. 
  > Aunque la Inteligencia Artificial permite agilizar la evaluación de síntomas, utilizar servicios en la nube comercial (como GPT-4) es inviable en medicina porque transgrede la confidencialidad de los datos del paciente y normativas como HIPAA.
  > Por esta razón, desarrollé una solución basada en **IA local y privada**."

---

### ⏱️ Minuto 1:45 - 2:45 | 2. Solución Propuesta y Arquitectura Técnica
* **En pantalla**: Diapositiva 3 (Diagrama de arquitectura C# + Ollama).
* **Guion de presentación**:
  > "Mi propuesta es **MedIA-Local**, un prototipo que programé en **C# (.NET 8.0)** que interactúa mediante llamadas HTTP REST locales con **Ollama**, ejecutando modelos como Llama 3 en los servidores de la propia institución.
  > La arquitectura analiza la demografía del paciente, sus síntomas en texto libre, constantes vitales y antecedentes.
  > Todo el procesamiento ocurre dentro de la red del hospital, sin enviar ningún dato a Internet."

---

### ⏱️ Minuto 2:45 - 3:30 | 3. Beneficios Esperados, Riesgos y Ética
* **En pantalla**: Diapositiva 4 (Beneficios vs Riesgos y Enfoque Ético).
* **Guion de presentation**:
  > "Entre los beneficios destacan: la reducción en los tiempos de espera, la estandarización de criterios médicos y la confidencialidad absoluta.
  > Para mitigar el riesgo de alucinaciones del modelo, apliqué la técnica **Chain-of-Thought** y el principio ético **'Human-in-the-Loop'**: la decisión final de triaje siempre queda bajo la responsabilidad del profesional de salud."

---

### ⏱️ Minuto 3:30 - 5:30 | 4. Demostración en Vivo del Prototipo C# (DEMO EN VIVO)
* **En pantalla**: Consola C# ejecutando `dotnet run`.
* **Pasos a mostrar en la demo**:
  1. Mostrar la consola interactiva con la marca de agua y datos del estudiante:
     > *"Como pueden ver en pantalla, ejecuto el prototipo en C# que muestra mi nombre y matrícula en el encabezado."*
  2. Seleccionar la **Opción 2** (Cargar Expediente de Paciente desde Archivo `.txt`):
     > *"Cargaré un expediente de prueba con síntomas de dolor torácico opresivo y alteración de signos vitales."*
  3. Seleccionar la **Técnica N° 3 (Chain-of-Thought - CoT)**:
     > *"Aplico la técnica Chain-of-Thought para obligar a la IA a razonar paso a paso."*
  4. Explicar el resultado:
     > *"Observen cómo la IA analiza las constantes vitales, detecta las banderas rojas y clasifica al paciente en NIVEL 1 (ROJO - EMERGENCIA)."*
  5. Ejecutar la **Opción 3** para mostrar la comparativa en tiempo real de las 4 técnicas de Prompting.

---

### ⏱️ Minuto 5:30 - 6:30 | 5. Conclusión Principal y Cierre
* **En pantalla**: Diapositiva 5 (Conclusión).
* **Guion de presentación**:
  > "En conclusión, **MedIA-Local** demuestra que la Inteligencia Artificial Local es la vía más segura e innovadora para modernizar el triaje hospitalario.
  > Muchas gracias por su atención, profesor Fortuna. El código completo está disponible en mi repositorio de GitHub (`@nekksito`) y la documentación técnica en el informe PDF."

---

## 📌 Check-list para la Entrega en Plataforma

1. **Documento PDF**: `Documento/Documento_Propuesta_IA_Local_UFHEC.pdf`
2. **Repositorio de GitHub**: `https://github.com/nekksito/MedIA-Local`
3. **Enlace al Video**: Subir la grabación a Google Drive, OneDrive o YouTube (Modo Oculto).
