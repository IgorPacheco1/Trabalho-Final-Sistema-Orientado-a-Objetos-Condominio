---
name: condominio-winforms-ui
description: Gera telas e componentes em Windows Forms (C# .NET) seguindo exatamente o Design System Dark Mode (#0F0E47, #272757, #505081, #8686AC) do Sistema de Condomínio (barra customizada, abas em pílula, cards arredondados, modais padronizados e empty states).
---

# Design System: Sistema de Condomínio (Windows Forms C#)

Ao criar novas telas, abas (`UserControl`), modais de cadastro ou refatorar formulários deste projeto, aplique rigorosamente esta identidade visual e os componentes reutilizáveis do projeto `SistemaCondominio.UI`.

## 1. Paleta Oficial Obrigatória (`Theme.cs`)
- **Azul quase preto (`Theme.DeepestNavy`):** `Color.FromArgb(15, 14, 71)` (`#0F0E47`) — Fundo principal (Canvas) e contraste de texto sobre Lavanda
- **Azul profundo (`Theme.DeepBlue`):** `Color.FromArgb(39, 39, 87)` (`#272757`) — Superfície de cards, barra de título, container de abas e modais
- **Azul arroxeado (`Theme.PurpleBlue`):** `Color.FromArgb(80, 80, 129)` (`#505081`) — Bordas de `1px`, badges de ícone, cabeçalhos e botões secundários
- **Lavanda (`Theme.Lavender`):** `Color.FromArgb(134, 134, 172)` (`#8686AC`) — Aba ativa em pílula, botões primários, ícones vetoriais e ilustrações de Empty State

## 2. Componentes Reutilizáveis (`SistemaCondominio.UI`)
- `Theme.cs`: Tokens de cor, tipografia (`Segoe UI`) e `Theme.EstilizarGrid(DataGridView)`.
- `VectorIcons.cs`: Ícones minimalistas e ilustrações vetoriais em GDI+ (`IconType`).
- `RoundedPanel.cs`: Cards e containers com `GraphicsPath` e `DoubleBuffered = true`.
- `ModernControls.cs`:
  - `ModernButton` (`Primary`, `Secondary`, `Outline` com estados reais de hover, foco e clique)
  - `PillTabButton` (navegação principal das 4 áreas)
  - `ModernTextBox` (campo arredondado com `LeadingIcon`, placeholder e borda Lavanda em foco)
  - `ModernComboBox` (seletor customizado em Dark Mode)
  - `EmptyStatePanel` (ilustração vetorial + título + instrução quando `Rows.Count == 0`, preservando barra de cabeçalho superior)
- `ModaisSistema.cs`:
  - `FormModalBase` (base sem borda nativa para formulários)
  - `DialogoSistema` (`Sucesso`, `Aviso`, `Erro`, `Confirmar`, `MostrarDetalhes`)

## 3. Estrutura Obrigatória (4 Áreas de Navegação)
1. **Unidades e Moradores** (`AbaUnidadesControl.cs` + `ModalNovaUnidade` + `ModalNovoMorador`)
2. **Financeiro (Taxas)** (`AbaFinanceiroControl.cs` + `ModalGerarTaxas` + confirmação de pagamento)
3. **Áreas Comuns e Reservas** (`AbaReservasControl.cs` + `ModalNovaAreaComum` + `ModalNovaReserva`)
4. **Ocorrências** (`AbaOcorrenciasControl.cs` + `ModalNovaOcorrencia` + `ModalAlterarSituacaoOcorrencia`)
