<p align="center">
  <img src="docs/imagenes/logo-intech.svg" alt="INTECH - Ingeniería y Tecnología Hernández" width="600" />
</p>

Proyecto final de la materia Programación Aplicada 1.

INTECH (Ingeniería y Tecnología Hernández) es un sistema web para gestionar los servicios de la empresa: clientes, solicitudes, visitas, levantamientos, cotizaciones, órdenes de trabajo, inventario y reportes, con acceso por roles (Administrador, Gerente y Técnico).

## Enlaces

- Sistema: <a href="https://intech-ceandcfbb2ckbebt.westus-01.azurewebsites.net/" target="_blank">https://intech-ceandcfbb2ckbebt.westus-01.azurewebsites.net/</a>
- API: <a href="https://intechapi-anf6faa3gfguhcd9.westus-01.azurewebsites.net/scalar" target="_blank">https://intechapi-anf6faa3gfguhcd9.westus-01.azurewebsites.net/scalar</a>

## Integrantes

| Nombre | Matrícula |
|---|---|
| Jeison Amparo Abreu | 1000-5296 |
| Dionicio Hernández Pujols | 1000-5331 |

## Credenciales

| Nombre | Rol | Usuario | Contraseña |
|---|---|---|---|
| Administrador | Administrador | admin | admin@26 |
| Dionicio Hernández | Gerente | dionicio | dionicio@ |
| Scarlet Pujols | Gerente | scarlet | scarlet@26 |
| Marcelino Gutierres | Técnico | marcelino | marcelino@ |
| Luis Martínez | Técnico | luis | luis@2026 |

## Manual de uso

Para ver cómo se usa el sistema paso a paso (qué hace cada rol, el flujo de un servicio y los reportes), abre el [Manual de uso](docs/manual/MANUAL.md).

## Registros

### Registros normales (6)

| Registro | Qué hace |
|---|---|
| Clientes | Guarda los datos de los clientes y sus teléfonos. |
| Proveedores | Guarda los proveedores a los que se les compran artículos. |
| Servicios | Catálogo de servicios que ofrece la empresa, con su categoría y precio. |
| Artículos | Inventario de artículos y materiales, con su categoría y existencia. |
| Agendas | Programa las visitas a los clientes y asigna los técnicos. |
| Usuarios | Crea las cuentas de los gerentes y técnicos, con su usuario, contraseña y rol. |

### Registros con detalle (6)

| Registro | Qué hace |
|---|---|
| Solicitudes | El cliente pide uno o varios servicios. |
| Levantamientos | El técnico revisa el lugar y anota los artículos que hacen falta. |
| Cotizaciones | Presupuesto con los servicios y artículos que se le ofrecen al cliente. |
| Órdenes de trabajo | Trabajo que realiza el técnico y los artículos que usa. |
| Entradas | Compras a proveedores que suman existencia al inventario. |
| Cobros | Pagos que hace el cliente, con su fecha, método de pago y monto. |

## Integrantes

| Nombre | Matrícula |
|---|---|
| Jeison Amparo Abreu | 1000-5296 |
| Dionicio Hernández Pujols | 1000-5331 |

## Diagrama de base de datos

![Diagrama de base de datos](docs/diagramas/Diagrama_BaseDatos_INTECH.png)
