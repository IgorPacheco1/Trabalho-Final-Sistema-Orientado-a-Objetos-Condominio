# Sistema de Condomínio

Trabalho final da disciplina **Programação Orientada por Objetos**
PUC Minas – Campus Betim · ADS · 2º/2026
Professor: Jardell Fillipe da Silva

Sistema de console em **C# (.NET 10)** para administrar um condomínio: unidades, moradores, taxas do mês, reservas de áreas comuns e ocorrências.

---

## Integrantes

- Igor Nunes Pacheco
- Eduardo Henrick Souza Lopes
- Davi Satler Rodrigues
- Matheus Lage da Silva
- Raphael Angelo Alves

---

## O que o sistema faz

1. **Unidades e moradores**: cadastrar apartamentos, coberturas e salas comerciais e os moradores de cada uma.
2. **Taxas**: gerar a taxa do mês para todas as unidades, pagar taxas e ver quem está inadimplente.
3. **Reservas**: reservar o salão de festas, a churrasqueira ou a quadra.
4. **Ocorrências**: registrar reclamações/avisos e mudar a situação delas.

### Regras do condomínio

- A taxa é calculada de um jeito diferente para cada tipo de unidade.
- Uma área comum não pode ter duas reservas no mesmo horário.
- Unidade inadimplente (com taxa vencida) não pode reservar área comum.
- Cada área comum tem uma regra própria:
  - Salão de festas: reservar com 7 dias de antecedência
  - Churrasqueira: uso até as 22h
  - Quadra: no máximo 2 horas por reserva
- Toda ocorrência tem autor, data e situação. Ocorrência resolvida não pode mais ser alterada.


---

## Como o código está organizado

```
SistemaCondominio/
├── Program.cs          
├── Menu.cs             
├── Leitura.cs          
└── Modelos/            
    ├── Condominio.cs       
    ├── Unidade.cs          
    ├── Apartamento.cs      
    ├── Cobertura.cs        
    ├── SalaComercial.cs    
    ├── AreaComum.cs        
    ├── SalaoDeFestas.cs    
    ├── Churrasqueira.cs    
    ├── Quadra.cs           
    ├── Morador.cs
    ├── Taxa.cs
    ├── Reserva.cs
    └── Ocorrencia.cs
```

---

## Diagrama de classes

![Diagrama de classes do Sistema de Condomínio](diagrama-de-classes.png)

O código-fonte do diagrama (Mermaid) está em [`diagrama-de-classes.mmd`](diagrama-de-classes.mmd), para facilitar a atualização conforme o projeto evoluir.

---

## Função de cada integrante

- **Igor Nunes Pacheco:** Desenvolvimento das classes [AreaComum](../SistemaCondominio/Models/AreaComum.cs) e [Reserva](../SistemaCondominio/Models/Reserva.cs).
- **Eduardo Henrick Souza Lopes:** Desenvolvimento das classes [Condomínio](../SistemaCondominio/Models/Condominio.cs) e [Menu](../SistemaCondominio/Menu.cs).
- **Davi Satler Rodrigues:** Responsável pelas documentações e [testes](Testes-de-Usabilidade.md).
- **Matheus Lage da Silva:** Desenvolvimento das classes [Morador](../SistemaCondominio/Models/Morador.cs) e [Ocorrência](../SistemaCondominio/Models/Ocorrencia.cs).
- **Raphael Angelo Alves:** Desenvolvimento das classes ([Unidade.cs](../SistemaCondominio/Models/Unidade.cs)) e [Taxa](../SistemaCondominio/Models/Taxa.cs).

**OBS:** Essa divisão de tarefas foi feita ao início do projeto, ao longo da implementação, novas demandas foram surgindo. Com isso, o restante das classes foram desenvolvidas em conjunto na medida em que o projeto evoluia.

## Como compilar e executar

### Passo a passo

1. Clone o repositório e entre na pasta do projeto:

   ```bash
   git clone <URL-DO-REPOSITORIO>
   cd SistemaCondominio
   ```


2. Execute a versão desejada:

   **Interface (UI):**

   ```bash
   dotnet run --project SistemaCondominio.UI
   ```

   **Console:**

   ```bash
   dotnet run --project SistemaCondominio
   ```