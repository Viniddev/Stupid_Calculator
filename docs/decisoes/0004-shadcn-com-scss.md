# 0004 — shadcn com SCSS, sem Tailwind

Data: 2026-12-07

**Decisão:** os componentes seguem a estrutura do shadcn, com os primitivos do Radix e estilos em `.scss`. Sem Tailwind e sem PrimeReact.

**Motivo:** escolha do autor.

**Consequência:** o shadcn oficial depende do Tailwind, então os componentes são portados à mão para `components/ui/`, e o comando `shadcn add` não é usado. Arquivos do shadcn que declaram vários componentes são divididos, um por arquivo.
