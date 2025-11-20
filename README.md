📘 Instalación y Configuración del Proyecto Unity
🚀 1. Requisitos Previos

Antes de abrir el proyecto, asegúrate de tener:

Unity Hub

Unity (misma versión del proyecto)
Revisa:

ProjectSettings/ProjectVersion.txt


Git instalado
https://git-scm.com/downloads

📥 2. Clonar el Repositorio

Ejecuta este comando en tu terminal:

git clone https://github.com/UchihaGitHubb/lex-virtual-unity.git


Esto descargará una copia completa del proyecto.

📂 3. Abrir el Proyecto en Unity

Abre Unity Hub

Clic en Open

Selecciona la carpeta:

lex-virtual-unity/


Elige la misma versión de Unity que aparece en ProjectVersion.txt

⚠️ Usar otra versión puede generar errores de shaders, materiales o scripts.

⏳ 4. Primer Cargado del Proyecto

Unity reconstruirá automáticamente:

Carpeta /Library

Shaders

Texturas

Importaciones de modelos

Esto puede tardar entre 1 y 5 minutos.
Es normal.

🎯 5. Escenas Principales

Las escenas están en:

Assets/Scenes/


Escenas importantes:

LoginScene.unity

RegisterScene.unity

VideoIntro.unity (Main Menu)

EscenaAbogado.unity (si aplica)

Para comenzar, abre:

Assets/Scenes/LoginScene.unity

🔧 6. Solución de Problemas Comunes
❗ Error: “GUID already exists”

Cierra Unity

Borra la carpeta /Library/

Abre el proyecto nuevamente

Unity la reconstruirá limpia.

❗ Error: “Missing Scripts”

Ejecuta en Unity:

Assets → Reimport All

❗ Error: “Packages Missing”

Unity reinstalará automáticamente los paquetes desde:

Packages/manifest.json
Packages/packages-lock.json


Solo espera.

❗ Error: “Scene not included in build”

Abrir:

File → Build Settings


Y agregar las escenas con Add Open Scenes.

🔄 7. Cómo Actualizar o Subir Cambios (Desarrolladores)
Subir cambios
git add .
git commit -m "Descripción de tus cambios"
git push

Bajar cambios del equipo
git pull


📌 8. Notas Importantes

No subir carpetas como /Library, /Temp, /Obj, /Build, /Builds, /Logs

No subir archivos ejecutables

Unity recrea automáticamente todos los archivos necesarios

TODOS los .meta deben mantenerse en el repo (ya están incluidos)

✅ Listo para trabajar

Con estos pasos cualquier desarrollador podrá clonar, abrir y trabajar en el proyecto sin errores y con la configuración correcta.
