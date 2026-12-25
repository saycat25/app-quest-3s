# Plano de desenvolvimento

## Fase 0 — Fundação técnica
- [x] Definir o produto como aplicativo independente.
- [x] Registrar o alvo Quest 3S e a direção Unity/OpenXR.
- [x] Registrar limites de acesso a APIs do sistema.
- [ ] Criar o projeto Unity 6.1+.
- [ ] Configurar build Android/Meta Quest e OpenXR.
- [ ] Confirmar inicialização no Quest 3S.

**Entrega:** projeto mínimo que abre no headset como aplicativo standalone.

## Fase 1 — MVP imersivo
- [ ] Cena inicial com identidade visual provisória.
- [ ] Navegação por controles.
- [ ] Painéis 3D e sistema de foco/seleção.
- [ ] Páginas Home e Settings.
- [ ] Persistência local de preferências.
- [ ] Estados de erro, carregamento e recurso indisponível.

**Entrega:** app navegável e utilizável, mesmo sem integrações online.

## Fase 2 — Módulos locais
- [ ] Relógio e informações locais.
- [ ] Biblioteca de ferramentas.
- [ ] Personalização de tema e layout.
- [ ] Reprodução de mídia local, após validação de acesso e formatos.
- [ ] Adaptador de estado do dispositivo, limitado às APIs públicas.

**Entrega:** conjunto de ferramentas locais confiável.

## Fase 3 — Integrações opcionais
- [ ] Selecionar provedores oficiais de música e informações.
- [ ] Implementar autenticação segura quando necessária.
- [ ] Tratar falta de internet e expiração de sessão.
- [ ] Avaliar OSC e outros conectores de rede.
- [ ] Avaliar recursos de tracking suportados.

**Entrega:** integrações isoladas e opcionais, sem dependência para abrir o app.

## Fase 4 — Polimento e distribuição
- [ ] Otimização de CPU, GPU e memória no Quest 3S.
- [ ] Testes de conforto e legibilidade.
- [ ] Testes de instalação, atualização e persistência.
- [ ] Ícone, screenshots, descrição e materiais da loja.
- [ ] Verificação de requisitos de publicação da Meta.

**Entrega:** versão candidata a distribuição.

## Critério para avançar

Cada fase deve terminar com uma build executável e uma lista explícita de testes aprovados, falhas e limitações. Não considerar uma tela visual como implementação funcional de um recurso.
