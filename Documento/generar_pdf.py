import os
import sys
from reportlab.lib.pagesizes import letter
from reportlab.lib import colors
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.platypus import (
    SimpleDocTemplate, Paragraph, Spacer, PageBreak, Table, TableStyle, HRFlowable
)
from reportlab.lib.enums import TA_CENTER, TA_JUSTIFY, TA_LEFT, TA_RIGHT
from reportlab.pdfgen import canvas
from pypdf import PdfReader

class NumberedCanvas(canvas.Canvas):
    """
    Canvas de dos pasadas para numeración de páginas y encabezados institucionales.
    """
    def __init__(self, *args, **kwargs):
        super().__init__(*args, **kwargs)
        self._saved_page_states = []

    def showPage(self):
        self._saved_page_states.append(dict(self.__dict__))
        self._startPage()

    def save(self):
        num_pages = len(self._saved_page_states)
        for state in self._saved_page_states:
            self.__dict__.update(state)
            self.draw_page_decorations(num_pages)
            super().showPage()
        super().save()

    def draw_page_decorations(self, page_count):
        if self._pageNumber > 1:
            self.saveState()
            self.setFont("Helvetica", 9)
            self.setFillColor(colors.HexColor('#334155'))

            # Encabezado superior
            self.drawString(72, 750, "INF-4350: TECNOLOGÍAS DE LA IA — UNIVERSIDAD UFHEC")
            self.setStrokeColor(colors.HexColor('#cbd5e0'))
            self.setLineWidth(0.5)
            self.line(72, 744, 540, 744)

            # Pie de página
            page_text = f"Página {self._pageNumber} de {page_count}"
            self.drawRightString(540, 45, page_text)
            self.drawString(72, 45, "MedIA-Local: Sistema de Triaje Médico Asistido por IA Local")
            self.line(72, 57, 540, 57)

            self.restoreState()

def build_pdf(filename="Documento_Propuesta_IA_Local_UFHEC.pdf"):
    doc = SimpleDocTemplate(
        filename,
        pagesize=letter,
        rightMargin=72,
        leftMargin=72,
        topMargin=72,
        bottomMargin=72
    )

    styles = getSampleStyleSheet()

    # Formato estricto UFHEC: Arial/Helvetica 12pt, Interlineado 2.0 (leading 24), Justificado, Negro
    style_body = ParagraphStyle(
        'UFHEC_Body',
        parent=styles['Normal'],
        fontName='Helvetica',
        fontSize=12,
        leading=24,  # Doble espacio estricto (2.0)
        textColor=colors.black,
        alignment=TA_JUSTIFY,
        spaceAfter=12
    )

    style_title_bold = ParagraphStyle(
        'UFHEC_TitleBold',
        parent=styles['Normal'],
        fontName='Helvetica-Bold',
        fontSize=14,
        leading=28,  # Interlineado 2.00 en títulos
        textColor=colors.black,
        alignment=TA_LEFT,
        spaceBefore=14,
        spaceAfter=12,
        keepWithNext=True
    )

    style_title_center = ParagraphStyle(
        'UFHEC_TitleCenter',
        parent=styles['Normal'],
        fontName='Helvetica-Bold',
        fontSize=14,
        leading=28,
        textColor=colors.black,
        alignment=TA_CENTER,
        spaceBefore=14,
        spaceAfter=12,
        keepWithNext=True
    )

    style_cover_univ = ParagraphStyle(
        'UFHEC_CoverUniv',
        parent=styles['Normal'],
        fontName='Helvetica-Bold',
        fontSize=16,
        leading=24,
        textColor=colors.HexColor('#700000'),
        alignment=TA_CENTER,
        spaceAfter=10
    )

    style_cover_title = ParagraphStyle(
        'UFHEC_CoverTitle',
        parent=styles['Normal'],
        fontName='Helvetica-Bold',
        fontSize=18,
        leading=26,
        textColor=colors.HexColor('#0f172a'),
        alignment=TA_CENTER,
        spaceBefore=20,
        spaceAfter=20
    )

    style_cover_sub = ParagraphStyle(
        'UFHEC_CoverSub',
        parent=styles['Normal'],
        fontName='Helvetica',
        fontSize=12,
        leading=20,
        textColor=colors.HexColor('#334155'),
        alignment=TA_CENTER,
        spaceAfter=15
    )

    story = []

    # =========================================================================
    # PÁGINA 1: PORTADA CREATIVA
    # =========================================================================
    story.append(Spacer(1, 20))
    story.append(Paragraph("UNIVERSIDAD FEDERICO HENRÍQUEZ Y CARVAJAL", style_cover_univ))
    story.append(Paragraph("<b>FACULTAD DE INGENIERÍA Y TECNOLOGÍA</b>", ParagraphStyle('SubUniv', fontName='Helvetica-Bold', fontSize=12, leading=16, alignment=TA_CENTER, textColor=colors.HexColor('#475569'))))
    story.append(Paragraph("ESCUELA DE INGENIERÍA EN SISTEMAS Y COMPUTACIÓN", ParagraphStyle('SubUniv2', fontName='Helvetica', fontSize=11, leading=15, alignment=TA_CENTER, textColor=colors.HexColor('#64748b'))))
    story.append(Spacer(1, 25))

    story.append(HRFlowable(width="100%", thickness=3, color=colors.HexColor('#700000'), spaceAfter=20))

    story.append(Paragraph("<b>ACTIVIDAD FINAL: IMPLEMENTACIÓN DE IA LOCAL</b>", style_cover_title))
    story.append(Paragraph("<b>MedIA-Local: Sistema de Triaje Médico y Asistencia Clínica Asistido por Inteligencia Artificial Local (Ollama)</b>", style_cover_sub))

    story.append(HRFlowable(width="100%", thickness=1, color=colors.HexColor('#cbd5e0'), spaceBefore=10, spaceAfter=40))

    data_creativa = [
        [Paragraph("<b>Sustentante:</b>", style_body), Paragraph("Sebastián Alexander Luciano Aquino (MT-2024-00100)", style_body)],
        [Paragraph("<b>Asignatura:</b>", style_body), Paragraph("INF-4350 - Tecnologías de la Inteligencia Artificial", style_body)],
        [Paragraph("<b>Docente:</b>", style_body), Paragraph("Prof. Luis Javiel Fortuna Uribe", style_body)],
        [Paragraph("<b>Tecnologías:</b>", style_body), Paragraph("C# (.NET 8.0) | Ollama REST API | Prompt Engineering", style_body)]
    ]
    t_creativa = Table(data_creativa, colWidths=[130, 338])
    t_creativa.setStyle(TableStyle([
        ('BACKGROUND', (0,0), (-1,-1), colors.HexColor('#f8fafc')),
        ('BOX', (0,0), (-1,-1), 1.5, colors.HexColor('#700000')),
        ('VALIGN', (0,0), (-1,-1), 'MIDDLE'),
        ('PADDING', (0,0), (-1,-1), 8),
    ]))
    story.append(t_creativa)
    story.append(PageBreak())

    # =========================================================================
    # PÁGINA 2: HOJA DE PRESENTACIÓN
    # =========================================================================
    story.append(Spacer(1, 20))
    story.append(Paragraph("UNIVERSIDAD FEDERICO HENRÍQUEZ Y CARVAJAL (UFHEC)", style_title_center))
    story.append(Paragraph("<b>FACULTAD DE INGENIERÍA Y TECNOLOGÍA</b>", ParagraphStyle('CenterBold', fontName='Helvetica-Bold', fontSize=12, leading=24, alignment=TA_CENTER)))
    story.append(Spacer(1, 30))

    story.append(Paragraph("<b>TRABAJO FINAL DE ASIGNATURA</b>", style_title_center))
    story.append(Paragraph("<b>INF-4350 - TECNOLOGÍAS DE LA INTELIGENCIA ARTIFICIAL</b>", style_title_center))
    story.append(Spacer(1, 30))

    story.append(Paragraph("<b>TÍTULO DE LA PROPUESTA:</b>", ParagraphStyle('LeftBold', fontName='Helvetica-Bold', fontSize=12, leading=24, alignment=TA_LEFT)))
    story.append(Paragraph("Desarrollo e Implementación de un Sistema de Triaje Médico Asistido mediante IA Local en C# y Ollama para Entornos Hospitalarios Privados", style_body))
    story.append(Spacer(1, 30))

    data_pres = [
        [Paragraph("<b>Sustentante / Estudiante:</b>", style_body), Paragraph("Sebastián Alexander Luciano Aquino", style_body)],
        [Paragraph("<b>Matrícula:</b>", style_body), Paragraph("MT-2024-00100", style_body)],
        [Paragraph("<b>Docente:</b>", style_body), Paragraph("Prof. Luis Javiel Fortuna Uribe", style_body)],
        [Paragraph("<b>Lugar y Fecha:</b>", style_body), Paragraph("Santo Domingo, República Dominicana<br/>Agosto de 2026", style_body)]
    ]
    t_pres = Table(data_pres, colWidths=[160, 308])
    t_pres.setStyle(TableStyle([
        ('VALIGN', (0,0), (-1,-1), 'TOP'),
        ('BOTTOMPADDING', (0,0), (-1,-1), 8),
    ]))
    story.append(t_pres)
    story.append(PageBreak())

    # =========================================================================
    # PÁGINA 3: TABLA DE CONTENIDO
    # =========================================================================
    story.append(Paragraph("<b>TABLA DE CONTENIDO</b>", style_title_center))
    story.append(Spacer(1, 15))

    toc_data = [
        [Paragraph("<b>Sección / Tema</b>", style_title_bold), Paragraph("<b>Página</b>", style_title_bold)],
        [Paragraph("1. Introducción", style_body), Paragraph("4", style_body)],
        [Paragraph("2. Tema 1: Descripción del Problema y Contexto de Aplicación", style_body), Paragraph("5", style_body)],
        [Paragraph("   1.1 Análisis del problema de saturación y triaje en emergencias", style_body), Paragraph("5", style_body)],
        [Paragraph("   1.2 Contexto operacional hospitalario e institucional", style_body), Paragraph("5", style_body)],
        [Paragraph("3. Tema 2: Solución de Inteligencia Artificial Propuesta (MedIA-Local)", style_body), Paragraph("6", style_body)],
        [Paragraph("   2.1 Arquitectura técnica de la solución (C# .NET 8 y Ollama)", style_body), Paragraph("6", style_body)],
        [Paragraph("   2.2 Estructura de datos clínicos e insumos requeridos", style_body), Paragraph("6", style_body)],
        [Paragraph("   2.3 Beneficios operativos e impacto en el servicio asistencial", style_body), Paragraph("7", style_body)],
        [Paragraph("   2.4 Análisis de riesgos, limitaciones técnicas e incertidumbre", style_body), Paragraph("7", style_body)],
        [Paragraph("   2.5 Consideraciones éticas y responsabilidad profesional", style_body), Paragraph("7", style_body)],
        [Paragraph("4. Conclusión", style_body), Paragraph("8", style_body)],
        [Paragraph("5. Referencias Bibliográficas (Normas APA 7ma Edición)", style_body), Paragraph("9", style_body)]
    ]
    t_toc = Table(toc_data, colWidths=[380, 88])
    t_toc.setStyle(TableStyle([
        ('VALIGN', (0,0), (-1,-1), 'MIDDLE'),
        ('BOTTOMPADDING', (0,0), (-1,-1), 4),
        ('LINEBELOW', (0,0), (-1,0), 1, colors.black),
    ]))
    story.append(t_toc)
    story.append(PageBreak())

    # =========================================================================
    # PÁGINA 4: INTRODUCCIÓN (HUMAN-LIKE ACADEMIC WRITING - EXACTLY 1 PAGE)
    # =========================================================================
    story.append(Paragraph("<b>INTRODUCCIÓN</b>", style_title_bold))

    intro_p1 = (
        "El avance constante de la tecnología en el área informática ha abierto nuevas oportunidades para optimizar "
        "procesos críticos en las instituciones de salud. En las unidades de atención de urgencias hospitalarias, el "
        "proceso de triaje representa el primer punto de contacto entre el paciente y el sistema médico. Una evaluación "
        "rápida y certera en esta fase inicial resulta determinante para priorizar la atención de casos con riesgo vital, "
        "evitando complicaciones graves y coordinando eficientemente el trabajo del personal sanitario de guardia."
    )
    story.append(Paragraph(intro_p1, style_body))

    intro_p2 = (
        "A pesar del enorme potencial que ofrecen las herramientas modernas de procesamiento de lenguaje natural y los "
        "modelos del lenguaje de gran tamaño, su implementación en el ámbito clínico tropieza con un obstáculo insoslayable: "
        "la privacidad de la información. Utilizar servicios en la nube de proveedores externos para analizar historiales o "
        "síntomas expone datos médicos altamente confidenciales a posibles filtraciones, vulnerando normativas éticas y legales. "
        "Por esta razón, surge la necesidad imperiosa de desarrollar sistemas capaces de procesar la información de forma "
        "totalmente local dentro de los servidores del centro de salud."
    )
    story.append(Paragraph(intro_p2, style_body))

    intro_p3 = (
        "En este trabajo presento la propuesta conceptual y el prototipo funcional de MedIA-Local, una solución diseñada "
        "en C# bajo la plataforma .NET 8.0 que interactúa directamente con el motor de inferencia local Ollama. Durante "
        "el desarrollo del proyecto exploro la aplicación práctica de cuatro técnicas de prompt engineering para evaluar "
        "síntomas, analizar expedientes clínicos adjuntos y emitir recomendaciones de triaje estructuradas. Asimismo, "
        "analizo en detalle el flujo operacional, los beneficios asistenciales, las limitaciones técnicas del modelo y los "
        "criterios éticos que deben regir el uso responsable de estas tecnologías en la medicina."
    )
    story.append(Paragraph(intro_p3, style_body))

    story.append(PageBreak())

    # =========================================================================
    # PÁGINA 5: TEMA 1
    # =========================================================================
    story.append(Paragraph("<b>TEMA 1: DESCRIPCIÓN DEL PROBLEMA Y CONTEXTO DE APLICACIÓN</b>", style_title_bold))

    story.append(Paragraph("<b>1.1 Descripción del Problema</b>", style_title_bold))
    p_prob = (
        "La saturación de las salas de urgencias es un problema cotidiano en muchos centros de salud. Durante las horas de "
        "mayor afluencia, el personal de enfermería encargado del triaje debe procesar a decenas de pacientes de forma ininterrumpida. "
        "Esta carga de trabajo genera fatiga acumulada, lo que puede incrementar la variabilidad en el criterio de asignación de "
        "prioridades o demorar la detección de síntomas sutiles pero peligrosos. Adicionalmente, la falta de herramientas informáticas "
        "que asistan en la síntesis del historial clínico dificulta agilizar la toma de decisiones sin poner en riesgo la precisión médica."
    )
    story.append(Paragraph(p_prob, style_body))

    story.append(Paragraph("<b>1.2 Contexto de Aplicación</b>", style_title_bold))
    p_ctx = (
        "El sistema MedIA-Local está concebido para instalarse en las estaciones de trabajo de admisión y triaje de hospitales y "
        "clínicas. Su propósito no es reemplazar la labor del personal de enfermería o del médico de urgencias, sino servir como "
        "un asistente de consulta en tiempo real. Al registrar los síntomas iniciales y constantes vitales del paciente, la aplicación "
        "sugiere inmediatamente una categoría de triaje basada en escalas estandarizadas (Nivel 1 Rojo para emergencias, Nivel 2 "
        "Amarillo para urgencias de prioridad alta y Nivel 3 Verde para casos ambulatorios), fundamentando la sugerencia con un razonamiento "
        "clínico paso a paso que el profesional humano puede revisar al instante."
    )
    story.append(Paragraph(p_ctx, style_body))

    story.append(PageBreak())

    # =========================================================================
    # PÁGINA 6 & 7: TEMA 2
    # =========================================================================
    story.append(Paragraph("<b>TEMA 2: SOLUCIÓN DE INTELIGENCIA ARTIFICIAL PROPUESTA (MedIA-Local)</b>", style_title_bold))

    story.append(Paragraph("<b>2.1 Arquitectura Técnica de la Solución</b>", style_title_bold))
    p_arq = (
        "Construí el prototipo utilizando C# en .NET 8.0 por su alto rendimiento, tipado fuerte y facilidad de integración con "
        "APIs REST. La aplicación cliente se comunica mediante llamadas HTTP asíncronas con el servicio de Ollama instalado en "
        "la red local del hospital (puerto 11434). Ollama ejecuta modelos abiertos como Llama 3 o Mistral utilizando los recursos "
        "de hardware de la institución. De este modo, ningún dato del paciente viaja por la red pública ni se almacena en servidores "
        "externos, garantizando soberanía tecnológica y estricta confidencialidad."
    )
    story.append(Paragraph(p_arq, style_body))

    story.append(Paragraph("<b>2.2 Estructura de Datos Requeridos</b>", style_title_bold))
    p_datos = (
        "Para realizar la evaluación, el sistema recolecta cuatro tipos de información: (a) datos demográficos básicos (edad y género), "
        "(b) motivo de consulta y descripción de síntomas en texto libre, (c) signos vitales de entrada (presión arterial, frecuencia "
        "cardíaca, frecuencia respiratoria, saturación de oxígeno y temperatura), y (d) antecedentes médicos conocidos o archivos de "
        "expediente en formato texto. Estos campos son procesados por el módulo de ingeniería de prompts antes de enviar la consulta al modelo."
    )
    story.append(Paragraph(p_datos, style_body))

    story.append(Paragraph("<b>2.3 Beneficios Operativos</b>", style_title_bold))
    p_ben = (
        "Entre las ventajas principales de esta solución destacan: la reducción en los tiempos de espera iniciales, la "
        "estandarización en los criterios de priorización, la garantía total de privacidad clínica y la continuidad de servicio "
        "incluso ante caídas de la conexión a Internet. Asimismo, el sistema ofrece una herramienta valiosa de apoyo para "
        "personal en formación o durante turnos de alta demanda."
    )
    story.append(Paragraph(p_ben, style_body))

    story.append(Paragraph("<b>2.4 Análisis de Riesgos y Limitaciones</b>", style_title_bold))
    p_riesgos = (
        "Como en todo sistema basado en modelos del lenguaje, existe el riesgo de alucinaciones o interpretaciones erróneas de "
        "términos ambiguos. Además, el modelo no posee la capacidad de realizar un examen físico ni de percibir lenguaje corporal. "
        "Para mitigar este riesgo, implementé la técnica de razonamiento en cadena (Chain-of-Thought), lo que obliga a la IA a "
        "explicar detalladamente su lógica de análisis antes de emitir cualquier recomendación."
    )
    story.append(Paragraph(p_riesgos, style_body))

    story.append(Paragraph("<b>2.5 Consideraciones Éticas</b>", style_title_bold))
    p_etica = (
        "El uso de MedIA-Local respeta el principio ético de supervisión humana (Human-in-the-Loop). La IA genera sugerencias "
        "consultivas, pero la decisión final sobre la clasificación del paciente y su tratamiento recae de forma exclusiva "
        "en el personal médico responsable, asegurando una atención centrada en la seguridad del paciente."
    )
    story.append(Paragraph(p_etica, style_body))

    story.append(PageBreak())

    # =========================================================================
    # PÁGINA 8: CONCLUSIÓN (HUMAN-LIKE WRITING - EXACTLY 1 PAGE)
    # =========================================================================
    story.append(Paragraph("<b>CONCLUSIÓN</b>", style_title_bold))

    concl_p1 = (
        "A través del desarrollo de esta propuesta y de la programación del prototipo funcional en C#, pude comprobar que es "
        "completamente factible implementar soluciones de inteligencia artificial de alto nivel técnico sin necesidad de depender "
        "de infraestructura en la nube ni comprometer la privacidad de los usuarios. La combinación de .NET 8.0 y Ollama ofrece "
        "un entorno de desarrollo robusto, rápido y seguro, perfectamente adaptable a los requerimientos exigentes del sector salud."
    )
    story.append(Paragraph(concl_p1, style_body))

    concl_p2 = (
        "La experiencia de trabajar con las cuatro técnicas de prompt engineering demostró que la forma en que estructuramos "
        "las instrucciones determine de manera directa la calidad de las respuestas del modelo. Mientras que el Role Prompting "
        "establece el contexto profesional necesario, la técnica Chain-of-Thought resulta imprescindible en entornos médicos al "
        "permitir auditar paso a paso la lógica seguida por el sistema. Por su parte, la salida estructurada en JSON facilita la "
        "integración directa con las bases de datos de los registros médicos electrónicos hospitalarios."
    )
    story.append(Paragraph(concl_p2, style_body))

    concl_p3 = (
        "Considero que la adopción de herramientas de IA ejecutadas de forma privada y local representa un camino prometedor "
        "para modernizar los procesos asistenciales en nuestro país. Siempre que mantengamos el principio de supervisión humana "
        "y actuemos con responsabilidad ética, estas tecnologías se convertirán en aliados clave para mejorar la eficiencia "
        "hospitalaria y brindar una atención más oportuna y segura a los pacientes."
    )
    story.append(Paragraph(concl_p3, style_body))

    story.append(PageBreak())

    # =========================================================================
    # PÁGINA 9: REFERENCIAS BIBLIOGRÁFICAS (APA 7MA EDICIÓN)
    # =========================================================================
    story.append(Paragraph("<b>REFERENCIAS BIBLIOGRÁFICAS</b>", style_title_bold))

    style_apa = ParagraphStyle(
        'UFHEC_APA',
        parent=style_body,
        leftIndent=24,
        firstLineIndent=-24,
        spaceAfter=14
    )

    ref1 = (
        "American Psychological Association. (2020). <i>Publication manual of the American Psychological "
        "Association</i> (7th ed.). https://doi.org/10.1037/0000165-000"
    )
    story.append(Paragraph(ref1, style_apa))

    ref2 = (
        "Microsoft Corporation. (2024). <i>Documentación oficial de .NET 8.0 y lenguaje C#</i>. Microsoft Learn. "
        "https://learn.microsoft.com/dotnet"
    )
    story.append(Paragraph(ref2, style_apa))

    ref3 = (
        "Ollama Team. (2024). <i>Ollama: Running large language models locally</i>. https://ollama.com"
    )
    story.append(Paragraph(ref3, style_apa))

    ref4 = (
        "Organización Mundial de la Salud. (2021). <i>Ética y gobernanza de la inteligencia artificial para la salud</i>. "
        "Orientación de la OMS. Ediciones de la OMS."
    )
    story.append(Paragraph(ref4, style_apa))

    ref5 = (
        "Wei, J., Wang, X., Schuurmans, D., Bosma, M., Fei, X., Chi, E., Le, Q. V., & Zhou, D. (2022). "
        "Chain-of-thought prompting elicits reasoning in large language models. <i>Advances in Neural Information "
        "Processing Systems</i>, 35, 24824-24837."
    )
    story.append(Paragraph(ref5, style_apa))

    doc.build(story, canvasmaker=NumberedCanvas)

    reader = PdfReader(filename)
    num_pages = len(reader.pages)
    print(f"[OK] PDF generado exitosamente: '{filename}' con un total de {num_pages} paginas.")

if __name__ == "__main__":
    build_pdf()

