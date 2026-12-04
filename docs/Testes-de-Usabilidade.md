# Relatório de Testes – Sistema de Condomínio

Relatório de testes funcionais do **Sistema de Condomínio** (C# / .NET 10): unidades, moradores, taxas, reservas de áreas comuns e ocorrências.

---

## Integrantes

- Igor Nunes Pacheco
- Eduardo Henrick Souza Lopes
- Davi Satler Rodrigues
- Matheus Lage da Silva
- Raphael Angelo Alves

---

## Resultados detalhados do SistemaCondominio


### Unidades

| ID | Caso de teste | Resultado |
|---|---|---|
| UN-01 | Apartamento 80 m² e 2 vagas: taxa = 80*5 + 2*30 = 460,00 | Passou |
| UN-02 | Apartamento sem vagas: taxa = área * 5 | Passou |
| UN-03 | Cobertura 100 m², terraço 40 m², sem piscina: (100+20)*5 = 600,00 | Passou |
| UN-04 | Cobertura com piscina soma adicional de R$ 150,00 (750,00) | Passou |
| UN-05 | Sala comercial 30 m²: 30*7 + 50 = 260,00 | Passou |
| UN-06 | Polimorfismo: cada tipo calcula taxa diferente para a mesma área | Passou |
| UN-07 | Rejeita número de unidade vazio | Passou |
| UN-08 | Rejeita número de unidade só com espaços | Passou |
| UN-09 | Rejeita área zero | Passou |
| UN-10 | Rejeita área negativa | Passou |
| UN-11 | Rejeita quantidade de vagas negativa | Passou |
| UN-12 | Rejeita área de terraço negativa | Passou |


### Moradores

| ID | Caso de teste | Resultado |
|---|---|---|
| MO-01 | Cadastra morador válido (CPF 11 dígitos, telefone 11 dígitos) | Passou |
| MO-02 | Aceita telefone fixo com 10 dígitos | Passou |
| MO-03 | Rejeita nome vazio | Passou |
| MO-04 | Rejeita nome só com espaços | Passou |
| MO-05 | Rejeita CPF com 10 dígitos | Passou |
| MO-06 | Rejeita CPF com 12 dígitos | Passou |
| MO-07 | Rejeita CPF com letras | Passou |
| MO-08 | Rejeita CPF formatado (000.000.000-00) | Passou |
| MO-09 | Rejeita telefone com 9 dígitos | Passou |
| MO-10 | Rejeita telefone com 12 dígitos | Passou |
| MO-11 | Rejeita telefone com letras/símbolos | Passou |
| MO-12 | Rejeita CPF duplicado na mesma unidade | Passou |
| MO-13 | Rejeita morador nulo | Passou |
| MO-14 | Busca de morador por CPF em qualquer unidade do condomínio | Passou |
| MO-15 | Busca de CPF inexistente retorna null | Passou |
| MO-16 | Busca com CPF vazio retorna null | Passou |


### Taxas

| ID | Caso de teste | Resultado |
|---|---|---|
| TX-01 | Cria taxa válida (não paga, sem data de pagamento) | Passou |
| TX-02 | Rejeita mês 0 e mês 13 na criação de Taxa | Passou |
| TX-03 | Rejeita valor zero ou negativo | Passou |
| TX-04 | Rejeita ano anterior a 2000 | Passou |
| TX-05 | Taxa não paga e vencida ontem está vencida | Passou |
| TX-06 | Taxa que vence hoje ainda NÃO está vencida | Passou |
| TX-07 | Taxa com vencimento futuro não está vencida | Passou |
| TX-08 | Pagar taxa marca como paga e registra data | Passou |
| TX-09 | Taxa vencida e paga deixa de estar vencida | Passou |
| TX-10 | Pagar taxa duas vezes lança InvalidOperationException | Passou |
| TX-11 | Gerar taxas duas vezes no mesmo mês ignora as já existentes | Passou |
| TX-12 | Gerar taxas de mês novo com unidade nova: gera só a que falta | Passou |
| TX-13 | Gerar taxas com mês 0 / 13 lança ArgumentException | Passou |
| TX-14 | Gerar taxas com ano 1999 lança ArgumentException | Passou |
| TX-15 | Gerar taxas sem unidades lança InvalidOperationException | Passou |


### Reservas

| ID | Caso de teste | Resultado |
|---|---|---|
| RE-01 | Condomínio já nasce com 3 áreas comuns (Salão, Churrasqueira, Quadra) | Passou |
| RE-02 | Quadra: reserva de 1 hora é aceita | Passou |
| RE-03 | Quadra: reserva de exatamente 2 horas é aceita (limite) | Passou |
| RE-04 | Quadra: reserva de 2h01 é rejeitada | Passou |
| RE-05 | Quadra: reserva de 3 horas é rejeitada | Passou |
| RE-06 | Churrasqueira: termina às 22:00 em ponto é aceita (limite) | Passou |
| RE-07 | Churrasqueira: termina às 22:01 é rejeitada | Passou |
| RE-08 | Churrasqueira: reserva que atravessa a meia-noite é rejeitada | Passou |
| RE-09 | Churrasqueira: início de madrugada (03:00) é aceito (regra só limita o fim) | Observação |
| RE-10 | Salão: reserva com 7 dias de antecedência é aceita (limite) | Passou |
| RE-11 | Salão: reserva com 6 dias de antecedência é rejeitada | Passou |
| RE-12 | Salão: reserva para amanhã é rejeitada | Passou |
| RE-13 | Salão: reserva com 30 dias de antecedência é aceita | Passou |
| RE-14 | Conflito: mesma área, horários sobrepostos → HorarioIndisponivelException | Passou |
| RE-15 | Conflito: horário idêntico é rejeitado | Passou |
| RE-16 | Conflito: nova reserva totalmente dentro da existente é rejeitada | Passou |
| RE-17 | Reservas adjacentes (fim = início da próxima) são aceitas | Passou |
| RE-18 | Áreas diferentes no mesmo horário não conflitam | Passou |
| RE-19 | Mensagem de conflito identifica a unidade que ocupa o horário | Passou |
| RE-20 | Unidade inadimplente não pode reservar (UnidadeInadimplenteException) | Passou |
| RE-21 | Após pagar a taxa vencida, a unidade volta a poder reservar | Passou |
| RE-22 | Reserva negada por inadimplência não é gravada na lista | Passou |
| RE-23 | Inadimplência tem prioridade sobre a regra da área | Passou |
| RE-24 | Rejeita reserva com fim antes do início | Passou |
| RE-25 | Rejeita reserva com fim igual ao início | Passou |
| RE-26 | Rejeita reserva em data/hora passada | Passou |
| RE-27 | Rejeita reserva com unidade nula | Passou |
| RE-28 | Área comum: rejeita nome vazio e capacidade ≤ 0 | Passou |


### Ocorrências

| ID | Caso de teste | Resultado |
|---|---|---|
| OC-01 | Nova ocorrência nasce Aberta, com autor e data atual | Passou |
| OC-02 | Rejeita descrição vazia/só espaços | Passou |
| OC-03 | Rejeita autor nulo | Passou |
| OC-04 | Aberta → Em Andamento é permitido | Passou |
| OC-05 | Em Andamento → Resolvida é permitido | Passou |
| OC-06 | Aberta → Resolvida direto é bloqueado | Passou |
| OC-07 | Em Andamento → Aberta é bloqueado | Passou |
| OC-08 | Ocorrência resolvida não pode mais ser alterada (→ Aberta) | Passou |
| OC-09 | Ocorrência resolvida não pode mais ser alterada (→ Em Andamento) | Passou |
| OC-10 | Mudar para a mesma situação é rejeitado | Passou |
| OC-11 | Valor de enum inválido (0, 4, 99) é rejeitado | Passou |
| OC-12 | Condomínio registra ocorrência e expõe coleção IReadOnlyList | Passou |
| OC-13 | Condomínio rejeita ocorrência nula | Passou |
| OC-14 | Condomínio rejeita nome vazio | Passou |


### Leitura

| ID | Caso de teste | Resultado |
|---|---|---|
| LE-01 | LerInt ignora texto inválido e aceita o próximo valor | Passou |
| LE-02 | LerString repete enquanto a entrada for vazia | Passou |
| LE-03 | LerBool aceita s/sim/n/nao/não (qualquer caixa) | Passou |
| LE-04 | LerBool rejeita resposta inválida e pergunta de novo | Passou |
| LE-05 | LerDataHora aceita dd/MM/yyyy HH:mm | Passou |
| LE-06 | LerDataHora rejeita formato errado e aceita o seguinte | Passou |
| LE-07 | LerDataHora rejeita data inexistente (31/02/2026) | Passou |
| LE-08 | LerDecimal em pt-BR: "75,5" → 75,5 | Passou |
| LE-09 | LerDecimal em pt-BR: "75.5" (ponto) deveria ser rejeitado ou virar 75,5 | **Falhou** |
| LE-10 | LerDecimal em pt-BR: "1.234,56" → 1234,56 | Passou |
| LE-11 | LerDecimal rejeita texto e aceita o seguinte | Passou |

### Menu de console

| ID | Caso de teste | Resultado |
|---|---|---|
| E2E-01 | Menu: opção numérica inválida (99) mostra aviso e volta ao menu | Passou |
| E2E-02 | Menu: texto no lugar do número é rejeitado sem travar | Passou |
| E2E-03 | Menu: opção 0 encerra o sistema | Passou |
| E2E-04 | Cadastrar apartamento 101 (80 m², 2 vagas) → taxa estimada R$ 460,00 | Passou |
| E2E-05 | Cadastrar cobertura com piscina → taxa estimada R$ 750,00 | Passou |
| E2E-06 | Cadastrar sala comercial → taxa estimada R$ 260,00 | Passou |
| E2E-07 | Cadastrar unidade com número repetido mostra erro | Passou |
| E2E-08 | Cadastrar unidade com área negativa mostra erro | Passou |
| E2E-09 | Cadastrar unidade com tipo inválido (9) mostra erro | Passou |
| E2E-10 | Listar unidades sem cadastro: 'Nenhuma unidade cadastrada.' | Passou |
| E2E-11 | Listar unidades mostra os 3 tipos cadastrados | Passou |
| E2E-12 | Entrada decimal com vírgula (80,5 m²) é aceita em pt-BR | Passou |
| E2E-13 | Cadastrar morador em unidade existente | Passou |
| E2E-14 | Cadastrar morador em unidade inexistente | Passou |
| E2E-15 | Cadastrar morador com CPF de 10 dígitos mostra erro | Passou |
| E2E-16 | Cadastrar morador com telefone inválido mostra erro | Passou |
| E2E-17 | Cadastrar morador com CPF repetido na unidade mostra erro | Passou |
| E2E-18 | Buscar morador por CPF existente | Passou |
| E2E-19 | Buscar morador por CPF inexistente | Passou |
| E2E-20 | Gerar taxas do mês (12/2026) para 3 unidades | Passou |
| E2E-21 | Gerar taxas duas vezes: segunda vez ignora as existentes | Passou |
| E2E-22 | Gerar taxas com mês 13 mostra erro | Passou |
| E2E-23 | Gerar taxas sem unidades cadastradas mostra erro | Passou |
| E2E-24 | Pagar taxa existente | Passou |
| E2E-25 | Pagar a mesma taxa duas vezes é bloqueado | Passou |
| E2E-26 | Pagar taxa inexistente mostra aviso | Passou |
| E2E-27 | Pagar taxa de unidade inexistente | Passou |
| E2E-28 | Consultar situação: total em aberto e taxa específica | Passou |
| E2E-29 | Consultar taxa específica que não existe | Passou |
| E2E-30 | Consultar situação de unidade inexistente | Passou |
| E2E-31 | Taxa de mês passado (01/2025) marca unidade como inadimplente (consulta) | Passou |
| E2E-32 | Listar inadimplentes mostra a unidade com débito | Passou |
| E2E-33 | Listar inadimplentes sem débitos | Passou |
| E2E-34 | Registrar ocorrência com morador cadastrado | Passou |
| E2E-35 | Registrar ocorrência com CPF não cadastrado é bloqueado | Passou |
| E2E-36 | Listar ocorrências vazio | Passou |
| E2E-37 | Listar ocorrências mostra situação Aberta, descrição e autor | Passou |
| E2E-38 | Alterar Aberta → EmAndamento | Passou |
| E2E-39 | Aberta → Resolvida direto é bloqueado | Passou |
| E2E-40 | EmAndamento → Resolvida, depois Resolvida não pode mais mudar | Passou |
| E2E-41 | Alterar ocorrência com número inexistente | Passou |
| E2E-42 | Alterar situação com código inválido (7) | Passou |
| E2E-43 | Reservar quadra por 1 hora (amanhã) | Passou |
| E2E-44 | Reservar quadra por 3 horas → fora da regra | Passou |
| E2E-45 | Reservar churrasqueira terminando às 23:00 → fora da regra | Passou |
| E2E-46 | Reservar churrasqueira até 22:00 → confirmada | Passou |
| E2E-47 | Reservar salão para amanhã → exige 7 dias de antecedência | Passou |
| E2E-48 | Reservar salão com 7 dias de antecedência → confirmada | Passou |
| E2E-49 | Conflito de horário na mesma área é bloqueado | Passou |
| E2E-50 | Unidade inadimplente não consegue reservar | Passou |
| E2E-51 | Após pagar a taxa vencida, a reserva é liberada | Passou |
| E2E-52 | Reservar em data passada mostra 'Dados inválidos' | Passou |
| E2E-53 | Reservar com fim antes do início | Passou |
| E2E-54 | Data em formato errado é pedida de novo | Passou |
| E2E-55 | Reservar com área inexistente (9) | Passou |
| E2E-56 | Reservar com unidade inexistente | Passou |
| E2E-57 | Listar reservas sem reservas | Passou |
| E2E-58 | Listar reservas em ordem de data | Passou |

---


## Resultados detalhados do SistemaCondominio.UI


### Unidades e Moradores

| ID | Caso de teste | Resultado |
|---|---|---|
| UI-UN-01 | Abre sem dados: 0 unidades, 3 áreas padrão, resumo zerado | Passou |
| UI-UN-02 | Apartamento 68 m² e 2 vagas: taxa base = 68*5 + 2*30 = 400,00 | Passou |
| UI-UN-03 | Cobertura 120 m², terraço 40 m², com piscina: 850,00 | Passou |
| UI-UN-04 | Sala comercial 45 m²: 45*7 + 50 = 365,00 | Passou |
| UI-UN-05 | Rejeita número de unidade repetido (sem diferenciar maiúsculas) | Passou |
| UI-UN-06 | Rejeita número vazio ou só com espaços | Passou |
| UI-UN-07 | Rejeita área inválida (texto, vazia, zero, negativa) | Passou |
| UI-UN-08 | Rejeita vagas inválidas (vazia, decimal, negativa, texto) | Passou |
| UI-UN-09 | Rejeita área de terraço inválida (texto, negativa, vazia) | Passou |
| UI-UN-10 | Rejeita sala comercial sem ramo de atividade | Passou |
| UI-UN-11 | Prévia da taxa no modal calcula certo para os 3 tipos | Passou |
| UI-UN-12 | Área "65.50" (com ponto) vira 6.550 m² em vez de 65,50 m², sem aviso | **Falhou** |
| UI-UN-13 | Em Windows em inglês, "65,00" vira 6.500 m² (usa a cultura do sistema) | Observação |
| UI-UN-14 | Área gigante: cadastro aceito e erro não tratado ao listar (OverflowException) | **Falhou** |
| UI-UN-15 | Área gigante: erro não tratado ao gerar taxas (OverflowException) | **Falhou** |
| UI-UN-16 | Filtro por tipo (Todos, Apartamento, Cobertura, Sala Comercial) | Passou |
| UI-UN-17 | Filtro por número, sem diferenciar maiúsculas | Passou |
| UI-UN-18 | Filtro de área retorna áreas maiores ou iguais ao valor (a tela não indica) | Observação |
| UI-UN-19 | Filtro de área com texto inválido é ignorado sem aviso | Observação |
| UI-UN-20 | Filtros combinados sem resultado mostram a tabela vazia | Passou |
| UI-UN-21 | Adiciona morador válido | Passou |
| UI-UN-22 | Rejeita morador inválido (nome vazio, CPF e telefone com tamanho errado, letras ou máscara) | Passou |
| UI-UN-23 | Rejeita CPF repetido na mesma unidade | Passou |
| UI-UN-24 | Aceita o mesmo CPF em outra unidade (busca por CPF só acha o primeiro) | Observação |
| UI-UN-25 | Aceita CPF sem dígitos verificadores (11111111111) | Observação |
| UI-UN-26 | Aceita dígitos de outros alfabetos no CPF | Observação |
| UI-UN-27 | Busca de morador por nome ou CPF na unidade selecionada | Passou |
| UI-UN-28 | Busca global por CPF (Enter): encontra, avisa se não existe, ignora entrada incompleta | Passou |
| UI-UN-29 | Ficha da unidade mostra taxa, total em aberto e adimplência corretos | Passou |

### Financeiro (Taxas)

| ID | Caso de teste | Resultado |
|---|---|---|
| UI-FI-01 | Gerar taxas sem unidades mostra aviso | Passou |
| UI-FI-02 | Gerar taxas do mês para 3 unidades, com vencimento no dia 10 | Passou |
| UI-FI-03 | Gerar o mesmo mês de novo não duplica, mas mostra "sucesso" com 0 geradas | Observação |
| UI-FI-04 | Rejeita ano inválido (texto, vazio, 1999, 0, negativo) | Passou |
| UI-FI-05 | Aceita anos limite (2000 e 9999) | Passou |
| UI-FI-06 | Valor emitido por tipo: 400,00 / 850,00 / 365,00 | Passou |
| UI-FI-07 | Taxa de mês passado deixa as unidades inadimplentes | Passou |
| UI-FI-08 | Registrar pagamento marca como paga, grava a data e atualiza os KPIs | Passou |
| UI-FI-09 | Cancelar a confirmação não altera nada | Passou |
| UI-FI-10 | Pagar taxa já paga mostra aviso | Passou |
| UI-FI-11 | Filtro de situação (Em aberto, Vencidas, Pagas) | Passou |
| UI-FI-12 | Filtro de competência (MM/AAAA, só o ano, inexistente) | Passou |
| UI-FI-13 | Competência "12" também encontra 01/2012 (busca por trecho) | Observação |
| UI-FI-14 | Filtro por unidade | Passou |
| UI-FI-15 | Taxas ordenadas da mais recente para a mais antiga | Passou |
| UI-FI-16 | Taxa que vence hoje não está vencida; a de ontem está | Passou |
| UI-FI-17 | KPIs (total em aberto, inadimplentes, pagas/emitidas) corretos | Passou |

### Áreas Comuns e Reservas

| ID | Caso de teste | Resultado |
|---|---|---|
| UI-RE-01 | Abre com 3 áreas padrão (Salão, Churrasqueira, Quadra) e suas regras | Passou |
| UI-RE-02 | Cadastra uma nova área de cada categoria | Passou |
| UI-RE-03 | Rejeita nome de área repetido (sem diferenciar maiúsculas) | Passou |
| UI-RE-04 | Rejeita capacidade inválida (vazia, texto, zero, negativa, decimal) e nome vazio | Passou |
| UI-RE-05 | Filtro de áreas por categoria e por nome | Passou |
| UI-RE-06 | Reserva válida do salão (10 dias de antecedência) | Passou |
| UI-RE-07 | Salão: 6 dias de antecedência rejeitado, 7 dias aceito | Passou |
| UI-RE-08 | Churrasqueira: termina às 22:00 aceito, 22:01 rejeitado | Passou |
| UI-RE-09 | Churrasqueira: reserva que passa da meia-noite é rejeitada com mensagem genérica | Observação |
| UI-RE-10 | Churrasqueira: início de madrugada (02:00) é aceito (regra só limita o fim) | Observação |
| UI-RE-11 | Quadra: 2h00 aceita, 2h01 rejeitada | Passou |
| UI-RE-12 | Rejeita horários que se sobrepõem na mesma área (parcial, dentro, envolvendo, idêntico) | Passou |
| UI-RE-13 | Reservas adjacentes (fim = início da próxima) são aceitas | Passou |
| UI-RE-14 | Áreas diferentes no mesmo horário não conflitam | Passou |
| UI-RE-15 | Unidade inadimplente não reserva; depois de pagar, volta a reservar | Passou |
| UI-RE-16 | Inadimplência tem prioridade sobre a regra da área | Passou |
| UI-RE-17 | Rejeita data/hora no passado | Passou |
| UI-RE-18 | Data ou hora em formato inválido mostra aviso | Passou |
| UI-RE-19 | Data "5/1/2027" e hora "9:00" (sem zero à esquerda) são rejeitadas | Observação |
| UI-RE-20 | Rejeita término igual ou antes do início | Passou |
| UI-RE-21 | Agenda ordenada por data, com busca e escopos (próximas, área, histórico) | Passou |
| UI-RE-22 | "Apenas da área selecionada" sem seleção mostra todas as reservas | Observação |
| UI-RE-23 | Painel do condomínio conta as próximas reservas | Passou |
| UI-RE-24 | Valores padrão do modal (hoje+8 dias, 14:00–16:00) são válidos nas 3 áreas | Passou |

### Ocorrências

| ID | Caso de teste | Resultado |
|---|---|---|
| UI-OC-01 | Registra ocorrência com CPF cadastrado (nasce Aberta, com autor e data) | Passou |
| UI-OC-02 | CPF inexistente ou vazio mostra aviso | Passou |
| UI-OC-03 | Texto de apoio ao digitar o CPF (aguardando, localizado, não encontrado) | Passou |
| UI-OC-04 | Rejeita descrição vazia ou só com espaços | Passou |
| UI-OC-05 | Aceita descrição longa (10.000 caracteres) | Passou |
| UI-OC-06 | Fluxo de situação: só Aberta → Em Andamento → Resolvida (9 combinações) | Passou |
| UI-OC-07 | Ocorrência resolvida: salvar sem mudar mostra mensagem de "já definida", não de bloqueio | Observação |
| UI-OC-08 | Combo do modal já sugere o próximo passo do fluxo | Passou |
| UI-OC-09 | Subtítulo do modal mostra "EmAndamento" em vez de "Em Andamento" | Observação |
| UI-OC-10 | Filtro por situação e busca por descrição, nome e CPF | Passou |
| UI-OC-11 | KPIs corretos e ocorrências ordenadas da mais recente para a mais antiga | Passou |

### Janela principal

| ID | Caso de teste | Resultado |
|---|---|---|
| UI-FP-01 | Subtítulo mostra unidades, moradores e inadimplentes | Passou |
| UI-FP-02 | Painel de informações do condomínio com os 7 indicadores corretos | Passou |
| UI-FP-03 | Dados não são gravados em arquivo/banco: ao fechar o sistema, tudo se perde | Observação |