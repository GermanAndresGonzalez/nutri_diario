# NutriDiario

**Planificador de dieta con diario alimentario y evaluación automática de cumplimiento.**
Proyecto desarrollado para el **Hackathon 2026 – Bienestar**.

La persona carga la dieta indicada por su nutricionista (protocolos, reglas de composición y restricciones), registra lo que **realmente** come, el ejercicio y el peso, y la aplicación evalúa automáticamente si se cumplió la dieta y muestra estadísticas de evolución.

> ⚠️ Esta aplicación no reemplaza el criterio de un profesional de la salud. No genera dietas, no modifica indicaciones nutricionales y no ofrece asesoramiento médico.

---

## Tabla de contenidos

- [El problema](#el-problema)
- [Idea central](#idea-central)
- [Características](#características)
- [Capturas de pantalla](#capturas-de-pantalla)
- [Stack tecnológico](#stack-tecnológico)
- [Arquitectura](#arquitectura)
- [Estructura del repositorio](#estructura-del-repositorio)
- [Puesta en marcha](#puesta-en-marcha)
- [Privacidad y datos](#privacidad-y-datos)
- [Documentación](#documentación)
- [Alcance y hoja de ruta](#alcance-y-hoja-de-ruta)
- [Autor](#autor)
- [Licencia](#licencia)

---

## El problema

Seguir una dieta indicada por un profesional es difícil de sostener: las indicaciones suelen ser complejas (ayuno intermitente, proporciones del plato, alimentos o preparaciones a evitar) y es difícil saber, día a día, si realmente se están cumpliendo. Las apps habituales se centran en calorías y no contemplan las reglas particulares de cada plan.

## Idea central

NutriDiario separa dos mundos:

| | Plan (la dieta) | Diario (la realidad) |
|---|---|---|
| **Qué es** | Lo que indicó el nutricionista | Lo que la persona realmente comió |
| **Contenido** | Protocolos, reglas de composición, restricciones | Alimentos, horarios, porciones, ejercicio, peso |
| **Carga** | Una vez, al iniciar la dieta | A diario, en texto libre y sin autocompletar desde el plan |

El sistema **cruza ambos mundos**: no pregunta "¿comiste lo que tocaba?", sino que evalúa si lo que se comió cumple las reglas (por ejemplo, 50 % verduras verdes, 25 % proteína y 25 % almidones; ventana de alimentación respetada; sin alimentos prohibidos). Así el dato registrado refleja la comida real.

## Características

**Dieta y protocolos**
- Múltiples protocolos simultáneos: horarios fijos, ayuno intermitente (ej. 16:8).
- Reglas de composición del plato por tipo de comida, con porcentaje objetivo, tolerancia y modo de medición (visual o por cantidad).
- Restricciones de alimentos, preparaciones, horarios y frecuencia máxima semanal.

**Diario**
- Registro de comidas con horario de inicio y de término, ítems reales y cantidad de porciones.
- Clasificación de cada ítem por grupo alimentario, con sugerencias a partir del catálogo.
- Registro de ejercicio (tipo, duración, intensidad), peso y comentarios.

**Evaluación y seguimiento**
- Evaluación automática de cada comida: *Cumple*, *Parcial* o *No cumple*, con detalle por regla.
- Cumplimiento del ayuno: ventana respetada y horas de ayuno reales.
- Estadísticas de peso, cumplimiento semanal y consumo por grupo alimentario.
- Historial de días y dietas finalizadas.

**Catálogo de alimentos**
- Alimentos precargados con grupo alimentario y clasificación (*Recomendado*, *Neutro*, *No deseable*).
- Ampliable por la persona; los alimentos nuevos quedan *sin clasificar* hasta que los revise.

## Capturas de pantalla

> _Pendiente: agregar capturas en `/docs/img` y enlazarlas aquí._

<!--
![Pantalla Hoy](docs/img/hoy.png)
![Registrar comida](docs/img/registrar-comida.png)
![Estadísticas](docs/img/estadisticas.png)
-->

## Stack tecnológico

| Capa | Tecnología |
|---|---|
| Presentación | ASP.NET Web Forms, HTML, CSS, Bootstrap 5.3, JavaScript, Chart.js |
| Lógica de negocio | C# (.NET Framework 4.8) |
| Acceso a datos | Repositorios con consultas parametrizadas (ADO.NET) |
| Base de datos | SQL Server |

## Arquitectura

Arquitectura por capas, con el motor de evaluación aislado para poder probarlo de forma independiente:

```
NutriDiario.Web      →  páginas, Master Page, JS/CSS
        ↓
NutriDiario.Negocio  →  entidades, reglas de negocio, motor de evaluación
        ↓
NutriDiario.Datos    →  repositorios y acceso a SQL Server
        ↓
SQL Server
```

## Estructura del repositorio

```
NutriDiario/
├── docs/                  # Especificación de requisitos (ERS) y documentación
├── database/              # Scripts SQL (esquema y datos iniciales)
├── NutriDiario.Web/
├── NutriDiario.Negocio/
├── NutriDiario.Datos/
├── NutriDiario.Tests/     # Pruebas del motor de evaluación
├── NutriDiario.sln
└── README.md
```

> La estructura puede variar a medida que avance el desarrollo.

## Puesta en marcha

### Requisitos

- Visual Studio 2022 (con la carga de trabajo *ASP.NET y desarrollo web*)
- .NET Framework 4.8
- SQL Server (Express, LocalDB o superior)

### Pasos

1. **Clonar el repositorio**
   ```bash
   git clone https://github.com/<tu-usuario>/NutriDiario.git
   cd NutriDiario
   ```

2. **Crear la base de datos**
   Ejecutar los scripts de la carpeta `database/` en el orden indicado (esquema primero, datos iniciales después).

3. **Configurar la cadena de conexión**
   En `NutriDiario.Web/Web.config`, ajustar la cadena `NutriDiarioDb` a tu instancia de SQL Server:
   ```xml
   <connectionStrings>
     <add name="NutriDiarioDb"
          connectionString="Server=(localdb)\MSSQLLocalDB;Database=NutriDiario;Integrated Security=true;"
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```
   > No subas credenciales reales al repositorio. En producción, definilas solo en el servidor de hosting.

4. **Ejecutar**
   Abrir `NutriDiario.sln` en Visual Studio, establecer `NutriDiario.Web` como proyecto de inicio y presionar `F5`.

## Privacidad y datos

La aplicación **no tiene login ni administración de usuarios**. Para que cada visitante vea solo sus propios datos, se usa un **identificador anónimo por dispositivo**: una cookie con un GUID que se asocia a cada registro.

- No se solicitan datos personales como nombre, correo o contraseña.
- Los datos quedan ligados al navegador: si se borra la cookie, se pierde el acceso a ellos.
- El esquema de base de datos está preparado para incorporar usuarios autenticados en una versión futura.

## Documentación

La especificación de requisitos de software sigue la estructura de **IEEE Std 830-1998** y se complementa con **ISO/IEC/IEEE 29148:2011**. Se encuentra en la carpeta [`/docs`](docs/).

## Alcance y hoja de ruta

**Versión del hackathon (MVP)**
- [ ] Dieta con protocolos, reglas de composición y restricciones
- [ ] Catálogo de alimentos precargado
- [ ] Diario de comidas reales con evaluación de cumplimiento
- [ ] Cumplimiento del ayuno intermitente
- [ ] Registro de peso y ejercicio
- [ ] Vista "Hoy", estadísticas básicas e historial

**Versión 2 (posterior al hackathon)**
- [ ] Multiusuario con autenticación
- [ ] Detección de cambios de hábitos entre períodos
- [ ] Relación entre ejercicio y evolución del peso
- [ ] Datos avanzados de ejercicio (distancia, calorías, pasos)
- [ ] Configuración de grupos alimentarios, unidades y preferencias
- [ ] Exportación de datos

**Fuera de alcance**
- Generación automática de dietas
- Cálculo de calorías y macronutrientes
- Asesoramiento médico o nutricional

## Autor

**<Tu nombre>** – [@<tu-usuario>](https://github.com/<tu-usuario>)

Proyecto realizado de forma individual para el Hackathon 2026.

## Licencia

_Pendiente de definir. Revisar las bases del hackathon antes de elegir una licencia._
