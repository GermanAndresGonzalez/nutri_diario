<%@ Page Title="Ayuda — NutriDiario" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Ayuda.aspx.cs" Inherits="NutriDiario.PaginaAyuda" %>

<asp:Content ID="titulo" ContentPlaceHolderID="cphTitulo" runat="server">Ayuda — NutriDiario</asp:Content>

<asp:Content ID="cabecera" ContentPlaceHolderID="cphHead" runat="server">
    <style>
        .ayuda .accordion-item { border: 1px solid var(--nd-outline-variant, #d9d9d9); border-radius: 12px; overflow: hidden; margin-bottom: .6rem; }
        .ayuda .accordion-button { font-weight: 600; gap: .5rem; }
        .ayuda .accordion-button:not(.collapsed) { background: var(--nd-surface-container-low, #f3f5f2); color: var(--nd-primary, #3A5A44); box-shadow: none; }
        .ayuda .accordion-button:focus { box-shadow: none; }
        .ayuda ol li, .ayuda ul li { margin-bottom: .35rem; }
        .ayuda .nota { border-left: 4px solid var(--nd-primary, #3A5A44); background: var(--nd-surface-container-low, #f3f5f2); padding: .6rem .8rem; border-radius: 6px; font-size: .9rem; }
        .ayuda .nota-alerta { border-left-color: #b26a00; }
    </style>
</asp:Content>

<asp:Content ID="cuerpo" ContentPlaceHolderID="cphContenido" runat="server">

    <div class="mb-3">
        <h1 class="h4 mb-0">Ayuda</h1>
        <p class="texto-suave small mb-0">Cómo usar NutriDiario paso a paso. Tocá cada tema para desplegarlo.</p>
    </div>

    <div class="card card-soft p-3 mb-3">
        <span class="etiqueta-seccion d-block mb-2">En pocas palabras</span>
        <ol class="mb-0">
            <li>Cargá tu plan en <strong>Dieta</strong> (reglas del plato, restricciones y horarios).</li>
            <li>Cada vez que comas, usá <strong>Registrar comida</strong>.</li>
            <li>Mirá en <strong>Hoy</strong> cómo venís y en <strong>Diario</strong> y <strong>Estadísticas</strong> tu evolución.</li>
        </ol>
    </div>

    <div class="accordion ayuda" id="acordeonAyuda">

        <div class="accordion-item">
            <h2 class="accordion-header">
                <button class="accordion-button" type="button" data-bs-toggle="collapse" data-bs-target="#ayudaDieta" aria-expanded="true" aria-controls="ayudaDieta">
                    <i class="bi bi-clipboard2-pulse"></i>1. Cargar tu dieta
                </button>
            </h2>
            <div id="ayudaDieta" class="accordion-collapse collapse show" data-bs-parent="#acordeonAyuda">
                <div class="accordion-body">
                    <ol>
                        <li>Entrá a <strong>Dieta</strong> y completá nombre, nutricionista y fechas de inicio y fin.</li>
                        <li>Marcá <strong>Dejar esta dieta como activa</strong>. Solo una dieta puede estar activa; al activar una, las demás se desactivan.</li>
                        <li>Agregá un <strong>protocolo</strong> si tu plan lo indica:
                            <ul>
                                <li><strong>Horarios fijos de comidas</strong>: los horarios en que deberías comer.</li>
                                <li><strong>Ayuno intermitente</strong>: la ventana en la que podés comer (puede cruzar la medianoche, por ejemplo de 12:00 a 20:00).</li>
                                <li><strong>Libre</strong>: sin horarios.</li>
                            </ul>
                        </li>
                        <li>Cargá las <strong>reglas del plato</strong> y las <strong>restricciones</strong> (ver los dos temas siguientes).</li>
                        <li>Tocá <strong>Guardar</strong>.</li>
                    </ol>
                </div>
            </div>
        </div>

        <div class="accordion-item">
            <h2 class="accordion-header">
                <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#ayudaReglas" aria-expanded="false" aria-controls="ayudaReglas">
                    <i class="bi bi-pie-chart"></i>2. Reglas del plato
                </button>
            </h2>
            <div id="ayudaReglas" class="accordion-collapse collapse" data-bs-parent="#acordeonAyuda">
                <div class="accordion-body">
                    <p>Una regla dice qué porcentaje del plato debería ocupar cada grupo de alimentos. Por ejemplo: <em>Almuerzo, Verduras, 50 %, tolerancia 10 %</em>.</p>
                    <ul>
                        <li>Las reglas se agrupan por comida (Desayuno, Almuerzo, etc.). Tocá el encabezado para desplegar o plegar el grupo.</li>
                        <li>Dentro de cada grupo, <strong>Agregar regla</strong> crea una regla nueva para esa comida.</li>
                        <li><strong>Modo</strong>: <em>Visual</em> si estimás el porcentaje del plato a ojo, o <em>Cantidad</em> si pesás en gramos.</li>
                        <li><strong>Tolerancia</strong>: cuánto te podés alejar del objetivo y seguir cumpliendo.</li>
                    </ul>
                    <p class="mb-2"><strong>Copiar reglas entre comidas</strong></p>
                    <ol>
                        <li>Elegí en <em>Desde</em> la comida que ya tiene reglas (por ejemplo, Almuerzo).</li>
                        <li>Elegí en <em>Hacia</em> la comida que querés completar (por ejemplo, Cena).</li>
                        <li>Tocá <strong>Copiar reglas</strong> y después <strong>Guardar</strong>.</li>
                    </ol>
                </div>
            </div>
        </div>

        <div class="accordion-item">
            <h2 class="accordion-header">
                <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#ayudaRestricciones" aria-expanded="false" aria-controls="ayudaRestricciones">
                    <i class="bi bi-slash-circle"></i>3. Restricciones
                </button>
            </h2>
            <div id="ayudaRestricciones" class="accordion-collapse collapse" data-bs-parent="#acordeonAyuda">
                <div class="accordion-body">
                    <p>Las restricciones se agrupan por grupo alimentario (Dulces, Bebidas, etc.) y se pliegan igual que las reglas. Las que no tienen grupo (por ejemplo, un horario) aparecen en <em>Sin grupo alimentario</em>.</p>
                    <ul>
                        <li><strong>Alimento prohibido</strong>: si lo comés, la comida no cumple.</li>
                        <li><strong>Alimento limitado</strong>: se puede, con moderación; si lo comés, la comida queda en parcial.</li>
                        <li><strong>Preparación no permitida</strong>: por ejemplo, nada frito.</li>
                        <li><strong>Horario</strong>: una franja en la que no deberías comer (por ejemplo, de 23:00 a 06:00).</li>
                        <li><strong>Frecuencia máxima semanal</strong>: cuántas veces por semana (de lunes a domingo) podés comer algo.</li>
                    </ul>
                    <p class="mb-2"><strong>¿Alimento o grupo?</strong></p>
                    <ul>
                        <li><strong>Alimento</strong>: escribí las primeras letras y <strong>elegí uno de la lista</strong>. Tiene que existir en el catálogo; por ejemplo, la Coca Cola está como <em>Gaseosa</em> y el Cepita como <em>Jugo en caja</em>.</li>
                        <li><strong>Grupo</strong>: dejá el alimento vacío y elegí el grupo. La restricción vale para <strong>todo</strong> el grupo.</li>
                        <li>La <em>Descripción</em> es libre: podés escribir "Coca Cola" ahí para recordarlo.</li>
                    </ul>
                    <div class="nota nota-alerta mb-2">
                        <i class="bi bi-exclamation-triangle me-1"></i><strong>Cuidado con el grupo Bebidas:</strong> una restricción con el grupo <em>Bebidas</em> prohíbe todas las bebidas, incluida el agua. Para prohibir solo la gaseosa, elegí el alimento <em>Gaseosa</em> y dejá el grupo en <em>Ninguno</em>. El alcohol tiene su propio grupo, <em>Bebidas alcohólicas</em>.
                    </div>
                    <div class="nota">
                        <i class="bi bi-lightbulb me-1"></i>Si un alimento no aparece en la lista, registralo una vez en <strong>Registrar comida</strong> con su grupo: queda guardado en tu catálogo y después lo podés elegir en las restricciones.
                    </div>
                </div>
            </div>
        </div>

        <div class="accordion-item">
            <h2 class="accordion-header">
                <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#ayudaRegistrar" aria-expanded="false" aria-controls="ayudaRegistrar">
                    <i class="bi bi-plus-circle"></i>4. Registrar una comida
                </button>
            </h2>
            <div id="ayudaRegistrar" class="accordion-collapse collapse" data-bs-parent="#acordeonAyuda">
                <div class="accordion-body">
                    <ol>
                        <li>Tocá <strong>Registrar comida</strong> (arriba a la derecha o el botón + en el celular).</li>
                        <li>Elegí el tipo de comida, la fecha y las horas de inicio y de término.</li>
                        <li>En <strong>¿Qué comiste?</strong> agregá cada alimento: nombre, grupo, preparación y cantidad (% del plato o gramos).</li>
                        <li>Mirá la <strong>composición del plato en vivo</strong> para ver si se acerca a tu regla.</li>
                        <li>Guardá: vas a ver el <strong>resultado de la evaluación</strong> con el detalle de cada regla y restricción.</li>
                    </ol>
                    <div class="nota">
                        <i class="bi bi-moon-stars me-1"></i>Si la comida cruza la medianoche (por ejemplo, empieza 23:30 y termina 00:15), cargá las horas tal cual: se entiende que terminó al día siguiente.
                    </div>
                </div>
            </div>
        </div>

        <div class="accordion-item">
            <h2 class="accordion-header">
                <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#ayudaResultados" aria-expanded="false" aria-controls="ayudaResultados">
                    <i class="bi bi-check2-circle"></i>5. Qué significa Cumple, Parcial y No cumple
                </button>
            </h2>
            <div id="ayudaResultados" class="accordion-collapse collapse" data-bs-parent="#acordeonAyuda">
                <div class="accordion-body">
                    <ul>
                        <li><span class="badge rounded-pill badge-cumple">Cumple</span> todo dentro del plan: cada grupo está dentro de la tolerancia y no hubo restricciones violadas.</li>
                        <li><span class="badge rounded-pill badge-parcial">Parcial</span> algo se desvió un poco: un grupo se pasó de la tolerancia pero no más del doble, o comiste un alimento limitado.</li>
                        <li><span class="badge rounded-pill badge-nocumple">No cumple</span> se rompió algo obligatorio: un alimento prohibido, una preparación no permitida, un horario no permitido, se superó la frecuencia semanal, o un grupo se alejó más del doble de la tolerancia.</li>
                    </ul>
                    <p class="mb-2"><strong>Ayuno intermitente</strong>: cumple si comiste dentro de la ventana y llegaste a las horas de ayuno; parcial si lograste solo una de las dos.</p>
                    <p class="mb-0"><strong>Colores del día</strong> (en Diario): verde desde 70 % de cumplimiento, amarillo desde 40 % y rojo por debajo.</p>
                </div>
            </div>
        </div>

        <div class="accordion-item">
            <h2 class="accordion-header">
                <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#ayudaPantallas" aria-expanded="false" aria-controls="ayudaPantallas">
                    <i class="bi bi-grid"></i>6. Las demás pantallas
                </button>
            </h2>
            <div id="ayudaPantallas" class="accordion-collapse collapse" data-bs-parent="#acordeonAyuda">
                <div class="accordion-body">
                    <ul class="mb-0">
                        <li><strong>Hoy</strong>: el resumen del día, con el ayuno, las reglas de hoy, las comidas registradas, un comentario del día y el ejercicio.</li>
                        <li><strong>Diario</strong>: los últimos 14 días con su color. Tocá un día para ver el detalle.</li>
                        <li><strong>Peso y ejercicio</strong>: registrá tu peso (fecha, kg y una nota) y tu actividad (tipo, duración, intensidad).</li>
                        <li><strong>Estadísticas</strong>: los últimos 30 días, con cumplimiento semanal, evolución del peso y distribución por grupo alimentario.</li>
                        <li><strong>Catálogo</strong>: buscá alimentos y mirá su grupo y si son recomendados, neutros o no deseables para tu plan.</li>
                    </ul>
                </div>
            </div>
        </div>

        <div class="accordion-item">
            <h2 class="accordion-header">
                <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#ayudaDatos" aria-expanded="false" aria-controls="ayudaDatos">
                    <i class="bi bi-shield-lock"></i>7. Tus datos (sin usuario ni contraseña)
                </button>
            </h2>
            <div id="ayudaDatos" class="accordion-collapse collapse" data-bs-parent="#acordeonAyuda">
                <div class="accordion-body">
                    <p>NutriDiario no pide registrarse. La primera vez que entrás, el navegador guarda una cookie con un identificador anónimo que dura dos años, y tus datos quedan asociados a ella.</p>
                    <ul class="mb-0">
                        <li>Si borrás las cookies o usás otro navegador o dispositivo, vas a empezar con un diario vacío.</li>
                        <li>En modo incógnito los datos se pierden al cerrar la ventana.</li>
                        <li>NutriDiario no reemplaza el criterio de tu nutricionista.</li>
                    </ul>
                </div>
            </div>
        </div>

    </div>

</asp:Content>
