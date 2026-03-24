# Control de acceso con HashSet (C#)

## Descripción

Este programa simula un sistema de control de acceso donde se registran códigos de estudiantes. Se ingresan 10 códigos y se almacenan en un `HashSet<string>` para evitar duplicados.

## Temas utilizados

* `HashSet<string>`
* Ciclo `for`
* Condicionales (`if`)
* Validación de duplicados

## ¿Cómo funciona?

1. Se crea un `HashSet<string>` vacío.
2. Se solicitan 10 códigos al usuario.
3. Cada código se intenta agregar al `HashSet`:

   * Si es nuevo → se registra.
   * Si ya existe → se muestra un mensaje de duplicado.
4. Al final, se muestran todos los códigos únicos registrados.

## Ejemplo de ejecución

```id="8y2kqp"
Ingrese el código del estudiante 1: A123
Código registrado.
Ingrese el código del estudiante 2: B456
Código registrado.
Ingrese el código del estudiante 3: A123
Este código ya fue registrado.
...
Ingrese el código del estudiante 10: C789

Códigos registrados:
A123
B456
C789
```

## Notas

* `HashSet` evita duplicados automáticamente.
* El método `Add()` retorna `true` si el elemento se agrega correctamente.
* El orden de los elementos puede variar.

---

## Autor 

Felipe Corredor Silva