# Instrucciones de despliegue

> ⚠️ Estas instrucciones difieren de las de la documentación principal. Para el deploy, se recomienda simplemente ejecutar `docker compose up -d` en la raíz del repositorio, estas instrucciones no son necesarias.<br>
Sin embargo, si se desea no depender del código fuente para hacer el deploy, dentro de esta carpeta se proveen las instrucciones para ello.

## Despliegue estándar

1. Descargar el archivo `images.tar` de la release de Github. Colocar el archivo dentro de esta carpeta `Datos`.
2. En una terminal dentro de esta carpeta `Datos`, ejecutar `docker load -i images.tar`.
3. Ejecutar `docker compose up -d`.

## Para cargar datos de prueba

El deploy con docker ya crea automáticamente las tablas de la base de datos. Sin embargo, si se desea hacer de forma manual, se pueden seguir los siguientes pasos.

1. En un terminal dentro de esta carpeta `Datos`, ejecutar `docker compose up sql-server -d`.
2. En DBeaver, presionar Shift+Ctrl+N o ir al botón de *New Database Connection* arriba a la izquierda.
3. Elegir SQL Server como motor de base de datos.
4. En username ingresar **sa**.
5. En password ingresar **9YUNMFSxOzVlvX2KHFoIpB2WI14y6UEYJ9ZEw5LuwcA=**. El resto de los campos se pueden dejar como están.
6. Clickear en **finalizar** para terminar de configurar la conección.
7. En la conexión creada, presionar click derecho y SQL Editor -> *New SQL Script*.
8. Copiar el contenido del archivo `baseDeDatosVacia.sql` en el editor de DBeaver.
9. Ejecutar el script.
> ⚠️ Este script eliminará la base de datos si ya se encuentra creada, junto con todos los datos.
10. *(Opcional)* Si se desea cargar los datos de prueba, repetir los pasos 7. y 8. con el archivo `BaseDeDatosDePrueba.sql`.
11. Luego seguir los pasos 1 y 2 de la sección de [despliegue estándar](#despliegue-estándar).