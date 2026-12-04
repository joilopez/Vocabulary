<!-- AI_DISCLAIMER v1.0 -->
# Política de comparación de respuestas

> This file has been created (totally or partially) with the assistance of artificial intelligence tools.
> All content has been generated under the direct supervision of a named individual,
> and under the AI.Backbone Orchestrator Compliance framework

Las respuestas conservan su texto original. Para comparar se utiliza una clave separada que:

1. convierte a Unicode normalizado FormD;
2. elimina marcas diacríticas;
3. elimina puntuación Unicode;
4. elimina espacios iniciales/finales y colapsa secuencias de espacio Unicode;
5. compara con mayúsculas invariantes.

Los espacios internos permanecen significativos. Por ejemplo, «New York» no equivale a
«NewYork». Las respuestas vacías se rechazan. Una pareja de la lista que genere una clave
duplicada impide iniciar el cuestionario hasta corregirla.
