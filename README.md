# La Toscana Pedidos

* **Nombre:** Ronald Valdez Francisco
* **Matricula:** 2025-1402

## Descripcion
Aplicación para registrar pedidos de la pizzeria La Toscana, organizar controles con Panel y GroupBox, validar datos y calcular el total a pagar.

## Entradas, proceso y salida
* **Entradas:** Nombre completo, teléfono, cantidad (1 a 20), tamaño de pizza (Personal RD$ 250, Mediana RD$ 450, Familiar RD$ 700), extras por pizza (Queso extra RD$ 80, Pepperoni RD$ 100, Vegetales RD$ 60) y tipo de entrega (Para llevar 5% de descuento, A domicilio recargo de RD$ 150 y en el local sin cambio).
* **Proceso:** Valida campos obligatorios, habilita los extras al elegir tamaño ttambien calcula `subtotal = (tamaño + extras) * cantidad`, aplica descuento o recargo y calcula `total = subtotal - descuento + recargo`.
* **Salida:** Muestra subtotal, descuento, recargo y total a pagar con dos decimales en el panel de resumen, o un mensaje de validacion si falta algun dato.

## Capturas de pantalla
* **Estado inicial:**
  
<img width="824" height="723" alt="image" src="https://github.com/user-attachments/assets/90d39a49-116d-493e-8cc9-409ecdd41e8e" />

* **Calculo realizado:**
  
  <img width="819" height="720" alt="image" src="https://github.com/user-attachments/assets/075e6c7a-7432-48d4-9d4e-e2ac62915c51" />

* **Mensajes de validacion:**
  
  <img width="819" height="723" alt="image" src="https://github.com/user-attachments/assets/22102c98-4e24-477a-87b0-7acd04c5d5e6" />
  
  ---
  <img width="827" height="722" alt="image" src="https://github.com/user-attachments/assets/9f5cf104-e28c-402e-9b36-15ec99eed0a3" />
  
  ---
  <img width="816" height="714" alt="image" src="https://github.com/user-attachments/assets/0d5bd96c-17f6-45eb-ae42-26d92aed1ecf" />
  
  ---
  <img width="822" height="720" alt="image" src="https://github.com/user-attachments/assets/be908c20-4e67-465d-852c-8d270205b6e0" />
  
  ---
  <img width="823" height="723" alt="image" src="https://github.com/user-attachments/assets/8d91cdfe-9ac9-4cec-bf2a-f4d2207a6beb" />
