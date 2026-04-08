# FreightDispatch Usage

## Como rodar

Siga o passo a passo completo no `README.md` (restore, migration, update, run API/Web e testes).

## Perfis

- **Admin**: controla usuários, configurações globais, mapeamento de status CSV e agendas de e-mail.
- **Driver**: visualização limitada, sem estrutura financeira da empresa (dispatcher fee, lógica de repasse e débitos estruturais ocultos).
- **Owner/OwnerDriver**: visão completa do ledger, taxas, despesas e saldo negativo acumulado.

## Fluxo financeiro resumido

1. Load é criado com Dispatcher Fee persistida na origem (`Load.Create`).
2. Ao entregar (`DELIVERED`), o motor financeiro gera transactions em bloco (Unit of Work).
3. Se for `DRIVER_ONLY`, gera comissão de 30% para o driver e débito correspondente no owner.
4. Despesas são lançadas como débito mesmo com saldo negativo.
5. Saldo é sempre calculado via soma de créditos e débitos do ledger.
