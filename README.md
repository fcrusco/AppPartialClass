# C# Partial Class Lab

Este repositório contém um exemplo didático em C# para demonstrar o uso de **Partial Classes** e membros estáticos para controle de estado.

---

## 🇧🇷 Português (Brasil)

### Descrição
Este projeto demonstra como dividir a definição de uma única classe em múltiplos arquivos físicos utilizando a palavra-chave `partial`. O exemplo foca em um sistema simples de gestão de usuários.

### Conceitos Aplicados
*   **Partial Classes**: Separação entre dados/estado e comportamento/lógica em arquivos distintos.
*   **Encapsulamento**: Uso de campos privados compartilhados entre as partes da classe.
*   **Contador de ID Estático**: Lógica de autoincremento em memória utilizando o operador de pré-incremento (`++_contadorId`).
*   **Métodos Parciais**: Implementação de ganchos (hooks) de eventos disparados no construtor.

### Estrutura do Projeto
1.  **Usuario.Dados.cs**: Define as propriedades, campos privados e o contador estático.
2.  **Usuario.Logica.cs**: Implementa a validação de acesso e exibição de perfil.
3.  **Program.cs**: Orquestra a criação de instâncias e teste do contador.

---

## 🇺🇸 English

### Description
This project demonstrates how to split a single class definition into multiple physical files using the `partial` keyword. The example focuses on a simple user management system.

### Core Concepts
*   **Partial Classes**: Separation between data/state and behavior/logic across separate files.
*   **Encapsulation**: Shared private fields across different parts of the same class.
*   **Static Id Counter**: In-memory auto-increment logic using the pre-increment operator (`++_contadorId`).
*   **Partial Methods**: Implementation of event hooks triggered within the constructor.

---

## 🇪🇸 Español

### Descripción
Este proyecto demuestra cómo dividir la definición de una sola clase en múltiples archivos físicos utilizando la palabra clave `partial`. El ejemplo se centra en un sistema simple de gestión de usuarios.

### Conceptos Aplicados
*   **Partial Classes**: Separación entre datos/estado y comportamiento/lógica en archivos diferentes.
*   **Encapsulamiento**: Uso de campos privados compartidos entre las partes de la clase.
*   **Contador de ID Estático**: Lógica de autoincremento en memoria utilizando el operador de pre-incremento (`++_contadorId`).
*   **Métodos Parciales**: Implementación de ganchos (hooks) de eventos activados en el constructor.

---
