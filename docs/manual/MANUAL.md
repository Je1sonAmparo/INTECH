# Manual de uso de INTECH

Guía rápida para usar el sistema. Para volver a la página principal del proyecto, abre el [README](../../README.md).

## 1. Cómo entrar

1. Abre el [sistema](https://intech-ceandcfbb2ckbebt.westus-01.azurewebsites.net/).
2. Escribe el **usuario** y la **contraseña**. Los de prueba están en la tabla de [Credenciales del README](../../README.md#credenciales).
3. Pulsa **Iniciar sesión**. Cada rol ve su propio menú a la izquierda (en el celular, se abre con el botón del menú).

El sistema es cerrado: no hay registro público. Las cuentas nuevas las crea el administrador o el gerente desde **Usuarios**.
La sesión se cierra sola cuando pasan 30 minutos sin ninguna pestaña del sistema abierta.

![Pantalla de inicio de sesión](capturas/01-login.png)

## 2. Qué hace cada rol

### Administrador

- Tiene todo lo del gerente.
- En **Usuarios** crea, modifica, desactiva y elimina las cuentas de los gerentes y técnicos.

![Registro de usuarios](capturas/15-usuarios.png)

### Gerente

- **Clientes, Servicios, Inventario y Proveedores:** registra y mantiene los datos de la empresa.
- **Solicitudes:** registra lo que pide cada cliente.
- **Agenda:** programa las visitas y asigna los técnicos.
- **Levantamientos y Cotizaciones:** revisa lo que anotó el técnico y prepara el presupuesto.
- **Órdenes de trabajo y Cobros:** controla el trabajo realizado y los pagos del cliente.
- **Entradas Inventario:** registra las compras a los proveedores, que suman existencia al inventario.
- **Historial:** consulta todos los cambios de cada solicitud.
- **Reportes:** consulta los reportes del negocio.
- **Usuarios:** crea las cuentas de los técnicos.

Al entrar, el gerente ve el resumen del día: solicitudes pendientes, visitas, levantamientos, órdenes nuevas, la próxima visita y la actividad reciente. Abajo están los **accesos rápidos** para crear una solicitud, crear una visita o ir directo a levantamientos, órdenes de trabajo y clientes.

![Inicio del gerente](capturas/02-inicio-gerente.png)

### Técnico

- **Agenda:** ve sus visitas del día, la semana y el mes, y puede agendar visitas de levantamiento.
- **Solicitudes y Clientes:** consulta los datos de los trabajos que tiene asignados.
- **Levantamientos:** anota en el lugar los servicios que se pueden instalar.
- **Órdenes de trabajo:** marca el trabajo como realizado y deja sus observaciones.
- **Historial:** consulta los cambios de sus solicitudes.

El técnico tiene un menú más corto y en su inicio ve sus propias visitas y pendientes. También tiene sus **accesos rápidos** para ver solicitudes, crear una visita o ir a levantamientos, órdenes de trabajo y clientes.

![Inicio del técnico](capturas/16-inicio-tecnico.png)

Todos los roles tienen la campana de **notificaciones** arriba y pueden cambiar sus datos en **Mi cuenta**.

## 3. Flujo de un servicio, paso a paso

| Paso | Quién | Dónde | Qué se hace | Estado de la solicitud |
|---|---|---|---|---|
| 1 | Gerente | Solicitudes → Crear Solicitud | Se elige el cliente, la dirección y los servicios que pide. | Pendiente |
| 2 | Gerente o técnico | Agenda | Se programa la visita de levantamiento y se asignan los técnicos. | En proceso |
| 3 | Técnico | Levantamientos | Se anotan las mediciones y si cada servicio es viable. | En espera administración |
| 4 | Gerente | Cotizaciones → Crear Cotización | Se arma el presupuesto con los servicios y los artículos. | En revisión |
| 5 | Gerente | Cotizaciones | Se envía al cliente y se marca si la aprobó o la rechazó. | Enviada al cliente → Aprobada / Rechazada |
| 6 | Gerente | Órdenes de trabajo y Agenda | Se crea la orden de trabajo y se programa la visita de instalación. | Aprobada |
| 7 | Técnico | Órdenes de trabajo | Se marca el trabajo como realizado. | Pendiente de cobro |
| 8 | Gerente | Cobros | Se registran los pagos del cliente hasta saldar la cotización. | Finalizada |

Si el cliente ya no quiere el servicio, la solicitud se puede **cancelar**, y si una visita no se puede hacer, se cancela desde la **Agenda** con su motivo.
Cada cambio queda guardado en el **Historial**, con el usuario y la fecha.

### Paso 1: Registrar la solicitud

En **Solicitudes** se ven todas las solicitudes con su estado. Con **Crear Solicitud** se elige el cliente, se escribe la dirección y se agregan los servicios que pide.

![Registro de solicitudes](capturas/03-solicitudes.png)

![Crear una solicitud](capturas/04-crear-solicitud.png)

### Paso 2: Programar la visita

En **Agenda** se programa la visita con **Nueva visita** y se asignan uno o varios técnicos. La visita de levantamiento la puede agendar el gerente o el propio técnico; la de instalación (orden de trabajo) la agenda el gerente. La agenda se puede ver por día, semana o mes.

![Agenda de visitas](capturas/05-agenda.png)

### Paso 3: Hacer el levantamiento

El técnico abre **Levantamientos**, busca la solicitud que le toca y anota las mediciones y si cada servicio se puede instalar.

![Levantamientos del técnico](capturas/06-levantamientos-tecnico.png)

### Pasos 4 y 5: Cotizar y enviar al cliente

En **Cotizaciones** el gerente crea el presupuesto con los servicios y los artículos, lo envía al cliente y marca si lo aprobó o lo rechazó. Cada cotización se puede ver e imprimir.

![Registro de cotizaciones](capturas/07-cotizaciones.png)

![Detalle de una cotización](capturas/08-detalle-cotizacion.png)

### Pasos 6 y 7: Orden de trabajo

Con la cotización aprobada, el gerente crea la orden de trabajo y programa la visita de instalación. Al terminar, el técnico marca la orden como realizada desde su menú.

![Órdenes de trabajo del gerente](capturas/09-ordenes-trabajo.png)

![Órdenes de trabajo del técnico](capturas/10-ordenes-tecnico.png)

### Paso 8: Cobrar

En **Cobros** se registran los pagos del cliente (puede pagar en partes y con distintos métodos). Cuando se salda la cotización, la solicitud pasa a **Finalizada**.

![Registro de cobros](capturas/11-cobros.png)

### Historial

En **Historial** se ven las solicitudes finalizadas y, en cada una, todos sus cambios con el usuario y la fecha.

![Historial de solicitudes](capturas/12-historial.png)

## 4. Reportes

En **Reportes** cada reporte tiene un filtro de fechas (**Desde** y **Hasta**), un combo para filtrar, tarjetas con los totales, un gráfico de pastel, un gráfico de barras por mes y una tabla de detalle.

![Lista de reportes](capturas/13-reportes.png)

| Reporte | Para qué sirve |
|---|---|
| Servicios realizados | Ver qué servicios se instalaron en las órdenes realizadas. |
| Ganancias | Ver lo que dejaron los trabajos después del costo de los materiales. |
| Cuentas por cobrar | Ver qué clientes deben y desde hace cuánto. |
| Existencia de inventario | Ver el valor del almacén y los artículos sin existencia. |
| Compras a proveedores | Ver cuánto se le compró a cada proveedor. |
| Recaudación | Ver cuánto dinero entró y por qué método de pago. |
| Clientes principales | Ver qué clientes compran más, cuánto pagaron y cuánto deben. |
| Seguimiento de solicitudes | Ver en qué estado están las solicitudes y cuántas llegaron a cotización. |
| Viabilidad de levantamientos | Ver qué servicios se pueden instalar según los levantamientos. |
| Efectividad de cotizaciones | Ver cuántas cotizaciones se aprueban y cuánto tarda el cliente en responder. |
| Rendimiento de técnicos | Ver el trabajo y las horas de cada técnico. |
| Cumplimiento de visitas | Ver cuántas visitas se atendieron y cuántas se cancelaron. |
| Actividad de usuarios | Ver qué ha hecho cada usuario en el sistema y cuándo fue su última actividad. |

Ejemplo: el reporte de **Ganancias**, con lo que ingresó, lo que costaron los materiales y lo que quedó de ganancia en cada orden de trabajo.

![Reporte de ganancias](capturas/14-reporte-ganancias.png)
