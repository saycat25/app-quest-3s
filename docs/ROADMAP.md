# Plano de desenvolvimento

## Fase 0 — Fundação do projeto

- [x] Definir o produto como aplicativo independente, não como mod ou companheiro.
- [x] Registrar Meta Quest 3S como dispositivo inicial.
- [x] Criar projeto Unity 6.1 e estrutura de pacotes.
- [x] Adicionar scripts de Editor para configurar URP, gerar cena e solicitar APK.
- [x] Definir identificador, ARM64, IL2CPP e versão inicial 0.1.0.
- [ ] Resolver os pacotes no Unity Editor e confirmar a configuração OpenXR.
- [ ] Compilar e iniciar a primeira build no Quest 3S.

**Estado:** estrutura e código-base presentes no repositório; validação de Editor e hardware pendente.

## Fase 1 — Experiência imersiva principal

- [x] Ambiente 3D procedural com elementos e halos animados.
- [x] Painel espacial com menus e botões interativos.
- [x] Pose do headset e interação básica por controles XR.
- [x] Seleção por gatilho, voltar e recentralização da interface.
- [x] Páginas Home, Módulos e Configurações.
- [x] Dois temas, escala da interface e feedback háptico configurável.
- [ ] Verificar ergonomia, legibilidade e interação em headset físico.
- [ ] Validar estabilidade em sessões prolongadas.

**Estado:** código no repositório; comportamento real ainda não validado em hardware.

## Fase 2 — Ferramentas locais

- [x] Relógio, data, dia da semana, fuso e conectividade.
- [x] Monitor básico de dispositivo com informações expostas pelo runtime.
- [x] Preferências locais persistentes.
- [x] Importação privada de áudio MP3, WAV e OGG.
- [x] Biblioteca de áudio paginada e seleção direta de faixas.
- [x] Reprodução, pausa, parar, anterior/próxima, volume e busca de ±10 segundos.
- [ ] Validar importação e codecs em Quest 3S.
- [ ] Evoluir biblioteca com busca, metadados, capas e playlists.

**Estado:** módulos locais iniciais implementados; validação em headset e recursos avançados pendentes.

## Fase 3 — Integrações opcionais

- [ ] Avaliar provedores oficiais de música e autenticação compatíveis com Horizon OS.
- [ ] Implementar metadados e letras sincronizadas apenas com API e direitos adequados.
- [ ] Integrar clima mediante provedor, conectividade e escolha explícita de local.
- [ ] Avaliar hand tracking por API pública do Meta XR.
- [ ] Avaliar recursos de tracking corporal realmente suportados pelo hardware/runtime.
- [ ] Avaliar OSC/rede como integração opcional, sem dependência do núcleo do app.

**Estado:** investigação; nenhum desses recursos deve ser anunciado como concluído.

## Fase 4 — Qualidade e distribuição

- [x] Validador estático e GitHub Actions para estrutura, dependências, XML e marcadores de funcionalidade.
- [x] Quinze casos de teste Edit Mode escritos.
- [ ] Executar os testes no Unity Test Runner.
- [ ] Compilar todos os assemblies sem erros.
- [ ] Fazer profiling de CPU, GPU, memória e temperatura no Quest 3S.
- [ ] Testar conforto, acessibilidade, suspensão/retomada e sessões longas.
- [ ] Preparar ícone, screenshots, descrição e política de privacidade se necessária.
- [ ] Validar assinatura, instalação, atualização e distribuição conforme as regras vigentes.

**Estado:** validação estática automatizada; compilação, testes Unity e validação de hardware ainda pendentes.

## Critério de conclusão

O projeto só será considerado pronto para beta depois de:
1. Unity resolver todos os pacotes e compilar sem erros.
2. Os quinze casos Edit Mode passarem.
3. O APK ser gerado e instalado num Quest 3S físico.
4. As funcionalidades principais serem testadas com evidências.
5. Problemas críticos de conforto, estabilidade, desempenho e permissões serem resolvidos.

Uma tela ou script presente no GitHub não equivale a uma funcionalidade validada no headset.
