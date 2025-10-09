# Instrucciones de instalación

## Setup de la base de datos

1. Pararse con una terminal en la carpeta **Datos**, donde se encuentran los archivos `docker-compose.yml` y este `readme.pdf`, junto con los `.sql`.
2. Ejecutar el comando `docker compose up -d`.

## Creación de tablas y datos de prueba

1. En DBeaver, presionar Shift+Ctrl+N o ir al botón de *New Database Connection* arriba a la izquierda.
2. Elegir SQL Server como motor de base de datos.
3. En username ingresar **sa**.
4. En password ingresar **9YUNMFSxOzVlvX2KHFoIpB2WI14y6UEYJ9ZEw5LuwcA=**. El resto de los campos se pueden dejar como están.
5. Clickear en **finalizar** para terminar de configurar la conección.
6. En la conexión creada, presionar click derecho y SQL Editor -> *New SQL Script*.
7. Copiar el contenido del archivo `baseDeDatosVacia.sql` en el editor de DBeaver.
8. Ejecutar el script.
> ⚠️ Este script eliminará la base de datos si ya se encuentra creada, junto con todos los datos.
9. *(Opcional)* Si se desea cargar los datos de prueba, repetir los pasos 7. y 8. con el archivo `BaseDeDatosDePrueba.sql`.

## Abrir la aplicación

1. Ir a la carpeta **Aplicación**.
2. Descomprimir el archivo `publish.zip`.
3. Acceder a la carpeta descomprimida.
4. Ejecutar el archivo `API.exe`.

Alternativamente, se proveen binarios autocontenidos, que ya proveen todos los `.dll` y el *runtime de .NET* para ejecutar la aplicación.
Estos se encuentran en el *release de Github*.