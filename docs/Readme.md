# Sistema de Condomínio

Trabalho final da disciplina **Programação Orientada por Objetos**
PUC Minas – Campus Betim · ADS · 2º/2026
Professor: Jardell Fillipe da Silva

Sistema em **C# (.NET 10)** para administrar um condomínio: unidades, moradores, taxas do mês, reservas de áreas comuns e ocorrências.

O sistema pode ser usado de duas formas, que compartilham as mesmas classes de domínio:

- **Console** (`SistemaCondominio`): menu interativo, obrigatório no trabalho.
- **Interface gráfica** (`SistemaCondominio.UI`): telas em Windows Forms, item opcional implementado pelo grupo.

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
SistemaCondominio.slnx
├── SistemaCondominio/              ← console + classes de domínio
│   ├── Program.cs
│   ├── Menu.cs
│   ├── Leitura.cs
│   ├── Models/
│   │   ├── Condominio.cs
│   │   ├── Unidade.cs
│   │   ├── Apartamento.cs
│   │   ├── Cobertura.cs
│   │   ├── SalaComercial.cs
│   │   ├── Morador.cs
│   │   ├── Taxa.cs
│   │   ├── AreaComum.cs
│   │   ├── SalaoDeFestas.cs
│   │   ├── Churrasqueira.cs
│   │   ├── Quadra.cs
│   │   ├── Reserva.cs
│   │   ├── Ocorrencia.cs
│   │   └── SituacaoOcorrencia.cs
│   └── Exceptions/
│       ├── RegraDeNegocioException.cs
│       ├── UnidadeInadimplenteException.cs
│       ├── HorarioIndisponivelException.cs
│       └── RegraDaAreaException.cs
├── SistemaCondominio.UI/           ← interface gráfica (Windows Forms)
│   ├── Program.cs
│   ├── FormPrincipal.cs
│   ├── AbaUnidadesControl.cs
│   ├── AbaFinanceiroControl.cs
│   ├── AbaReservasControl.cs
│   ├── AbaOcorrenciasControl.cs
│   ├── ModaisSistema.cs
│   ├── ModernControls.cs
│   ├── RoundedPanel.cs
│   ├── Theme.cs
│   └── VectorIcons.cs
└── docs/
    ├── Readme.md
    ├── Testes-de-Usabilidade.md
    ├── diagrama-de-classes.mmd
    └── diagrama-de-classes.png
```

---

## Diagrama de classes

![Diagrama de classes do Sistema de Condomínio](diagrama-de-classes.png)

O código-fonte do diagrama (Mermaid) está em [`diagrama-de-classes.mmd`](diagrama-de-classes.mmd), para facilitar a atualização conforme o projeto evoluir.

---

## Função de cada integrante

- **Igor Nunes Pacheco:** Desenvolvimento das classes [AreaComum](../SistemaCondominio/Models/AreaComum.cs), [SalaoDeFestas](../SistemaCondominio/Models/SalaoDeFestas.cs), [Churrasqueira](../SistemaCondominio/Models/Churrasqueira.cs), [Quadra](../SistemaCondominio/Models/Quadra.cs) e [Reserva](../SistemaCondominio/Models/Reserva.cs), das [exceções personalizadas](../SistemaCondominio/Exceptions) e das opções de reserva no menu.
- **Eduardo Henrick Souza Lopes:** Desenvolvimento das classes [Condomínio](../SistemaCondominio/Models/Condominio.cs), [Menu](../SistemaCondominio/Menu.cs) e [Leitura](../SistemaCondominio/Leitura.cs), e da [interface gráfica](../SistemaCondominio.UI).
- **Davi Satler Rodrigues:** Responsável pelas documentações e [testes](Testes-de-Usabilidade.md).
- **Matheus Lage da Silva:** Desenvolvimento das classes [Morador](../SistemaCondominio/Models/Morador.cs) e [Ocorrência](../SistemaCondominio/Models/Ocorrencia.cs).
- **Raphael Angelo Alves:** Desenvolvimento das classes [Unidade](../SistemaCondominio/Models/Unidade.cs), [Apartamento](../SistemaCondominio/Models/Apartamento.cs), [Cobertura](../SistemaCondominio/Models/Cobertura.cs), [SalaComercial](../SistemaCondominio/Models/SalaComercial.cs) e [Taxa](../SistemaCondominio/Models/Taxa.cs).

**OBS:** Essa divisão de tarefas foi feita ao início do projeto, ao longo da implementação, novas demandas foram surgindo. Com isso, o restante das classes foram desenvolvidas em conjunto na medida em que o projeto evoluia.

## Como compilar e executar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Windows, para a interface gráfica (Windows Forms só roda no Windows). O console roda em qualquer sistema.

### Passo a passo

1. Clone o repositório e entre na pasta dele:

   ```bash
   git clone https://github.com/IgorPacheco1/Trabalho-Final-Sistema-Orientado-a-Objetos-Condominio.git
   cd Trabalho-Final-Sistema-Orientado-a-Objetos-Condominio
   ```

2. Execute a versão desejada:

   **Console:**

   ```bash
   dotnet run --project SistemaCondominio
   ```

   **Interface gráfica (UI):**

   ```bash
   dotnet run --project SistemaCondominio.UI
   ```

   Também é possível abrir o arquivo `SistemaCondominio.slnx` no Visual Studio e escolher qual projeto executar.
